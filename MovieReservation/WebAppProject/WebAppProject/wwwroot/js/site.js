document.addEventListener("DOMContentLoaded", () => {
    document.querySelectorAll("[data-reservation-form]").forEach((form) => {
        const screeningSelect = form.querySelector("[data-screening-select]");
        const seatsInput = form.querySelector("[data-seat-input]");
        const summary = form.querySelector("[data-reservation-summary]");

        const updateSummary = () => {
            if (!summary || !screeningSelect || !seatsInput) {
                return;
            }

            const selectedOption = screeningSelect.options[screeningSelect.selectedIndex];
            const seats = Number.parseInt(seatsInput.value, 10);

            if (!selectedOption?.value) {
                summary.textContent = "Choose a screening and number of seats.";
                return;
            }

            summary.textContent = `${selectedOption.text} | seats: ${Number.isNaN(seats) ? 0 : seats}`;
        };

        screeningSelect?.addEventListener("change", updateSummary);
        seatsInput?.addEventListener("input", updateSummary);

        form.addEventListener("submit", (event) => {
            const seats = Number.parseInt(seatsInput?.value ?? "0", 10);
            if (Number.isNaN(seats) || seats < 1 || seats > 10) {
                event.preventDefault();
                alert("Choose from 1 to 10 seats.");
            }
        });

        updateSummary();
    });
});
