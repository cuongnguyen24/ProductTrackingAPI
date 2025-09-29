# Product Tracking API với Blockchain

Ứng dụng ASP.NET Core Web API để truy xuất nguồn gốc hàng hóa sử dụng blockchain (Ethereum/Sepolia testnet).

## Tính năng

- ✅ Smart contract Solidity để lưu lịch sử di chuyển sản phẩm
- ✅ Deploy contract lên testnet (Sepolia/Mumbai)
- ✅ API RESTful để tương tác với blockchain
- ✅ Sử dụng Nethereum để giao tiếp với smart contract
- ✅ Truy xuất lịch sử đầy đủ của sản phẩm
- ✅ Thêm bước di chuyển mới
- ✅ Kiểm tra tồn tại sản phẩm

### Deploy Smart Contract

```bash
# Compile contract
npx hardhat compile

# Deploy lên Sepolia testnet
npm run deploy:sepolia

Sau khi deploy thành công, copy địa chỉ contract vào `appsettings.json`.

## API Endpoints

### 1. Thêm bước di chuyển

```http
POST /api/ProductTracking/add-step
Content-Type: application/json

{
  "productId": "PROD001",
  "location": "Nhà máy A - Hà Nội",
  "action": "Sản xuất",
  "actor": "Công nhân A",
  "notes": "Sản phẩm được sản xuất thành công"
}
```

**Response:**

```json
{
  "success": true,
  "message": "Tracking step added successfully",
  "data": "0x1234567890abcdef...",
  "error": null
}
```

### 2. Lấy lịch sử sản phẩm

```http
GET /api/ProductTracking/history/PROD001
```

**Response:**

```json
{
  "success": true,
  "message": "Product history retrieved successfully",
  "data": {
    "productId": "PROD001",
    "history": [
      {
        "location": "Nhà máy A - Hà Nội",
        "action": "Sản xuất",
        "timestamp": 1703123456,
        "actor": "Công nhân A",
        "notes": "Sản phẩm được sản xuất thành công",
        "dateTime": "2023-12-21T10:30:56"
      },
      {
        "location": "Kho trung tâm - TP.HCM",
        "action": "Vận chuyển",
        "timestamp": 1703210000,
        "actor": "Tài xế B",
        "notes": "Vận chuyển an toàn",
        "dateTime": "2023-12-22T08:30:00"
      }
    ],
    "totalSteps": 2,
    "productExists": true
  }
}
```

### 3. Lấy bước cuối cùng

```http
GET /api/ProductTracking/last-step/PROD001
```

### 4. Kiểm tra sản phẩm tồn tại

```http
GET /api/ProductTracking/exists/PROD001
```

### 5. Lấy số lượng bước

```http
GET /api/ProductTracking/count/PROD001
```

## Ví dụ sử dụng với cURL

### Thêm bước sản xuất

```bash
curl -X POST "https://localhost:7000/api/ProductTracking/add-step" \
  -H "Content-Type: application/json" \
  -d '{
    "productId": "PROD001",
    "location": "Nhà máy A - Hà Nội",
    "action": "Sản xuất",
    "actor": "Công nhân A",
    "notes": "Sản phẩm được sản xuất thành công"
  }'
```
