window.markdownEditor = {
    insertMarkdown: function (textarea, format) {
        if (!textarea) return;

        const start = textarea.selectionStart;
        const end = textarea.selectionEnd;
        const text = textarea.value;
        const selectedText = text.substring(start, end);
        let replacement = '';
        let cursorOffset = 0;

        switch (format) {
            case 'bold':
                replacement = `**${selectedText}**`;
                cursorOffset = selectedText.length === 0 ? 2 : replacement.length;
                break;
            case 'italic':
                replacement = `*${selectedText}*`;
                cursorOffset = selectedText.length === 0 ? 1 : replacement.length;
                break;
            case 'header':
                replacement = `### ${selectedText}`;
                cursorOffset = replacement.length;
                break;
            case 'list':
                replacement = `\n- ${selectedText}`;
                cursorOffset = replacement.length;
                break;
            case 'link':
                replacement = `[${selectedText}](url)`;
                cursorOffset = selectedText.length === 0 ? 1 : replacement.length;
                break;
            case 'code':
                replacement = `\`${selectedText}\``;
                cursorOffset = selectedText.length === 0 ? 1 : replacement.length;
                break;
            default:
                replacement = selectedText;
                cursorOffset = selectedText.length;
        }

        textarea.setRangeText(replacement, start, end, 'end');
        textarea.focus();
        
        // Trigger Blazor's @bind event
        const event = new Event('input', { bubbles: true });
        textarea.dispatchEvent(event);
        
        return textarea.value;
    }
};
