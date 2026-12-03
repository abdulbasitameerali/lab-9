(() => {
    const form = document.getElementById("productEditorForm");
    if (!form) {
        return;
    }

    const previewMap = {
        sku: document.getElementById("previewSku"),
        category: document.getElementById("previewCategory"),
        title: document.getElementById("previewTitle"),
        description: document.getElementById("previewDescription"),
        price: document.getElementById("previewPrice"),
        quantity: document.getElementById("previewQuantity"),
        image: document.getElementById("previewImage"),
        status: document.getElementById("previewStatus")
    };

    const statusClassMap = {
        "Active": "status-pill status-active",
        "Low Stock": "status-pill status-low",
        "Out of Stock": "status-pill status-out",
        "Inactive": "status-pill status-inactive"
    };

    function syncPreview() {
        const getVal = (key) => {
            const el = form.querySelector(`[data-preview-source="${key}"]`);
            return el ? el.value.trim() : "";
        };

        if (previewMap.sku) {
            previewMap.sku.textContent = (getVal("sku") || "BST-0000").toUpperCase();
        }
        if (previewMap.category) {
            previewMap.category.textContent = getVal("category") || "Category";
        }
        if (previewMap.title) {
            previewMap.title.textContent = getVal("title") || "Product Title";
        }
        if (previewMap.description) {
            previewMap.description.textContent =
                getVal("description") || "Product description will appear here as you type.";
        }
        if (previewMap.price) {
            const parsedPrice = Number(getVal("price")) || 0;
            previewMap.price.textContent = `PKR ${parsedPrice.toLocaleString("en-US", { maximumFractionDigits: 0 })}`;
        }
        if (previewMap.quantity) {
            const parsedQty = Number(getVal("quantity")) || 0;
            previewMap.quantity.textContent = `Qty: ${parsedQty}`;
        }
        if (previewMap.image) {
            previewMap.image.src = getVal("image") || "/images/products/placeholder.svg";
        }
        if (previewMap.status) {
            const statusValue = getVal("status") || "Active";
            previewMap.status.className = statusClassMap[statusValue] || "status-pill status-inactive";
            const labelSpan = previewMap.status.querySelector("span:last-child");
            if (labelSpan) {
                labelSpan.textContent = statusValue;
            }
        }
    }

    form.querySelectorAll("[data-preview-source]").forEach((input) => {
        input.addEventListener("input", syncPreview);
        input.addEventListener("change", syncPreview);
    });

    form.querySelectorAll(".image-preset-btn").forEach((btn) => {
        btn.addEventListener("click", () => {
            const imageInput = form.querySelector('[data-preview-source="image"]');
            if (imageInput && btn.dataset.image) {
                imageInput.value = btn.dataset.image;
                syncPreview();
            }
        });
    });

    syncPreview();
})();
