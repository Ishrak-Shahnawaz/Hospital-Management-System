function openModal(id) { const el = document.getElementById(id); if (el) el.classList.add('active'); }
function closeModal(id) { const el = document.getElementById(id); if (el) el.classList.remove('active'); }

document.querySelectorAll('.modal-overlay').forEach(m => {
    m.addEventListener('click', e => { if (e.target === m) m.classList.remove('active'); });
});
document.addEventListener('keydown', e => {
    if (e.key === 'Escape') {
        document.querySelectorAll('.modal-overlay.active').forEach(m => m.classList.remove('active'));
    }
});

function togglePassword(inputId, iconElement) {
    const input = document.getElementById(inputId);
    if (input.type === 'password') {
        input.type = 'text';
        iconElement.classList.remove('fa-eye');
        iconElement.classList.add('fa-eye-slash');
    } else {
        input.type = 'password';
        iconElement.classList.remove('fa-eye-slash');
        iconElement.classList.add('fa-eye');
    }
}

function calculateFromDOB(dobId, ageId) {
    const dobVal = document.getElementById(dobId).value;
    if (!dobVal) return;
    const birthDate = new Date(dobVal);
    const today = new Date();
    let age = today.getFullYear() - birthDate.getFullYear();
    const m = today.getMonth() - birthDate.getMonth();
    if (m < 0 || (m === 0 && today.getDate() < birthDate.getDate())) age--;
    if (age >= 0) document.getElementById(ageId).value = age;
}

function calculateFromAge(ageId, dobId) {
    const ageVal = document.getElementById(ageId).value;
    if (!ageVal || ageVal < 0) return;
    const today = new Date();
    const birthYear = today.getFullYear() - parseInt(ageVal);
    const estimatedDob = new Date(birthYear, 0, 1);
    document.getElementById(dobId).value = `${estimatedDob.getFullYear()}-${String(estimatedDob.getMonth() + 1).padStart(2, '0')}-${String(estimatedDob.getDate()).padStart(2, '0')}`;
}

function savePatient() {
    // Add your save logic here
    closeModal('modal-add-patient');
}

// Show modal on load
window.addEventListener('DOMContentLoaded', () => {
    openModal('modal-add-patient');
});