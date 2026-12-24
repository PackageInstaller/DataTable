namespace GCloud.MSDK
{
	public class MSDKSensitive
	{
		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern void setCouldCollectSensitiveInfoAdapter(bool couldCollect);

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern void setSensitiveInfoAdapter([MarshalAs(UnmanagedType.LPStr)] string jsonInfo);

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern void setCollectSensitiveInfoAdapter([MarshalAs(UnmanagedType.LPStr)] string jsonInfo);

		public static void SetCouldCollectSensitiveInfo(bool couldCollect)
		{
			try
			{
				MSDKLog.Log("Set could collect sensitive info = " + couldCollect);
				setCouldCollectSensitiveInfoAdapter(couldCollect);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("SetCouldCollectSensitiveInfo with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void SetSensitiveInfo(string jsonInfo)
		{
			try
			{
				MSDKLog.Log("Set sensitive info = " + jsonInfo);
				setSensitiveInfoAdapter(jsonInfo);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("SetSensitiveInfo with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void SetCollectSensitiveInfo(string jsonInfo)
		{
			try
			{
				MSDKLog.Log("Set could collect sensitive info single switch = " + jsonInfo);
				setCollectSensitiveInfoAdapter(jsonInfo);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("SetCollectSensitiveInfo with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}
	}
}
