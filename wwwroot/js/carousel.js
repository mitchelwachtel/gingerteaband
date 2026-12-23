// Photo carousel. Finds any .carousel on the page (including after the Blazor app draws it) and brings it to life.
// How many photos show at once is set in app.css (--per). Every 5 seconds the left photo leaves and the next one pushes in from the right.
(function () {
    var INTERVAL = 5000;   // time between slides
    var SLIDE_MS = 600;    // must match the transition time in app.css
    var reduceMotion = window.matchMedia('(prefers-reduced-motion: reduce)');

    function start(root) {
        if (root.dataset.init) return;
        var track = root.querySelector('.carousel-track');
        var viewport = root.querySelector('.carousel-viewport');
        var prevBtn = root.querySelector('.carousel-btn.prev');
        var nextBtn = root.querySelector('.carousel-btn.next');
        var slides = Array.prototype.slice.call(track.children);
        if (!slides.length) return;
        root.dataset.init = '1';

        var count = slides.length;
        // copies of the first photos sit after the last one so the loop never runs out
        slides.slice(0, 3).forEach(function (s) {
            var c = s.cloneNode(true);
            c.setAttribute('aria-hidden', 'true');
            track.appendChild(c);
        });

        var index = 0, busy = false, paused = false, timer = null;

        function per() { return parseInt(getComputedStyle(track).getPropertyValue('--per'), 10) || 1; }
        function enabled() { return count > per(); }
        function place(animate) {
            track.style.transition = animate ? '' : 'none';
            track.style.transform = 'translateX(' + (-index * 100 / per()) + '%)';
            if (!animate) void track.offsetWidth; // apply the jump right now
        }
        function go(step) {
            if (busy || !enabled()) return;
            busy = true;
            if (step < 0 && index === 0) { index = count; place(false); }
            index += step;
            place(!reduceMotion.matches);
            setTimeout(function () {
                if (index >= count) { index = 0; place(false); }
                busy = false;
            }, reduceMotion.matches ? 0 : SLIDE_MS + 50);
        }
        function schedule() {
            clearInterval(timer);
            if (reduceMotion.matches) return;
            timer = setInterval(function () {
                if (!root.isConnected) { clearInterval(timer); return; }
                if (!paused && !document.hidden) go(1);
            }, INTERVAL);
        }
        function refresh() {
            root.classList.toggle('ready', enabled());
            if (!enabled()) index = 0;
            place(false);
        }

        if (nextBtn) nextBtn.addEventListener('click', function () { go(1); schedule(); });
        if (prevBtn) prevBtn.addEventListener('click', function () { go(-1); schedule(); });

        // pause while the mouse is over it or a button has focus
        root.addEventListener('mouseenter', function () { paused = true; });
        root.addEventListener('mouseleave', function () { paused = false; });
        root.addEventListener('focusin', function () { paused = true; });
        root.addEventListener('focusout', function () { paused = false; });

        // swipe on touch screens
        var startX = null;
        viewport.addEventListener('pointerdown', function (e) { if (e.pointerType !== 'mouse') startX = e.clientX; });
        viewport.addEventListener('pointerup', function (e) {
            if (startX === null) return;
            var dx = e.clientX - startX;
            startX = null;
            if (Math.abs(dx) > 40) { go(dx < 0 ? 1 : -1); schedule(); }
        });
        viewport.addEventListener('pointercancel', function () { startX = null; });

        window.addEventListener('resize', function () { if (root.isConnected) refresh(); });
        refresh();
        schedule();
    }

    function scan() {
        document.querySelectorAll('.carousel:not([data-init])').forEach(start);
    }

    scan();
    document.addEventListener('DOMContentLoaded', scan);
    // the Blazor app draws the page after this script runs, so watch for the carousel to appear
    new MutationObserver(scan).observe(document.documentElement, { childList: true, subtree: true });
})();
