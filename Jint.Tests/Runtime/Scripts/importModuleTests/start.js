var result = {};

(async () => {
    const m2 = await import('./module-two.js');
    const obj = await m2.sample();

    result.obj = obj;
})();

const firstLibrary = importLibrary('library-one');
const someText = firstLibrary.TextFunctions.generateRandomText(10);
result.someText = someText;

return result;