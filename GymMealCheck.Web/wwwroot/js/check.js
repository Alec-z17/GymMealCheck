// @ts-nocheck

const form = document.getElementById("mealForm");
const imageInput = document.getElementById("image");
const preview = document.getElementById("preview");
const errorBox = document.getElementById("errorBox");
const loading = document.getElementById("loading");
const submitButton = document.getElementById("submitButton");

function showError(message) {
    errorBox.textContent = message;
    errorBox.classList.remove("d-none");
}

// Show the chosen photo before it is sent
imageInput.addEventListener("change", function () {
    errorBox.classList.add("d-none");
    const file = imageInput.files[0];

    if (file && file.type.startsWith("image/")) {
        preview.src = URL.createObjectURL(file);
        preview.classList.remove("d-none");
    } else {
        preview.classList.add("d-none");
    }
});

// Send the photo to POST /api/analyse
form.addEventListener("submit", async function (event) {
    event.preventDefault();
    errorBox.classList.add("d-none");
    loading.classList.remove("d-none");
    submitButton.disabled = true;

    try {
        const data = new FormData();
        if (imageInput.files.length > 0) {
            data.append("image", imageInput.files[0]);
        }

        const response = await fetch("/api/analyse", { method: "POST", body: data });

        if (response.ok) {
            const meal = await response.json();
            window.location.href = "/Meals/Result/" + meal.id;
            return;
        }

        if (response.status === 401) {
            showError("Your session has ended. Please sign in again.");
        } else {
            const problem = await response.json();
            showError(problem.detail || "Something went wrong. Please try again.");
        }
    } catch {
        showError("Could not reach the server. Please try again.");
    }

    loading.classList.add("d-none");
    submitButton.disabled = false;
});
