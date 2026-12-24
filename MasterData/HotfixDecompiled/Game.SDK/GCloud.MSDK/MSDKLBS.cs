namespace GCloud.MSDK
{
	public class MSDKLBS
	{
		public static event OnMSDKRetEventHandler<MSDKLBSLocationRet> LBSLocationRetEvent;

		public static event OnMSDKRetEventHandler<MSDKLBSRelationRet> LBSRelationRetEvent;

		public static event OnMSDKRetEventHandler<MSDKLBSIPInfoRet> LBSIPInfoRetEvent;

		public static event OnMSDKRetEventHandler<MSDKBaseRet> LBSRetEvent;

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern void getLocationAdapter();

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern void getNearbyAdapter();

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern void clearLocationAdapter();

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern void getIPInfoAdapter();

		public static void GetLocation()
		{
			try
			{
				MSDKLog.Log("GetLocation");
				getLocationAdapter();
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("getLocationAdapter with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void ClearLocation()
		{
			try
			{
				MSDKLog.Log("ClearLocation ");
				clearLocationAdapter();
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("ClearLocation with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void GetNearby()
		{
			try
			{
				MSDKLog.Log("GetNearby ");
				getNearbyAdapter();
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("GetNearby with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void GetIPInfo()
		{
			try
			{
				MSDKLog.Log("GetIPInfo jsonJsParam=");
				getIPInfoAdapter();
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("GetIPInfo with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		internal static void OnLBSLocationRet(string json)
		{
			MSDKLog.Log("OnLBSLocationRet  json= " + json);
			if (LBSLocationRetEvent != null)
			{
				MSDKLBSLocationRet ret = new MSDKLBSLocationRet(json);
				try
				{
					LBSLocationRetEvent(ret);
					return;
				}
				catch (Exception ex)
				{
					MSDKLog.LogError(ex.StackTrace);
					return;
				}
			}
			MSDKLog.LogError("No callback for OnLBSLocationRet !");
		}

		internal static void OnLBSRelationRet(string json)
		{
			MSDKLog.Log("OnLBSRelationRet  json= " + json);
			if (LBSRelationRetEvent != null)
			{
				MSDKLBSRelationRet ret = new MSDKLBSRelationRet(json);
				try
				{
					LBSRelationRetEvent(ret);
					return;
				}
				catch (Exception ex)
				{
					MSDKLog.LogError(ex.StackTrace);
					return;
				}
			}
			MSDKLog.LogError("No callback for OnLBSRelationRet !");
		}

		internal static void OnLBSIPInfoRet(string json)
		{
			MSDKLog.Log("OnLBSIPInfoRet  json= " + json);
			if (LBSIPInfoRetEvent != null)
			{
				MSDKLBSIPInfoRet ret = new MSDKLBSIPInfoRet(json);
				try
				{
					LBSIPInfoRetEvent(ret);
					return;
				}
				catch (Exception ex)
				{
					MSDKLog.LogError(ex.StackTrace);
					return;
				}
			}
			MSDKLog.LogError("No callback for OnLBSIPInfoRet !");
		}

		internal static void OnLBSBaseRet(string json)
		{
			MSDKLog.Log("OnLBSBaseRet  json= " + json);
			if (LBSRetEvent != null)
			{
				MSDKBaseRet ret = new MSDKBaseRet(json);
				try
				{
					LBSRetEvent(ret);
					return;
				}
				catch (Exception ex)
				{
					MSDKLog.LogError(ex.StackTrace);
					return;
				}
			}
			MSDKLog.LogError("No callback for OnLBSBaseRet !");
		}
	}
}
