// Pre-warm and keep alive all Render services on first load
(function () {
    const isLocal = window.location.hostname === 'localhost' || window.location.hostname === '127.0.0.1';
    if (isLocal) {
        return;
    }

    const endpoints = [
        'https://nexuskeys-api-production.up.railway.app/health',
        'https://nexuskeys-admin-production.up.railway.app/health',
        'https://nexuskeys-storefront-production.up.railway.app/health'
    ];

    function pingAll() {
        endpoints.forEach(function (url) {
            try {
                fetch(url, { mode: 'no-cors', cache: 'no-store' }).catch(function () {});
            } catch (e) {}
        });
    }

    // 1. Ping immediately when HTML starts parsing
    pingAll();

    // 2. Ping every 4 minutes while browser tab is open
    // (Render free tier sleeps after 15 minutes of inactivity)
    setInterval(pingAll, 4 * 60 * 1000);
})();
