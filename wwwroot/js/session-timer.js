// timer de inactividad y modal de advertencia antes de cerrar la sesion

(function () {
    const INACTIVITY_LIMIT = 20 * 60;
    const COUNTDOWN_SECONDS = 60;

    let inactivityTime = 0;
    let countdown = COUNTDOWN_SECONDS;
    let modalShown = false;
    let timerInterval = null;
    let modalInstance = null;

    function initModal() {
        const modalEl = document.getElementById('sessionTimeoutModal');
        if (!modalEl) return;
        modalInstance = new bootstrap.Modal(modalEl);
        document.getElementById('extendSessionBtn')?.addEventListener('click', extendSession);
    }

    function resetInactivity() {
        if (modalShown) return;
        inactivityTime = 0;
    }

    function showModal() {
        modalShown = true;
        countdown = COUNTDOWN_SECONDS;
        document.getElementById('countdownDisplay').textContent = countdown;
        modalInstance?.show();
    }

    // renueva la sesion via ajax
    function extendSession() {
        fetch('/Account/ExtendSession', {
            method: 'POST',
            headers: {
                'RequestVerificationToken': getAntiForgeryToken()
            }
        }).then(response => {
            if (!response.ok) throw new Error('extend-session-failed');
            modalInstance?.hide();
            modalShown = false;
            inactivityTime = 0;
            countdown = COUNTDOWN_SECONDS;
        }).catch(() => {
            // si falla la red, cierra sesion de inmediato
            expireSession();
        });
    }

    // cierra sesion y redirige al login
    function expireSession() {
        fetch('/Account/Logout', {
            method: 'POST',
            headers: {
                'RequestVerificationToken': getAntiForgeryToken()
            }
        }).finally(() => {
            window.location.href = '/Account/Login?expired=true';
        });
    }

    function getAntiForgeryToken() {
        return document.querySelector('input[name="__RequestVerificationToken"]')?.value ?? '';
    }

    // se ejecuta cada segundo
    function tick() {
        if (!modalShown) {
            inactivityTime++;
            if (inactivityTime >= INACTIVITY_LIMIT) {
                showModal();
            }
        } else {
            countdown--;
            document.getElementById('countdownDisplay').textContent = countdown;
            if (countdown <= 0) {
                expireSession();
            }
        }
    }

    function bindActivityEvents() {
        ['mousemove', 'keypress', 'click', 'scroll', 'touchstart'].forEach(event => {
            document.addEventListener(event, resetInactivity, { passive: true });
        });
    }

    document.addEventListener('DOMContentLoaded', function () {
        initModal();
        bindActivityEvents();
        timerInterval = setInterval(tick, 1000);
    });

})();
