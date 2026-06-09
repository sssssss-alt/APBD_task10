export async function copyToClipboard(text) {
    try {
        await navigator.clipboard.writeText(text);
        alert('Email copied to clipboard!');
    } catch {
        alert('Could not copy to clipboard.');
    }
}
