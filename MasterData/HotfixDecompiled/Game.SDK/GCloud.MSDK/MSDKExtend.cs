namespace GCloud.MSDK
{
	public class MSDKExtend
	{
		public static event OnMSDKRetEventHandler<MSDKExtendRet> ExtendRetEvent;

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern string extendInvokeAdapter([MarshalAs(UnmanagedType.LPStr)] string channel, [MarshalAs(UnmanagedType.LPStr)] string extendMethodName, [MarshalAs(UnmanagedType.LPStr)] string paramsJson);

		public static string Invoke(string channel, string extendMethodName, string paramsJson)
		{
			string result = "";
			try
			{
				MSDKLog.Log("Extend Invoke channel=" + channel + " extendMethodName=" + extendMethodName + " paramsJson=" + paramsJson);
				result = extendInvokeAdapter(channel, extendMethodName, paramsJson);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("MSDKExtend Invoke with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
			return result;
		}

		internal static void OnExtendRet(string json)
		{
			MSDKLog.Log("OnExtendRet json= " + json);
			if (ExtendRetEvent != null)
			{
				MSDKExtendRet ret = new MSDKExtendRet(json);
				try
				{
					ExtendRetEvent(ret);
					return;
				}
				catch (Exception ex)
				{
					MSDKLog.LogError(ex.StackTrace);
					return;
				}
			}
			MSDKLog.LogError("No callback for ExtendRetEvent !");
		}
	}
}
