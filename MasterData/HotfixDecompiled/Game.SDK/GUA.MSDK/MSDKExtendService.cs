namespace GUA.MSDK
{
	public class MSDKExtendService : IExtendService
	{
		public static readonly MSDKExtendService Instance = new MSDKExtendService();

		public event OnResultHandler<GUAExtendResult> ExtendRetEvents;

		private MSDKExtendService()
		{
			MSDKExtend.ExtendRetEvent += OnGUAExtendRet;
		}

		public string Invoke(string channel, string extendMethodName, string paramsJson)
		{
			return MSDKExtend.Invoke(channel, extendMethodName, paramsJson);
		}

		internal void OnGUAExtendRet(MSDKExtendRet msdkRet)
		{
			GUAExtendResult gUAExtendResult = DataConverter.ConvertToGUA(msdkRet);
			MSDKLog.Log("OnGUAExtendRet json= " + gUAExtendResult);
			if (ExtendRetEvents != null)
			{
				try
				{
					ExtendRetEvents(gUAExtendResult);
					return;
				}
				catch (Exception ex)
				{
					MSDKLog.LogError(ex.StackTrace);
					return;
				}
			}
			MSDKLog.LogError("No callback for GUAExtendRetEvent !");
		}
	}
}
