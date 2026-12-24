namespace GUA.MSDK
{
	public class MSDKPushService : IPushService
	{
		public static readonly MSDKPushService Instance = new MSDKPushService();

		public event OnResultHandler<GUABaseResult> PushBaseResultEvents;

		public event OnResultHandler<GUAPushResult> PushNotificationEvents;

		private MSDKPushService()
		{
			MSDKPush.PushBaseRetEvent += OnGUAPushBaseRet;
			MSDKPush.PushNotificationEvent += OnGUAPushRet;
		}

		public void RegisterPush(string channel, string account = "")
		{
			MSDKPush.RegisterPush(channel, account);
		}

		public void UnregisterPush(string channel)
		{
			MSDKPush.UnregisterPush(channel);
		}

		public void SetTag(string channel, string tag)
		{
			MSDKPush.SetTag(channel, tag);
		}

		public void DeleteTag(string channel, string tag)
		{
			MSDKPush.DeleteTag(channel, tag);
		}

		public void SetAccount(string channel, string account)
		{
			MSDKPush.SetAccount(channel, account);
		}

		public void DeleteAccount(string channel, string account)
		{
			MSDKPush.DeleteAccount(channel, account);
		}

		public void AddLocalNotification(string channel, GUALocalNotification localNotification)
		{
			MSDKPush.AddLocalNotification(channel, DataConverter.ConvertToMSDK(localNotification));
		}

		public void ClearLocalNotifications(string channel)
		{
			MSDKPush.ClearLocalNotifications(channel);
		}

		private void OnGUAPushBaseRet(MSDKBaseRet msdkRet)
		{
			GUABaseResult gUABaseResult = DataConverter.ConvertToGUA(msdkRet);
			MSDKLog.Log("OnGUAPushBaseRet json= " + gUABaseResult);
			if (PushBaseResultEvents != null)
			{
				try
				{
					PushBaseResultEvents(gUABaseResult);
					return;
				}
				catch (Exception ex)
				{
					MSDKLog.LogError(ex.StackTrace);
					return;
				}
			}
			MSDKLog.LogError("No callback for GUAPushBaseRetEvent !");
		}

		private void OnGUAPushRet(MSDKPushRet msdkRet)
		{
			GUAPushResult gUAPushResult = DataConverter.ConvertToGUA(msdkRet);
			MSDKLog.Log("OnGUAPushRet json= " + gUAPushResult);
			if (PushNotificationEvents != null)
			{
				try
				{
					PushNotificationEvents(gUAPushResult);
					return;
				}
				catch (Exception ex)
				{
					MSDKLog.LogError(ex.StackTrace);
					return;
				}
			}
			MSDKLog.LogError("No callback for GUAPushNotificationEvent !");
		}
	}
}
