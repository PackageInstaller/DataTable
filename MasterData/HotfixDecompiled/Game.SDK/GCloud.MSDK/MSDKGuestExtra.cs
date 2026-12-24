namespace GCloud.MSDK
{
	public class MSDKGuestExtra
	{
		private static readonly string TOOL_CLASS_NAME = "com.itop.gcloud.msdk.api.tools.MSDKTools";

		public static string GetGuestId()
		{
			try
			{
				string text = new AndroidJavaClass(TOOL_CLASS_NAME).CallStatic<string>("getGuestId", Array.Empty<object>());
				MSDKLog.Log("GetGuestId:" + text);
				return text;
			}
			catch (Exception ex)
			{
				MSDKLog.Log("GetGuestId Error:" + ex.Message);
				return null;
			}
		}

		public static void SetGuestId(string guestId)
		{
			try
			{
				new AndroidJavaClass(TOOL_CLASS_NAME).CallStatic("setGuestId", guestId);
				MSDKLog.Log("SetGuestId:" + guestId);
			}
			catch (Exception ex)
			{
				MSDKLog.Log("SetGuestId Error:" + ex.Message);
			}
		}

		public static void RequestRecoverGuest()
		{
			try
			{
				new AndroidJavaClass(TOOL_CLASS_NAME).CallStatic("requestRecoverGuest");
				MSDKLog.Log("RequestRecoverGuest success");
			}
			catch (Exception ex)
			{
				MSDKLog.Log("SetGuestId Error:" + ex.Message);
			}
		}
	}
}
