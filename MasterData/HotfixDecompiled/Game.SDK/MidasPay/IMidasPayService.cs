namespace MidasPay
{
	public interface IMidasPayService
	{
		void SetProcess(string processName);

		void SetLogEnable(bool enable);

		void Initialize(string idc, string env, string idcInfo, APMidasBaseRequest req, MidasInitCallback callback);

		void Pay(APMidasBaseRequest req, MidasPayCallback callback);

		bool IsPayEnable();

		void GetInfo(string reqType, APMidasBaseRequest req, MidasGetInfoCallback callback);

		void Reprovide(MidasReprovideCallback callback);

		string GetMidasSDKVersion();

		void LaunchWeb(APMidasBaseRequest req, MidasPayCallback callback);

		void SetPath(string path);

		void CouponsRollBack(string s);

		void GetLocalPrice(string channel, List<string> productList, MidasGetLocalPriceCallback callback);

		void GetIntroPrice(string channel, List<string> productList, MidasGetIntroPriceCallback callback);

		void GetIAPReceiptInfo(int type, MidasReceiptInfoCallback callback);

		void GetGarenaProductInfo(APMidasBaseRequest request, MidasGetLocalPriceCallback callback);

		void ScanGoogleInventory(int serverId, int roleId, MidasQueryPromotionCallback callback);

		void setCutoutEnable(bool enable);

		void setUseGetTransactionInfoEnable(bool enable);
	}
}
