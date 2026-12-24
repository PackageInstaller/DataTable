namespace GCloud.MSDK
{
	public class MSDKPxVM
	{
		public static event OnMSDKRetEventHandler<MSDKPxVMRet> PxVMRetEvent;

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern void pxVMOpenUrlAdapter([MarshalAs(UnmanagedType.LPStr)] string url);

		public static void OpenUrl(string url)
		{
			try
			{
				pxVMOpenUrlAdapter(url);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("OpenUrl with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		internal static void OnPxVMRet(string json)
		{
			MSDKLog.Log("OnPxVMRet  json= " + json);
			if (PxVMRetEvent != null)
			{
				MSDKPxVMRet ret = new MSDKPxVMRet(json);
				try
				{
					PxVMRetEvent(ret);
				}
				catch (Exception ex)
				{
					MSDKLog.LogError(ex.StackTrace);
				}
			}
		}
	}
}
