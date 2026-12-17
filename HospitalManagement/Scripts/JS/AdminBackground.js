/* =========================================
1. SYSTEM DATE & FORMATTING
========================================= */
function setLiveDate() {
    const now = new Date();

    // Format for the top header badge (e.g., "14 Dec, 2026 (Monday)")
    const day = String(now.getDate()).padStart(2, '0');
    const monthNamesFull = ["January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December"];
    const month = monthNamesFull[now.getMonth()];
    const year = now.getFullYear();
    const dayNames = ["Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday"];
    const weekday = dayNames[now.getDay()];

    const formattedDate = `${day} ${month.substring(0, 3)}, ${year} (${weekday})`;

    document.querySelectorAll('.current-date-text').forEach(el => {
        el.textContent = formattedDate;
    });
}

/* =========================================
2. CALENDAR STATE
========================================= */
const TODAY = new Date();
TODAY.setHours(0, 0, 0, 0);

// Set default calendar to the current month
let currentCalendarDate = new Date(TODAY.getFullYear(), TODAY.getMonth(), 1);

// Set default selected date to today
let selectedDateStr = `${TODAY.getFullYear()}-${String(TODAY.getMonth() + 1).padStart(2, '0')}-${String(TODAY.getDate()).padStart(2, '0')}`;

/* =========================================
3. CALENDAR RENDERING
========================================= */
function renderCalendar() {
    const year = currentCalendarDate.getFullYear();
    const month = currentCalendarDate.getMonth();
    const monthNames = ["January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December"];

    document.getElementById('calendar-month-display').innerText = `${monthNames[month]}, ${year}`;

    const daysInMonth = new Date(year, month + 1, 0).getDate();
    const grid = document.getElementById('calendar-body');
    let html = '';

    for (let i = 1; i <= daysInMonth; i++) {
        const dateStr = `${year}-${String(month + 1).padStart(2, '0')}-${String(i).padStart(2, '0')}`;
        const dayObj = new Date(year, month, i);
        const dayShort = dayObj.toLocaleDateString('en-US', { weekday: 'short' });

        let statusClass = 'tile-gray';

        if (dayObj < TODAY) {
            statusClass = 'tile-past';
        } else if (dateStr === selectedDateStr) {
            statusClass = 'tile-selected';
        } else if (dayObj.getTime() === TODAY.getTime()) {
            statusClass = 'tile-blue'; // Today but not selected
        }

        html += `<div class="date-tile ${statusClass}" onclick="selectDate('${dateStr}')">
                                                    ${i < 10 ? '0' + i : i}<span>${dayShort}</span>
                                                </div>`;
    }
    grid.innerHTML = html;
}

function changeMonth(offset) {
    currentCalendarDate.setMonth(currentCalendarDate.getMonth() + offset);
    renderCalendar();
}

/* =========================================
4. DATE SELECTION & TABLE SYNC
========================================= */
function selectDate(dateStr) {
    selectedDateStr = dateStr;

    // Parse the clicked date
    const parts = dateStr.split('-');
    const clickedDate = new Date(parts[0], parts[1] - 1, parts[2]);

    // Format for the table badge (e.g., "14 Dec, 2026 (Mon)")
    const day = String(clickedDate.getDate()).padStart(2, '0');
    const monthNames = ["Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"];
    const month = monthNames[clickedDate.getMonth()];
    const year = clickedDate.getFullYear();
    const dayNames = ["Sun", "Mon", "Tue", "Wed", "Thu", "Fri", "Sat"];
    const weekday = dayNames[clickedDate.getDay()];

    const displayStr = `${day} ${month}, ${year} (${weekday})`;

    // Update the table badge
    const dateBadge = document.getElementById('table-date-display');
    if (dateBadge) {
        dateBadge.innerText = displayStr;
    }

    // Highlight in calendar
    renderCalendar();

    // (Optional) Call your appointments rendering function here
    // if (typeof renderAppointmentsTable === 'function') {
    //     renderAppointmentsTable();
    // }
}

/* =========================================
5. PAGE NAVIGATION & UI
========================================= */
function switchPage(pageId, element) {
    document.querySelectorAll('.page').forEach(p => p.classList.remove('active'));
    document.querySelectorAll('.nav-item').forEach(n => n.classList.remove('active'));

    const selectedPage = document.getElementById(pageId);
    if (selectedPage) selectedPage.classList.add('active');
    if (element) element.classList.add('active');

    // Remember tab across reloads
    const tabName = pageId.replace('page-', '');
    history.replaceState(null, '', '?tab=' + tabName);
}

function showToast(message, type = 'info') {
    const container = document.getElementById('toast-container');
    if (!container) return;
    const toast = document.createElement('div');
    toast.className = 'toast';
    const icon = type === 'success' ? 'fa-check-circle' : type === 'danger' ? 'fa-exclamation-circle' : 'fa-info-circle';
    toast.innerHTML = `<i class="fas ${icon}"></i> ${message}`;
    container.appendChild(toast);
    setTimeout(() => {
        toast.style.animation = 'slideIn 0.3s reverse forwards';
        setTimeout(() => toast.remove(), 300);
    }, 3000);
}

/* =========================================
6. HELPING
========================================= */
function reloadDoctorsTable(page = 1) {
    const search = document.getElementById('doc-search')?.value || '';
    const status = document.getElementById('doc-status-filter')?.value || 'All';

    fetch(`/ManageAdmin/_DoctorsTable?docPage=${page}&search=${encodeURIComponent(search)}&status=${status}`)
        .then(r => r.text())
        .then(html => {
            document.getElementById('doctor-table-container').innerHTML = html;
        });
}

function toggleDoctor(id, page = 1) {
    fetch('/ManageAdmin/ToggleDoctorStatus?id=' + id)
        .then(() => reloadDoctorsTable(page));
}

function reloadPatientsTable(page = 1) {
    const search = document.getElementById('patient-search')?.value || '';
    const status = document.getElementById('patient-status-filter')?.value || 'all';

    fetch(`/ManageAdmin/_PatientsTable?patPage=${page}&search=${encodeURIComponent(search)}&status=${encodeURIComponent(status)}`)
        .then(r => r.text())
        .then(html => {
            document.getElementById('patient-table-container').innerHTML = html;
        });
}

function togglePatient(id, page = 1) {
    fetch('/ManageAdmin/TogglePatientStatus?id=' + id)
        .then(() => reloadPatientsTable(page));
}

/* =========================================
7. INITIALIZATION
========================================= */
window.addEventListener('DOMContentLoaded', () => {
    setLiveDate();
    renderCalendar();
    selectDate(selectedDateStr);
});

// Function to fetch and show the modal
function openPartialModal(url, modalName) {
    // 1. Fetch the HTML from the controller
    fetch(url)
        .then(response => response.text())
        .then(html => {
            // 2. Inject into the container
            document.getElementById('modal-container').innerHTML = html;

            // 3. Make it visible by adding the active class (since we already added 'active' in the partial view HTML, we don't need to do it again, but just in case...)
            const modal = document.getElementById(modalName);
            if (modal) modal.classList.add('active');
        })
        .catch(err => {
            console.error('Failed to load modal:', err);
            alert('Error loading form.');
        });
}