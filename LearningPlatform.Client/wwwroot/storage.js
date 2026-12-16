(() => {
    const key = 'cursor-platform-v1';
    let subscriber;
    window.cursorStorage = {
        read() { return localStorage.getItem(key); },
        write(json) {
            const previous = localStorage.getItem(key);
            if (previous !== null) localStorage.setItem(key + '-backup', previous);
            localStorage.setItem(key, json);
        },
        listen(reference) { subscriber = reference; },
        reset() { localStorage.removeItem(key); localStorage.removeItem('cursor-profile'); },
        download() {
            const blob = new Blob([localStorage.getItem(key) || localStorage.getItem(key + '-backup') || '{}'], {type:'application/json'});
            const url = URL.createObjectURL(blob);
            const link = document.createElement('a'); link.href = url; link.download = 'cursor-backup.json'; link.click();
            setTimeout(() => URL.revokeObjectURL(url), 1000);
        }
    };
    window.addEventListener('storage', event => {
        if (event.key === key && subscriber) subscriber.invokeMethodAsync('ReloadFromBrowser').catch(console.error);
    });
    const redirect = new URLSearchParams(location.search).get('cursor-route');
    if (redirect && redirect.startsWith('/') && !redirect.startsWith('//')) {
        history.replaceState(null, '', new URL(document.baseURI).pathname.replace(/\/$/, '') + redirect);
    }
})();
