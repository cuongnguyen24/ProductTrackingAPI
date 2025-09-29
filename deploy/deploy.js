const { ethers } = require("hardhat");

async function main() {
    console.log("Starting deployment...");

    // Lấy account deployer
    const [deployer] = await ethers.getSigners();
    console.log("Deploying contracts with the account:", deployer.address);
    console.log("Account balance:", (await deployer.provider.getBalance(deployer.address)).toString());

    // Deploy contract
    const ProductTracking = await ethers.getContractFactory("ProductTracking");
    const productTracking = await ProductTracking.deploy();

    await productTracking.waitForDeployment();

    const contractAddress = await productTracking.getAddress();
    console.log("ProductTracking contract deployed to:", contractAddress);

    // Lưu thông tin deployment
    const deploymentInfo = {
        network: "sepolia", // hoặc "mumbai" tùy thuộc vào testnet bạn sử dụng
        contractAddress: contractAddress,
        deployer: deployer.address,
        deploymentTime: new Date().toISOString(),
        blockNumber: await deployer.provider.getBlockNumber()
    };

    console.log("Deployment info:", JSON.stringify(deploymentInfo, null, 2));
    
    // Lưu vào file để sử dụng trong API
    const fs = require('fs');
    fs.writeFileSync('deployment-info.json', JSON.stringify(deploymentInfo, null, 2));
    
    console.log("Deployment completed successfully!");
}

main()
    .then(() => process.exit(0))
    .catch((error) => {
        console.error(error);
        process.exit(1);
    });
