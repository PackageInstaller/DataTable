namespace GCloud.MSDK
{
	public class MSDKMinors
	{
		public static event OnMSDKRetEventHandler<MSDKBaseRet> TrunOnRetEvent;

		public static event OnMSDKRetEventHandler<MSDKBaseRet> TrunOffRetEvent;

		public static event OnMSDKRetEventHandler<MSDKBaseRet> VerifyCredentialRetEvent;

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern string MSDKUnity_getMinorsInfoAdapter();

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern void MSDKUnity_turnOnMinorsAdapter();

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern void MSDKUnity_turnOffMinorsAdapter();

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern void MSDKUnity_verifyCredentialMinorsAdapter();

		public static MSDKMinorsInfo GetMinorsInfo()
		{
			try
			{
				string text = MSDKUnity_getMinorsInfoAdapter();
				MSDKLog.Log("GetMinorsInfo json= " + text);
				return new MSDKMinorsInfo(text);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("MSDKUnity_getMinorsInfoAdapter with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
			return null;
		}

		public static void TurnOn()
		{
			try
			{
				MSDKUnity_turnOnMinorsAdapter();
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("MSDKUnity_turnOnMinorsAdapter with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void TurnOff()
		{
			try
			{
				MSDKUnity_turnOffMinorsAdapter();
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("MSDKUnity_turnOffMinorsAdapter with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void VerifyCredential()
		{
			try
			{
				MSDKUnity_verifyCredentialMinorsAdapter();
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("MSDKUnity_verifyCredentialMinorsAdapter with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		internal static void OnMinorsTurnOnRet(string json)
		{
			MSDKLog.Log("OnMinorsTurnOnRet  json= " + json);
			if (TrunOnRetEvent != null)
			{
				MSDKBaseRet ret = new MSDKBaseRet(json);
				try
				{
					TrunOnRetEvent(ret);
					return;
				}
				catch (Exception ex)
				{
					MSDKLog.LogError(ex.StackTrace);
					return;
				}
			}
			MSDKLog.LogError("No callback for MinorsTrunOnRetEvent !");
		}

		internal static void OnMinorsTurnOffRet(string json)
		{
			MSDKLog.Log("OnMinorsTurnOffRet  json= " + json);
			if (TrunOffRetEvent != null)
			{
				MSDKBaseRet ret = new MSDKBaseRet(json);
				try
				{
					TrunOffRetEvent(ret);
					return;
				}
				catch (Exception ex)
				{
					MSDKLog.LogError(ex.StackTrace);
					return;
				}
			}
			MSDKLog.LogError("No callback for MinorsTrunOffRetEvent !");
		}

		internal static void OnMinorsVerifyCredentialRet(string json)
		{
			MSDKLog.Log("OnMinorsVerifyCredentialRet  json= " + json);
			if (VerifyCredentialRetEvent != null)
			{
				MSDKBaseRet ret = new MSDKBaseRet(json);
				try
				{
					VerifyCredentialRetEvent(ret);
					return;
				}
				catch (Exception ex)
				{
					MSDKLog.LogError(ex.StackTrace);
					return;
				}
			}
			MSDKLog.LogError("No callback for MinorsTrunOffRetEvent !");
		}
	}
}
