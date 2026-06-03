using Jint.Native;
using Jint.Runtime;
using Jint.Runtime.Modules;
using Module = Jint.Runtime.Modules.Module;

namespace Jint.Tests.Runtime
{
    public class ImportModuleTests : IDisposable
    {
        private delegate object ImportLibraryDelegate(string libName);
        private readonly Engine _engine;

        public ImportModuleTests()
        {
            var moduleLoader = new ImportTestsModuleLoader();

            _engine = new Engine(options =>
            {
                options.AllowClr();
                options.Strict(false);
                options.EnableModules(moduleLoader);
            });
            _engine.SetValue("importLibrary", new ImportLibraryDelegate(ImportLibrary));
        }

        [Fact]
        public void ImportTest()
        {
            var code = FileUtils.GetFileContent("start");
            var result = Evaluate(code);

            Assert.NotNull(result);
            var obj = result.AsObject();

            // Verify synchronous importLibrary works correctly
            Assert.True(obj.HasProperty("someText"), "Result should have someText property");
            var someText = obj.Get("someText");
            Assert.False(someText.IsUndefined(), "someText should not be undefined - this was the bug");
            Assert.Equal("", someText.AsString()); // generateRandomText returns empty string

            // After processing async tasks, the obj property should be set
            //Assert.True(obj.HasProperty("obj"), "Result should have obj property after processing async tasks");
        }

        private object ImportLibrary(string libName)
        {
            var code = FileUtils.GetFileContent(libName);

            var lib = _engine.Evaluate(code);
            return lib;
        }

        public JsValue Evaluate(string code)
        {
            var res = _engine.Evaluate(code);
            _engine.Advanced.ProcessTasks();

            try
            {
                res = (res?.UnwrapIfPromise());
            }
            catch (PromiseRejectedException ex)
            {
                throw new JavaScriptException(ex.RejectedValue);
            }

            return res;
        }

        public void Dispose()
        {
            _engine.Dispose();
        }
    }

    internal static class FileUtils
    {
        public static string GetFileContent(string fileName)
        {
            var code = EngineTests.GetEmbeddedFile($"importModuleTests.{fileName}.js");
            return code;
        }
    }

    public class ImportTestsModuleLoader() : IModuleLoader
    {
        public Module LoadModule(Engine engine, ResolvedSpecifier resolved)
        {
            var source = resolved.Key;

            var code = FileUtils.GetFileContent(Path.GetFileNameWithoutExtension(source ?? throw new ArgumentException("Resolved URI does not have a local path.")));
            if (string.IsNullOrWhiteSpace(code))
            {
                throw new ArgumentOutOfRangeException($"Cannot find code for '{resolved.Key}'");
            }

            var module = ModuleFactory.BuildSourceTextModule(engine, Engine.PrepareModule(code, source));
            return module;
        }

        public ResolvedSpecifier Resolve(string referencingModuleLocation, ModuleRequest moduleRequest)
        {
            return new(moduleRequest, moduleRequest.Specifier, null, SpecifierType.Bare);
        }
    }
}
