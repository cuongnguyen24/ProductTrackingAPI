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

## Cài đặt và Chạy

### 1. Cài đặt dependencies

```bash
# Cài đặt Node.js dependencies cho deployment
npm install

# Restore .NET packages
dotnet restore
```

### 2. Cấu hình blockchain

1. Tạo file `.env` từ `env.example`:

```bash
cp env.example .env
```

2. Cập nhật các giá trị trong `.env`:

```env
INFURA_API_KEY=your_infura_api_key_here
PRIVATE_KEY=your_wallet_private_key_here
ETHERSCAN_API_KEY=your_etherscan_api_key_here
```

3. Cập nhật `appsettings.json`:

```json
{
  "Blockchain": {
    "RpcUrl": "https://sepolia.infura.io/v3/YOUR_INFURA_API_KEY",
    "ContractAddress": "YOUR_DEPLOYED_CONTRACT_ADDRESS",
    "PrivateKey": "YOUR_WALLET_PRIVATE_KEY"
  }
}
```

### 3. Deploy Smart Contract

```bash
# Compile contract
npx hardhat compile

# Deploy lên Sepolia testnet
npm run deploy:sepolia

# Hoặc deploy lên Mumbai testnet
npm run deploy:mumbai
```

Sau khi deploy thành công, copy địa chỉ contract vào `appsettings.json`.

### 4. Chạy API

```bash
dotnet run
```

API sẽ chạy tại: `https://localhost:7000` (HTTPS) hoặc `http://localhost:5000` (HTTP)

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

### Thêm bước vận chuyển

```bash
curl -X POST "https://localhost:7000/api/ProductTracking/add-step" \
  -H "Content-Type: application/json" \
  -d '{
    "productId": "PROD001",
    "location": "Kho trung tâm - TP.HCM",
    "action": "Vận chuyển",
    "actor": "Tài xế B",
    "notes": "Vận chuyển an toàn, nhiệt độ bảo quản 2-8°C"
  }'
```

### Thêm bước bán hàng

```bash
curl -X POST "https://localhost:7000/api/ProductTracking/add-step" \
  -H "Content-Type: application/json" \
  -d '{
    "productId": "PROD001",
    "location": "Cửa hàng ABC - Quận 1, TP.HCM",
    "action": "Bán hàng",
    "actor": "Nhân viên C",
    "notes": "Bán cho khách hàng, hóa đơn số HD001"
  }'
```

### Lấy lịch sử đầy đủ

```bash
curl -X GET "https://localhost:7000/api/ProductTracking/history/PROD001"
```

## Các loại hành động phổ biến

- **Sản xuất**: Sản phẩm được tạo ra tại nhà máy
- **Vận chuyển**: Di chuyển từ địa điểm này sang địa điểm khác
- **Nhập kho**: Nhập vào kho bảo quản
- **Xuất kho**: Xuất khỏi kho để phân phối
- **Bán hàng**: Bán cho khách hàng cuối
- **Thu hồi**: Thu hồi sản phẩm (nếu có vấn đề)
- **Kiểm tra chất lượng**: Kiểm tra trong quá trình sản xuất/phân phối

## Lưu ý quan trọng

1. **Gas fees**: Mỗi lần thêm bước di chuyển sẽ tốn gas fee (trên testnet thường miễn phí)
2. **Bảo mật**: Private key và API keys cần được bảo mật cẩn thận
3. **Testnet**: Sử dụng Sepolia hoặc Mumbai testnet để test trước khi deploy lên mainnet
4. **Transaction time**: Giao dịch blockchain có thể mất vài giây đến vài phút để được confirm

## Swagger UI

Truy cập `https://localhost:7000/swagger` để xem và test API trực tiếp.

## Troubleshooting

### Lỗi "Insufficient funds"

- Đảm bảo ví có đủ ETH để trả gas fees
- Trên testnet, có thể sử dụng faucet để lấy test ETH

### Lỗi "Contract not deployed"

- Kiểm tra địa chỉ contract trong `appsettings.json`
- Đảm bảo contract đã được deploy thành công

### Lỗi "Invalid private key"

- Kiểm tra format của private key (bắt đầu với 0x)
- Đảm bảo private key tương ứng với địa chỉ ví có đủ ETH
