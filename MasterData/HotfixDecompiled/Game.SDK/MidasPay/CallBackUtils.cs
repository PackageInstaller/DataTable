namespace MidasPay
{
	public class CallBackUtils : Singleton<CallBackUtils>
	{
		public void MidasPayCallback(string result)
		{
			ULog.Log("<CallBackUtils> MidasPayCallback message from Java/OC = " + result);
			MidasPayService.Instance.MidasPayCallback(result);
		}

		public void MidasLoginExpiredCallback()
		{
			ULog.Log("<CallBackUtils> MidasLoginExpiredCallback message from Java/OC");
			MidasPayService.Instance.MidasLoginExpiredCallback();
		}

		public void MidasGetLocalPriceCallback(string json)
		{
			ULog.Log("<CallBackUtils> MidasGetLocalPriceCallback message from Java/OC = " + json);
			MidasPayService.Instance.MidasGetLocalPriceCallback(json);
		}

		public void MidasGetIntroPriceCallback(string json)
		{
			ULog.Log("<CallBackUtils> MidasGetIntroPriceCallback message from Java/OC = " + json);
			MidasPayService.Instance.MidasGetIntroPriceCallback(json);
		}

		public void MidasGetReceiptInfoCallback(string json)
		{
			ULog.Log("<CallBackUtils> MidasGetReceiptInfoCallback message from Java/OC = " + json);
			MidasPayService.Instance.MidasReceiptInfoCallback(json);
		}

		public void MidasInitCallback(string result)
		{
			ULog.Log("<CallBackUtils> MidasInitCallback message from Java/OC = " + result);
			MidasPayService.Instance.MidasInitCallback(result);
		}

		public void MidasGetInfoCallback(string json)
		{
			ULog.Log("<CallBackUtils> MidasGetInfoCallback message from Java/OC = " + json);
			APMidasGetInfoResult aPMidasGetInfoResult = new APMidasGetInfoResult(json);
			ULog.Log("<CallBackUtils> MidasGetInfoCallback result.type = " + aPMidasGetInfoResult.type);
			ULog.Log("<CallBackUtils> MidasGetInfoCallback result.ret = " + aPMidasGetInfoResult.ret);
			MidasPayService.Instance.MidasGetInfoFinishCallback(aPMidasGetInfoResult.type, aPMidasGetInfoResult.ret, json);
		}

		public void MidasGetShortOpenidCallback(string json)
		{
			ULog.Log("<CallBackUtils> MidasGetShortOpenidCallback message from Java/OC = " + json);
			APMidasGetInfoResult aPMidasGetInfoResult = new APMidasGetInfoResult(json);
			aPMidasGetInfoResult.type = "get_short_openid";
			ULog.Log("<CallBackUtils> MidasGetShortOpenidCallback result.type = " + aPMidasGetInfoResult.type);
			ULog.Log("<CallBackUtils> MidasGetShortOpenidCallback result.ret = " + aPMidasGetInfoResult.ret);
			MidasPayService.Instance.MidasGetInfoFinishCallback(aPMidasGetInfoResult.type, aPMidasGetInfoResult.ret, json);
		}

		public void MidasReProvidetCallback(string result)
		{
			ULog.Log("<CallBackUtils> MidasReProvidetCallback message from Java/OC = " + result);
			MidasPayService.Instance.MidasReProvidetCallback(result);
		}

		public void MidasQueryPromotionCallback(string result)
		{
			ULog.Log("<CallBackUtils> MidasQueryPromotionCallback message from Java/OC = " + result);
			MidasPayService.Instance.MidasQueryPromotionCallback(result);
		}
	}
}
