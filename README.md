# 溫度轉換示範專案

這是一個使用 .NET 6 撰寫的溫度轉換示範專案。

## 如何進行 Git Clone

要複製這個專案，請執行以下命令：

```
git clone https://samnchiu0771@dev.azure.com/samnchiu0771/Azure_DevOps_Sample_TemperatureConverter/_git/Azure_DevOps_Sample_TemperatureConverter
```

## 如何執行這個專案

- 安裝.NET 6  [https://dotnet.microsoft.com/en-us/download/dotnet/6.0](https://dotnet.microsoft.com/en-us/download/dotnet/6.0)，選擇SDK 進行安裝。
- 選擇喜歡的開發工具，推薦使用VSCode [https://code.visualstudio.com/download](VSCode)使用終端機，或直接使用命令提示字元。

```
cd Azure_DevOps_Sample_TemperatureConverter
dotnet build
dotnet run
```

你應該會看到以下畫面：

![alt text](images/dotnetrun.png)

接著將圈起來的這個部分，複製貼上到你的瀏覽器中，應該會看到以下畫面：

![alt text](images/website.png)

## 如何發布這個專案
如果你要發布的目錄為d:/test，請執行以下指令。
```
dotnet publish -o d:/test 
```

你應該會看到以下畫面被執行。
![dotnetpublish](images/dotnetpublish.png)

切到那個目標目錄，你就會看到以下畫面：
![publish_ditrctory](images/publish_ditrctory.png)

你就完成發布了。

**Enjoy it!!!**