// SPDX-License-Identifier: MIT
pragma solidity ^0.8.19;

contract ProductTracking {
    // Struct để lưu thông tin từng bước di chuyển
    struct TrackingStep {
        string productId; // Mã sản phẩm
        string location; // Vị trí hiện tại
        string action; // Hành động (sản xuất, vận chuyển, nhập kho, xuất kho, v.v.)
        uint256 timestamp; // Thời gian
        string actor; // Người thực hiện (tùy chọn)
        string notes; // Ghi chú bổ sung (tùy chọn)
    }

    // Mapping để lưu lịch sử theo mã sản phẩm
    mapping(string => TrackingStep[]) public productHistory;

    // Event để log khi có bước mới được thêm
    event TrackingStepAdded(
        string indexed productId,
        string location,
        string action,
        uint256 timestamp,
        string actor
    );

    // Hàm để thêm bước di chuyển mới
    function addTrackingStep(
        string memory _productId,
        string memory _location,
        string memory _action,
        string memory _actor,
        string memory _notes
    ) public {
        require(bytes(_productId).length > 0, "Product ID cannot be empty");
        require(bytes(_location).length > 0, "Location cannot be empty");
        require(bytes(_action).length > 0, "Action cannot be empty");

        TrackingStep memory newStep = TrackingStep({
            productId: _productId,
            location: _location,
            action: _action,
            timestamp: block.timestamp,
            actor: _actor,
            notes: _notes
        });

        productHistory[_productId].push(newStep);

        emit TrackingStepAdded(
            _productId,
            _location,
            _action,
            block.timestamp,
            _actor
        );
    }

    // Hàm để lấy lịch sử đầy đủ của một sản phẩm
    function getProductHistory(
        string memory _productId
    ) public view returns (TrackingStep[] memory) {
        return productHistory[_productId];
    }

    // Hàm để lấy số lượng bước trong lịch sử của một sản phẩm
    function getHistoryLength(
        string memory _productId
    ) public view returns (uint256) {
        return productHistory[_productId].length;
    }

    // Hàm để lấy bước cuối cùng của một sản phẩm
    function getLastStep(
        string memory _productId
    ) public view returns (TrackingStep memory) {
        require(
            productHistory[_productId].length > 0,
            "No tracking history found"
        );
        return
            productHistory[_productId][productHistory[_productId].length - 1];
    }

    // Hàm để kiểm tra xem sản phẩm có tồn tại trong hệ thống không
    function productExists(
        string memory _productId
    ) public view returns (bool) {
        return productHistory[_productId].length > 0;
    }
}
