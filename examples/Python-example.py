#!/usr/bin/env python3
"""
Python example để tương tác với Product Tracking API
"""

import requests
import json
from typing import Dict, Any, Optional

class ProductTrackingAPI:
    def __init__(self, base_url: str = 'https://localhost:7000/api/ProductTracking'):
        self.base_url = base_url
        self.session = requests.Session()
        self.session.headers.update({
            'Content-Type': 'application/json'
        })

    def _make_request(self, endpoint: str, method: str = 'GET', data: Optional[Dict] = None) -> Dict[str, Any]:
        """Helper method để gọi API"""
        url = f"{self.base_url}{endpoint}"
        
        try:
            if method == 'GET':
                response = self.session.get(url)
            elif method == 'POST':
                response = self.session.post(url, json=data)
            else:
                raise ValueError(f"Unsupported method: {method}")
            
            response.raise_for_status()
            return response.json()
        
        except requests.exceptions.RequestException as e:
            print(f"API call failed: {e}")
            raise

    def add_tracking_step(self, product_id: str, location: str, action: str, 
                         actor: str = "", notes: str = "") -> str:
        """Thêm bước di chuyển mới cho sản phẩm"""
        data = {
            "productId": product_id,
            "location": location,
            "action": action,
            "actor": actor,
            "notes": notes
        }
        
        result = self._make_request('/add-step', 'POST', data)
        return result['data']

    def get_product_history(self, product_id: str) -> Dict[str, Any]:
        """Lấy lịch sử đầy đủ của sản phẩm"""
        result = self._make_request(f'/history/{product_id}')
        return result['data']

    def get_last_step(self, product_id: str) -> Dict[str, Any]:
        """Lấy bước cuối cùng của sản phẩm"""
        result = self._make_request(f'/last-step/{product_id}')
        return result['data']

    def product_exists(self, product_id: str) -> bool:
        """Kiểm tra sản phẩm có tồn tại không"""
        result = self._make_request(f'/exists/{product_id}')
        return result['data']

    def get_history_length(self, product_id: str) -> int:
        """Lấy số lượng bước trong lịch sử"""
        result = self._make_request(f'/count/{product_id}')
        return result['data']

def demonstrate_api():
    """Ví dụ sử dụng API"""
    api = ProductTrackingAPI()
    product_id = 'PROD001'
    
    try:
        print("=== Demo Product Tracking API ===\n")

        # 1. Thêm bước sản xuất
        print("1. Adding production step...")
        tx_hash1 = api.add_tracking_step(
            product_id,
            "Nhà máy A - Hà Nội",
            "Sản xuất",
            "Công nhân A",
            "Sản phẩm được sản xuất thành công"
        )
        print(f"Production step added: {tx_hash1}\n")

        # 2. Thêm bước vận chuyển
        print("2. Adding transportation step...")
        tx_hash2 = api.add_tracking_step(
            product_id,
            "Kho trung tâm - TP.HCM",
            "Vận chuyển",
            "Tài xế B",
            "Vận chuyển an toàn, nhiệt độ 2-8°C"
        )
        print(f"Transportation step added: {tx_hash2}\n")

        # 3. Thêm bước bán hàng
        print("3. Adding sales step...")
        tx_hash3 = api.add_tracking_step(
            product_id,
            "Cửa hàng ABC - Quận 1, TP.HCM",
            "Bán hàng",
            "Nhân viên C",
            "Bán cho khách hàng, hóa đơn HD001"
        )
        print(f"Sales step added: {tx_hash3}\n")

        # 4. Kiểm tra sản phẩm tồn tại
        print("4. Checking if product exists...")
        exists = api.product_exists(product_id)
        print(f"Product exists: {exists}\n")

        # 5. Lấy số lượng bước
        print("5. Getting history length...")
        length = api.get_history_length(product_id)
        print(f"Total steps: {length}\n")

        # 6. Lấy bước cuối cùng
        print("6. Getting last step...")
        last_step = api.get_last_step(product_id)
        print(f"Last step: {last_step}\n")

        # 7. Lấy lịch sử đầy đủ
        print("7. Getting full product history...")
        history = api.get_product_history(product_id)
        print("Full history:")
        for i, step in enumerate(history['history'], 1):
            print(f"  Step {i}:")
            print(f"    Location: {step['location']}")
            print(f"    Action: {step['action']}")
            print(f"    Actor: {step['actor']}")
            print(f"    Time: {step['dateTime']}")
            print(f"    Notes: {step['notes']}")
            print()

    except Exception as e:
        print(f"Demo failed: {e}")

def simulate_supply_chain():
    """Mô phỏng chuỗi cung ứng hoàn chỉnh"""
    api = ProductTrackingAPI()
    product_id = 'PROD002'
    
    # Các bước trong chuỗi cung ứng
    steps = [
        {
            "location": "Nhà máy B - Đà Nẵng",
            "action": "Sản xuất",
            "actor": "Công nhân D",
            "notes": "Sản phẩm thực phẩm hữu cơ, không chất bảo quản"
        },
        {
            "location": "Kho lạnh - Đà Nẵng",
            "action": "Nhập kho",
            "actor": "Quản kho E",
            "notes": "Bảo quản lạnh -18°C, kiểm tra chất lượng"
        },
        {
            "location": "Cảng Đà Nẵng",
            "action": "Vận chuyển",
            "actor": "Tài xế F",
            "notes": "Vận chuyển bằng container lạnh"
        },
        {
            "location": "Kho phân phối - TP.HCM",
            "action": "Nhập kho",
            "actor": "Quản kho G",
            "notes": "Kiểm tra nhiệt độ và chất lượng khi nhập kho"
        },
        {
            "location": "Siêu thị XYZ - Quận 3, TP.HCM",
            "action": "Xuất kho",
            "actor": "Nhân viên H",
            "notes": "Xuất kho để bán lẻ, kiểm tra hạn sử dụng"
        },
        {
            "location": "Siêu thị XYZ - Quận 3, TP.HCM",
            "action": "Bán hàng",
            "actor": "Nhân viên I",
            "notes": "Bán cho khách hàng, hóa đơn HD002"
        }
    ]
    
    print(f"=== Simulating Supply Chain for Product {product_id} ===\n")
    
    for i, step in enumerate(steps, 1):
        try:
            print(f"{i}. {step['action']} at {step['location']}...")
            tx_hash = api.add_tracking_step(
                product_id,
                step['location'],
                step['action'],
                step['actor'],
                step['notes']
            )
            print(f"   Transaction: {tx_hash}")
            print(f"   Actor: {step['actor']}")
            print(f"   Notes: {step['notes']}\n")
            
        except Exception as e:
            print(f"   Error: {e}\n")
    
    # Hiển thị lịch sử cuối cùng
    try:
        print("Final product history:")
        history = api.get_product_history(product_id)
        for i, step in enumerate(history['history'], 1):
            print(f"  {i}. {step['action']} - {step['location']} ({step['dateTime']})")
    except Exception as e:
        print(f"Error getting final history: {e}")

if __name__ == "__main__":
    # Chạy demo cơ bản
    demonstrate_api()
    
    print("\n" + "="*50 + "\n")
    
    # Chạy mô phỏng chuỗi cung ứng
    simulate_supply_chain()
