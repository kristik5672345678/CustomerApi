// Загрузка списка клиентов
async function loadCustomers() {
    try {
        const response = await fetch(`${API_BASE}/customer`, {
            credentials: 'include'
        });

        if (response.status === 401) {
            customersSection.style.display = 'none';
            authSection.style.display = 'block';
            logoutBtn.classList.add('hidden');
            showError('Сессия истекла, войдите снова');
            return;
        }

        const customers = await response.json();
        displayCustomers(customers);
    } catch (error) {
        showError('Ошибка загрузки клиентов: ' + error.message);
    }
}

// Отображение клиентов в таблице
function displayCustomers(customers) {
    const tbody = document.getElementById('customersTableBody');

    if (!customers || customers.length === 0) {
        tbody.innerHTML = '<tr><td colspan="5">Нет данных</td></tr>';
        return;
    }

    let html = '';
    customers.forEach(customer => {
        html += `
            <tr>
                <td>${customer.id}</td>
                <td>${customer.name || ''}</td>
                <td>${customer.email || ''}</td>
                <td>${customer.address || ''}</td>
                <td>
                    <button class="action-btn" onclick="editCustomer(${customer.id})">✏️</button>
                    <button class="action-btn" onclick="deleteCustomer(${customer.id})">🗑️</button>
                </td>
            </tr>
        `;
    });
    tbody.innerHTML = html;
}

// Создание нового клиента
async function createCustomer() {
    const name = document.getElementById('customerName').value;
    const email = document.getElementById('customerEmail').value;
    const address = document.getElementById('customerAddress').value;

    if (!name && !email && !address) {
        showError('Ни одн поле не заполнено');
        return;
    }

    try {
        const response = await fetch(`${API_BASE}/customer`, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            credentials: 'include',
            body: JSON.stringify({
                name: name,
                email: email,
                address: address || null
            })
        });

        if (response.status === 401) {
            handleUnauthorized();
            return;
        }

        if (response.ok) {
            showSuccess('Клиент добавлен');
            clearForm();
            loadCustomers();
        } else {
            const data = await response.json();
            showError(data.message || 'Ошибка при добавлении');
        }
    } catch (error) {
        showError('Ошибка сети: ' + error.message);
    }
}

// Редактирование клиента
async function editCustomer(id) {
    try {
        const response = await fetch(`${API_BASE}/customer/${id}`, {
            credentials: 'include'
        });

        const customer = await response.json();

        document.getElementById('customerId').value = customer.id;
        document.getElementById('customerName').value = customer.name || '';
        document.getElementById('customerEmail').value = customer.email || '';
        document.getElementById('customerAddress').value = customer.address || '';

        const actionBtn = document.getElementById('customerActionBtn');
        actionBtn.textContent = 'Обновить';
        actionBtn.setAttribute('onclick', 'updateCustomer()');

    } catch (error) {
        showError('Ошибка загрузки данных клиента');
    }
}

// Обновление клиента
async function updateCustomer() {
    const id = document.getElementById('customerId').value;
    const name = document.getElementById('customerName').value;
    const email = document.getElementById('customerEmail').value;
    const address = document.getElementById('customerAddress').value;

    try {
        const response = await fetch(`${API_BASE}/customer/${id}`, {
            method: 'PUT',
            headers: {
                'Content-Type': 'application/json'
            },
            credentials: 'include',
            body: JSON.stringify({
                id: parseInt(id),
                name: name,
                email: email,
                address: address || null
            })
        });

        if (response.status === 401) {
            handleUnauthorized();
            return;
        }

        if (response.ok) {
            showSuccess('Клиент обновлен');
            clearForm();
            loadCustomers();

            const actionBtn = document.getElementById('customerActionBtn');
            actionBtn.textContent = 'Добавить';
            actionBtn.setAttribute('onclick', 'createCustomer()');
        } else {
            const data = await response.json();
            showError(data.message || 'Ошибка при обновлении');
        }
    } catch (error) {
        showError('Ошибка сети: ' + error.message);
    }
}

// Удаление клиента
async function deleteCustomer(id) {
    if (!confirm('Вы уверены, что хотите удалить этого клиента?')) {
        return;
    }

    try {
        const response = await fetch(`${API_BASE}/customer/${id}`, {
            method: 'DELETE',
            credentials: 'include'
        });

        if (response.status === 401) {
            handleUnauthorized();
            return;
        }

        if (response.ok) {
            showSuccess('Клиент удален');
            loadCustomers();
        } else {
            showError('Ошибка при удалении');
        }
    } catch (error) {
        showError('Ошибка сети: ' + error.message);
    }
}

// Очистка формы
function clearForm() {
    document.getElementById('customerId').value = '';
    document.getElementById('customerName').value = '';
    document.getElementById('customerEmail').value = '';
    document.getElementById('customerAddress').value = '';

    const actionBtn = document.getElementById('customerActionBtn');
    actionBtn.textContent = 'Добавить';
    actionBtn.setAttribute('onclick', 'createCustomer()');
}