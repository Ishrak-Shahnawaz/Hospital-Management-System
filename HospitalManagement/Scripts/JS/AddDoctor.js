/* ---------- Modal open/close ---------- */
function openModal(id) {
    const el = document.getElementById(id);
    if (el) el.classList.add('active');
}

function closeModal(id) {
    const el = document.getElementById(id);
    if (el) el.classList.remove('active');
}

function openAddDoctorModal() {
    openModal('modal-add-doctor');
}

/* ---------- Overlay click + Esc to close ---------- */
document.querySelectorAll('.modal-overlay').forEach(m => {
    m.addEventListener('click', e => {
        if (e.target === m) m.classList.remove('active');
    });
});
document.addEventListener('keydown', e => {
    if (e.key === 'Escape') {
        document.querySelectorAll('.modal-overlay.active')
            .forEach(m => m.classList.remove('active'));
    }
});

/* ---------- Save Doctor ---------- */
function saveDoctor() {
    const name = document.getElementById('add-doc-name').value.trim();
    const specialty = document.getElementById('add-doc-specialty').value;
    const qualification = document.getElementById('add-doc-qual').value.trim();
    const gender = document.getElementById('add-pat-gender').value;
    const dob = document.getElementById('add-pat-dob').value;
    const address = document.getElementById('add-pat-address').value.trim();

    const email = document.getElementById('add-doc-email').value.trim();
    const phone = document.getElementById('add-doc-phone').value.trim();

    const password = document.getElementById('add-doc-password').value;
    const confirmPassword = document.getElementById('add-doc-confirm-password').value;

    if (!name || !specialty || !qualification || !gender ||
        !dob || !address || !email || !phone ||
        !password || !confirmPassword) {
        alert('Please fill in all fields.');
        return;
    }

    if (!/^[^\s@@]+@@[^\s@@]+\.[^\s@@]+$/.test(email)) {
        alert('Please enter a valid email address.');
        return;
    }

    if (password.length < 8) {
        alert('Password must contain at least 8 characters.');
        return;
    }

    if (password !== confirmPassword) {
        alert('Password and Confirm Password do not match.');
        return;
    }

    const doctor = { name, specialty, qualification, gender, dob, address, email, phone };
    console.log('New Doctor:', doctor);
    alert('Doctor information validated successfully!');
    closeModal('modal-add-doctor');
}

/* ---------- Show modal on page load ---------- */
window.addEventListener('DOMContentLoaded', function () {
    openAddDoctorModal();
});