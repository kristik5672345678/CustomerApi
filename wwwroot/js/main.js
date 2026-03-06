// Глобальные переменные и общие функции
const API_BASE = '';

// Элементы DOM
const errorDiv = document.getElementById('errorMessage');
const successDiv = document.getElementById('successMessage');
const authSection = document.getElementById('authSection');
const customersSection = document.getElementById('customersSection');
const logoutBtn = document.getElementById('logoutBtn');

// Функция для отображения ошибок
function showError(message) {
    errorDiv.textContent = message;
    successDiv.textContent = '';
    setTimeout(() => {
        errorDiv.textContent = '';
    }, 5000);
}

// Функция для отображения успеха
function showSuccess(message) {
    successDiv.textContent = message;
    errorDiv.textContent = '';
    setTimeout(() => {
        successDiv.textContent = '';
    }, 3000);
}

// Проверка авторизации при загрузке
window.onload = function () {
    checkAuth();
};

// Проверка авторизации
function checkAuth() {
    fetch(`${API_BASE}/customer`, {
        method: 'GET',
        credentials: 'include'
    })
        .then(response => {
            if (response.ok) {
                showCustomersSection();
                loadCustomers();
            }
        })
        .catch(() => { });
}

// Показать секцию клиентов
function showCustomersSection() {
    authSection.style.display = 'none';
    customersSection.style.display = 'block';
    logoutBtn.classList.remove('hidden');
    loadCustomers();
}

// Выход
function logout() {
    customersSection.style.display = 'none';
    authSection.style.display = 'block';
    logoutBtn.classList.add('hidden');
    document.getElementById('customersTableBody').innerHTML = '<tr><td colspan="5">Нет данных</td></tr>';
    showSuccess('Вы вышли из системы');
}

function handleUnauthorized() {
    customersSection.style.display = 'none';
    authSection.style.display = 'block';
    logoutBtn.classList.add('hidden');
    document.getElementById('customersTableBody').innerHTML = '<tr><td colspan="5">Нет данных</td></tr>';
    showError('Сессия истекла, войдите снова');
}