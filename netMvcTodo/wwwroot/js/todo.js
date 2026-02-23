document.addEventListener('DOMContentLoaded', function () {
    const input = document.querySelector('.todo-input');

    if (input) {
        input.focus();

        input.addEventListener('keydown', function (e) {
            if (e.key === 'Enter') {
                const form = input.closest('form');
                if (form && input.value.trim() !== '') {
                    form.submit();
                }
            }
        });
    }

    document.querySelectorAll('.todo-item').forEach(function (item) {
        item.addEventListener('mouseenter', function () {
            const btn = item.querySelector('.todo-delete');
            if (btn) btn.style.opacity = '1';
        });

        item.addEventListener('mouseleave', function () {
            const btn = item.querySelector('.todo-delete');
            if (btn) btn.style.opacity = '0';
        });
    });
});
