import * as bl from 'module-one.js';

export async function sample() {
    const lib2 = importLibrary('library-two');
    globalThis.currentDateFromLib2 = lib2.DateFunctions.getCurrentDate();
    return await bl.fetchSamplePost();
}