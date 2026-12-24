namespace MidasPay
{
	public class MidasPayService : IMidasPayService
	{
		private static string unityVersion = "1.0.3";

		private static MidasPayService instance;

		private static CallBackUtils mCallBackUtils;

		private static bool mHasInited = false;

		private static string appExtend;

		private MidasInitCallback mMidasInitCallback;

		private MidasPayCallback mMidasPayCallback;

		private MidasGetLocalPriceCallback mMidasGetProductCallback;

		private MidasGetIntroPriceCallback mMidasGetIntroPriceCallback;

		private MidasReceiptInfoCallback mMidasReceiptInfoCallback;

		private MidasGetInfoCallback mMidasGetInfoCallback;

		private MidasReprovideCallback mMidasReprovidetCallback;

		private MidasQueryInventoryCallback mMidasQueryInventoryCallback;

		private MidasQueryPromotionCallback mMidasQueryPromotionCallback;

		private string helperClass = "com.tencent.midas.api.UnityPayHelper";

		private AndroidJavaClass helper;

		public static MidasPayService Instance
		{
			get
			{
				if (instance == null)
				{
					mCallBackUtils = Singleton<CallBackUtils>.Instance;
					instance = new MidasPayService();
				}
				return instance;
			}
		}

		private MidasPayService()
		{
		}

		public void SetProcess(string processName)
		{
			ULog.Log("<SetProcess> Call with : " + processName);
			ULog.Log("<SetProcess> Android not support");
		}

		public void Initialize(string idc, string env, string idcInfo, APMidasBaseRequest req, MidasInitCallback callback)
		{
			if (mHasInited)
			{
				ULog.Log("<Initialize> Reinit");
			}
			mMidasInitCallback = callback;
			try
			{
				string text = req.ToString();
				ULog.Log("<Initialize> Call wtih unity version : " + unityVersion + " req json : " + text);
				mHasInited = true;
				helper = new AndroidJavaClass(helperClass);
				if (helper == null)
				{
					ULog.Log("<Initialize> Cannot get Java helper class");
					return;
				}
				helper.CallStatic("Initialize", idc, env, idcInfo, text);
			}
			catch (Exception ex)
			{
				ULog.LogError("<Initialize> Catch exception : " + ex.Message);
			}
		}

		public void Pay(APMidasBaseRequest req, MidasPayCallback callback)
		{
			if (!mHasInited)
			{
				ULog.LogError("<Pay> Please call Initialize first");
				return;
			}
			try
			{
				appExtend = req.appExtends;
				mMidasPayCallback = callback;
				string name = req.GetType().Name;
				string text = req.ToString();
				ULog.Log("<Pay> Pay with type : " + name + " and json : " + text);
				helper = new AndroidJavaClass(helperClass);
				if (helper == null)
				{
					ULog.Log("<Pay> Cannot get Java helper class");
					return;
				}
				helper.CallStatic("Pay", name, text);
			}
			catch (Exception ex)
			{
				ULog.LogError("<Pay> Catch exception : " + ex.Message);
			}
		}

		public void GetInfo(string reqType, APMidasBaseRequest req, MidasGetInfoCallback callback)
		{
			if (!mHasInited)
			{
				ULog.LogError("<GetInfo> Please call Initialize first");
				return;
			}
			try
			{
				mMidasGetInfoCallback = callback;
				string name = req.GetType().Name;
				string text = req.ToString();
				ULog.Log("<GetInfo> GetInfo with type : " + name + " and json : " + text);
				helper = new AndroidJavaClass(helperClass);
				if (helper == null)
				{
					ULog.Log("<GetInfo> Cannot get Java helper class");
					return;
				}
				helper.CallStatic("GetInfo", reqType, name, text);
			}
			catch (Exception ex)
			{
				ULog.LogError("<GetInfo> Catch exception : " + ex.Message);
			}
		}

		public void Reprovide(MidasReprovideCallback callback)
		{
			if (!mHasInited)
			{
				ULog.LogError("<Reprovide> Please call Initialize first");
				return;
			}
			try
			{
				mMidasReprovidetCallback = callback;
				ULog.Log("<Reprovide> Android not support");
			}
			catch (Exception ex)
			{
				ULog.LogError("<Reprovide> Catch exception : " + ex.Message);
			}
		}

		public void LaunchWeb(APMidasBaseRequest req, MidasPayCallback callback)
		{
			if (!mHasInited)
			{
				ULog.LogError("<LaunchWeb> Please call Initialize first");
				return;
			}
			try
			{
				mMidasPayCallback = callback;
				string text = req.ToString();
				ULog.Log("<LaunchWeb> LaunchWeb with json : " + text);
				helper = new AndroidJavaClass(helperClass);
				if (helper == null)
				{
					ULog.Log("<LaunchWeb> Cannot get Java helper class");
					return;
				}
				helper.CallStatic("LaunchWeb", text);
			}
			catch (Exception ex)
			{
				ULog.LogError("<LaunchWeb> Catch exception : " + ex.Message);
			}
		}

		public bool IsPayEnable()
		{
			bool result = true;
			try
			{
				result = true;
			}
			catch (Exception ex)
			{
				ULog.LogError("<IsPayEnable> Catch exception : " + ex.Message);
			}
			return result;
		}

		public void SetLogEnable(bool enable)
		{
			try
			{
				ULog.setLevel(ULog.Level.Log);
				ULog.Log("<SetLogEnable> status : " + enable);
				helper = new AndroidJavaClass(helperClass);
				if (helper == null)
				{
					ULog.Log("<SetLogEnable> Cannot get Java helper class");
					return;
				}
				helper.CallStatic("SetLogEnable", enable);
			}
			catch (Exception ex)
			{
				ULog.LogError("<SetLogEnable> Catch exception : " + ex.Message);
			}
		}

		public string GetMidasSDKVersion()
		{
			string result = "";
			try
			{
				helper = new AndroidJavaClass(helperClass);
				if (helper == null)
				{
					ULog.Log("<GetMidasSDKVersion> Cannot get Java helper class");
				}
				else
				{
					result = helper.CallStatic<string>("GetMidasSDKVersion", Array.Empty<object>());
				}
			}
			catch (Exception ex)
			{
				ULog.LogError("<GetMidasSDKVersion> Catch exception : " + ex.Message);
			}
			return result;
		}

		public void SetPath(string path)
		{
			try
			{
				helper = new AndroidJavaClass(helperClass);
				if (helper == null)
				{
					ULog.Log("<SetPath> Cannot get Java helper class");
					return;
				}
				helper.CallStatic("SetPath", path);
			}
			catch (Exception ex)
			{
				ULog.LogError("<SetPath> Catch exception : " + ex.Message);
			}
		}

		public void CouponsRollBack(string s)
		{
			try
			{
				ULog.Log("<CouponsRollBack> CouponsRollBack s : " + s);
				helper = new AndroidJavaClass(helperClass);
				if (helper == null)
				{
					ULog.LogError("<CouponsRollBack> Cannot get Java helper class");
					return;
				}
				helper.CallStatic("CouponsRollBack", s);
			}
			catch (Exception ex)
			{
				ULog.LogError("<CouponsRollBack> Catch exception : " + ex.Message);
			}
		}

		public void GetLocalPrice(string channel, List<string> productList, MidasGetLocalPriceCallback callback)
		{
			if (!mHasInited)
			{
				ULog.LogError("<GetLocalPrice> Please call Initialize first");
				return;
			}
			try
			{
				mMidasGetProductCallback = callback;
				if (productList == null || productList.Count == 0)
				{
					ULog.LogError("<GetLocalPrice> ProductList is empty");
					return;
				}
				string text = Json.Serialize(productList);
				ULog.Log("<GetLocalPrice> ProductList:" + text);
				ULog.Log("<GetLocalPrice> Android not support");
			}
			catch (Exception ex)
			{
				ULog.LogError("<GetLocalPrice> Catch exception : " + ex.Message);
			}
		}

		public void GetIntroPrice(string channel, List<string> productList, MidasGetIntroPriceCallback callback)
		{
			if (!mHasInited)
			{
				ULog.LogError("<GetIntroPrice> Please call Initialize first");
				return;
			}
			try
			{
				mMidasGetIntroPriceCallback = callback;
				if (productList == null || productList.Count == 0)
				{
					ULog.LogError("<GetIntroPrice> ProductList is empty");
					return;
				}
				string text = Json.Serialize(productList);
				ULog.Log("<GetIntroPrice> ProductList:" + text);
				ULog.Log("<GetIntroPrice> Android not support");
			}
			catch (Exception ex)
			{
				ULog.LogError("<GetIntroPrice> Catch exception : " + ex.Message);
			}
		}

		public void GetIAPReceiptInfo(int type, MidasReceiptInfoCallback callback)
		{
			if (!mHasInited)
			{
				ULog.LogError("<GetIAPReceiptInfo> Please call Initialize first");
				return;
			}
			try
			{
				mMidasReceiptInfoCallback = callback;
				ULog.Log("<GetIAPReceiptInfo> Android not support");
			}
			catch (Exception ex)
			{
				ULog.LogError("<GetIAPReceiptInfo> Catch exception : " + ex.Message);
			}
		}

		public void setCutoutEnable(bool enable)
		{
			try
			{
				ULog.setLevel(ULog.Level.Log);
				ULog.Log("<setCutoutEnable> status : " + enable);
				helper = new AndroidJavaClass(helperClass);
				if (helper == null)
				{
					ULog.Log("<setCutoutEnable> Cannot get Java helper class");
					return;
				}
				helper.CallStatic("setCutoutEnable", enable);
			}
			catch (Exception ex)
			{
				ULog.LogError("<setCutoutEnable> Catch exception : " + ex.Message);
			}
		}

		public void GetGarenaProductInfo(APMidasBaseRequest request, MidasGetLocalPriceCallback callback)
		{
			ULog.LogError("<GetGarenaProductInfo> Function is deprecated in local");
		}

		public void ScanGoogleInventory(int serverId, int roleId, MidasQueryPromotionCallback callback)
		{
			ULog.LogError("<ScanGoogleInventory> Function is deprecated in local");
		}

		public void setUseGetTransactionInfoEnable(bool enable)
		{
			ULog.Log("<SetUseGetTransactionInfoEnable> Call with : " + enable);
			ULog.Log("<SetUseGetTransactionInfoEnable> Android not support");
		}

		public void MidasPayCallback(string result)
		{
			if (mMidasPayCallback != null)
			{
				APMidasResponse aPMidasResponse = new APMidasResponse(result);
				aPMidasResponse.appExtends = appExtend;
				mMidasPayCallback.OnMidasPayFinished(aPMidasResponse);
				mMidasPayCallback = null;
			}
		}

		public void MidasLoginExpiredCallback()
		{
			if (mMidasPayCallback != null)
			{
				mMidasPayCallback.OnMidasLoginExpired();
				mMidasPayCallback = null;
			}
		}

		public void MidasInitCallback(string result)
		{
			if (mMidasInitCallback != null)
			{
				Dictionary<string, object> result2 = Json.Deserialize(result) as Dictionary<string, object>;
				mMidasInitCallback.OnMidasInitFinished(result2);
			}
		}

		public void MidasGetInfoFinishCallback(string type, int retCode, string json)
		{
			if (mMidasGetInfoCallback != null)
			{
				mMidasGetInfoCallback.GetInfoFinished(type, retCode, json);
				mMidasGetInfoCallback = null;
			}
		}

		public void MidasGetLocalPriceCallback(string resul)
		{
			if (mMidasGetProductCallback != null)
			{
				Dictionary<string, object> result = Json.Deserialize(resul) as Dictionary<string, object>;
				mMidasGetProductCallback.OnMidasGetProdcut(result);
				mMidasGetProductCallback = null;
			}
		}

		public void MidasGetIntroPriceCallback(string resul)
		{
			if (mMidasGetIntroPriceCallback != null)
			{
				Dictionary<string, object> result = Json.Deserialize(resul) as Dictionary<string, object>;
				mMidasGetIntroPriceCallback.OnMidasGetIntroPrice(result);
				mMidasGetIntroPriceCallback = null;
			}
		}

		public void MidasReceiptInfoCallback(string result)
		{
			if (mMidasReceiptInfoCallback != null)
			{
				Dictionary<string, object> result2 = Json.Deserialize(result) as Dictionary<string, object>;
				mMidasReceiptInfoCallback.OnMidasGetReceiptInfo(result2);
				mMidasReceiptInfoCallback = null;
			}
		}

		public void MidasReProvidetCallback(string result)
		{
			if (mMidasReprovidetCallback != null)
			{
				Dictionary<string, object> result2 = Json.Deserialize(result) as Dictionary<string, object>;
				mMidasReprovidetCallback.OnMidasReprovideFinished(result2);
				mMidasReprovidetCallback = null;
			}
		}

		public void MidasQueryPurchaseInventoryCallback(string result)
		{
			if (mMidasQueryInventoryCallback != null)
			{
				mMidasQueryInventoryCallback.OnQueryInventoryCallback(result);
				mMidasQueryInventoryCallback = null;
			}
		}

		public void MidasQueryPromotionCallback(string result)
		{
			if (mMidasQueryPromotionCallback != null)
			{
				mMidasQueryPromotionCallback.OnQueryPromotionCallback(result);
				mMidasQueryInventoryCallback = null;
			}
		}
	}
}
