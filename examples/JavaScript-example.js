// JavaScript example để tương tác với Product Tracking API

const API_BASE_URL = 'https://localhost:7000/api/ProductTracking';

// Hàm helper để gọi API
async function callAPI(endpoint, method = 'GET', data = null) {
    try {
        const options = {
            method: method,
            headers: {
                'Content-Type': 'application/json',
            }
        };

        if (data) {
            options.body = JSON.stringify(data);
        }

        const response = await fetch(`${API_BASE_URL}${endpoint}`, options);
        const result = await response.json();
        
        if (!response.ok) {
            throw new Error(`HTTP error! status: ${response.status}`);
        }
        
        return result;
    } catch (error) {
        console.error('API call failed:', error);
        throw error;
    }
}

// Thêm bước di chuyển mới
async function addTrackingStep(productId, location, action, actor, notes) {
    const data = {
        productId: productId,
        location: location,
        action: action,
        actor: actor,
        notes: notes
    };

    return await callAPI('/add-step', 'POST', data);
}

// Lấy lịch sử đầy đủ của sản phẩm
async function getProductHistory(productId) {
    return await callAPI(`/history/${productId}`);
}

// Lấy bước cuối cùng
async function getLastStep(productId) {
    return await callAPI(`/last-step/${productId}`);
}

// Kiểm tra sản phẩm tồn tại
async function productExists(productId) {
    return await callAPI(`/exists/${productId}`);
}

// Lấy số lượng bước
async function getHistoryLength(productId) {
    return await callAPI(`/count/${productId}`);
}

// Ví dụ sử dụng
async function demonstrateAPI() {
    const productId = 'PROD001';
    
    try {
        console.log('=== Demo Product Tracking API ===\n');

        // 1. Thêm bước sản xuất
        console.log('1. Adding production step...');
        const productionResult = await addTrackingStep(
            productId,
            'Nhà máy A - Hà Nội',
            'Sản xuất',
            'Công nhân A',
            'Sản phẩm được sản xuất thành công'
        );
        console.log('Production step added:', productionResult.data);
        console.log('');

        // 2. Thêm bước vận chuyển
        console.log('2. Adding transportation step...');
        const transportResult = await addTrackingStep(
            productId,
            'Kho trung tâm - TP.HCM',
            'Vận chuyển',
            'Tài xế B',
            'Vận chuyển an toàn, nhiệt độ 2-8°C'
        );
        console.log('Transportation step added:', transportResult.data);
        console.log('');

        // 3. Thêm bước bán hàng
        console.log('3. Adding sales step...');
        const salesResult = await addTrackingStep(
            productId,
            'Cửa hàng ABC - Quận 1, TP.HCM',
            'Bán hàng',
            'Nhân viên C',
            'Bán cho khách hàng, hóa đơn HD001'
        );
        console.log('Sales step added:', salesResult.data);
        console.log('');

        // 4. Kiểm tra sản phẩm tồn tại
        console.log('4. Checking if product exists...');
        const existsResult = await productExists(productId);
        console.log('Product exists:', existsResult.data);
        console.log('');

        // 5. Lấy số lượng bước
        console.log('5. Getting history length...');
        const lengthResult = await getHistoryLength(productId);
        console.log('Total steps:', lengthResult.data);
        console.log('');

        // 6. Lấy bước cuối cùng
        console.log('6. Getting last step...');
        const lastStepResult = await getLastStep(productId);
        console.log('Last step:', lastStepResult.data);
        console.log('');

        // 7. Lấy lịch sử đầy đủ
        console.log('7. Getting full product history...');
        const historyResult = await getProductHistory(productId);
        console.log('Full history:');
        historyResult.data.history.forEach((step, index) => {
            console.log(`  Step ${index + 1}:`);
            console.log(`    Location: ${step.location}`);
            console.log(`    Action: ${step.action}`);
            console.log(`    Actor: ${step.actor}`);
            console.log(`    Time: ${step.dateTime}`);
            console.log(`    Notes: ${step.notes}`);
            console.log('');
        });

    } catch (error) {
        console.error('Demo failed:', error);
    }
}

// Chạy demo
// demonstrateAPI();

// Export functions để sử dụng trong các module khác
if (typeof module !== 'undefined' && module.exports) {
    module.exports = {
        addTrackingStep,
        getProductHistory,
        getLastStep,
        productExists,
        getHistoryLength,
        demonstrateAPI
    };
}
