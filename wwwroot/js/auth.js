// Регистрация
async function register() {
    const name = document.getElementById('regName').value;
    const email = document.getElementById('regEmail').value;
    const password = document.getElementById('regPassword').value;
    const address = document.getElementById('regAddress').value;

    if (!name || !email || !password) {
        showError('Заполните все обязательные поля');
        return;
    }

    try {
        const response = await fetch(`${API_BASE}/auth/register`, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            credentials: 'include',
            body: JSON.stringify({
                name: name,
                email: email,
                password: password,
                address: address || null
            })
        });

        const data = await response.json();

        if (response.ok) {
            showSuccess('Регистрация успешна!');
            document.getElementById('regName').value = '';
            document.getElementById('regEmail').value = '';
            document.getElementById('regPassword').value = '';
            document.getElementById('regAddress').value = '';

            showCustomersSection();
        } else {
            if (data.errors) {
                const errors = Object.values(data.errors).flat();
                showError(errors.join(', '));
            } else if (data.message) {
                showError(data.message);
            } else {
                showError('Ошибка при регистрации');
            }
        }
    } catch (error) {
        showError('Ошибка сети: ' + error.message);
    }
}

// Вход
async function login() {
    const email = document.getElementById('loginEmail').value;
    const password = document.getElementById('loginPassword').value;

    if (!email || !password) {
        showError('Заполните email и пароль');
        return;
    }

    try {
        const response = await fetch(`${API_BASE}/auth/login`, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            credentials: 'include',
            body: JSON.stringify({
                email: email,
                password: password
            })
        });

        const data = await response.json();

        if (response.ok) {
            showSuccess('Вход выполнен успешно!');
            document.getElementById('loginEmail').value = '';
            document.getElementById('loginPassword').value = '';

            showCustomersSection();
        } else {
            showError(data.message || 'Неверный логин или пароль');
        }
    } catch (error) {
        showError('Ошибка сети: ' + error.message);
    }
}