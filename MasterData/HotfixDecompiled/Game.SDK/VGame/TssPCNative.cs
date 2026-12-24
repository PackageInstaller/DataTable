namespace VGame
{
	public static class TssPCNative
	{
		public const uint AccountTypeCommonId = 601u;

		public const int MaxAccountIdLength = 64;

		public const int MaxPacketLength = 2048;

		public static bool IsInitialized { get; private set; }

		public static bool IsLoggedIn { get; private set; }

		public static bool IsValidAccountId(string accountId)
		{
			if (string.IsNullOrEmpty(accountId) || accountId.Length > 64)
			{
				return false;
			}
			foreach (char c in accountId)
			{
				if (c < '!' || c > '~')
				{
					return false;
				}
			}
			return true;
		}

		public static AceSdkResult Initialize()
		{
			return AceSdkResult.ACE_SDK_RESULT_NOT_SUPPORTED;
		}

		public static AceSdkResult LogIn(string accountId, uint accountType, uint worldId, string loginTicket)
		{
			return AceSdkResult.ACE_SDK_RESULT_NOT_SUPPORTED;
		}

		public static AceSdkResult LogOut()
		{
			return AceSdkResult.ACE_SDK_RESULT_NOT_SUPPORTED;
		}

		public static void Shutdown()
		{
		}

		public static bool TryGetPacket(out byte[] packet)
		{
			packet = null;
			return false;
		}

		public static AceSdkResult OnPacketReceived(byte[] packet)
		{
			return AceSdkResult.ACE_SDK_RESULT_NOT_SUPPORTED;
		}

		public static bool TryGetLightFeaturePacket(out byte[] packet)
		{
			packet = null;
			return false;
		}

		public static AceSdkResult OnLightFeatureReceived(byte[] data, string name, uint crc)
		{
			return AceSdkResult.ACE_SDK_RESULT_NOT_SUPPORTED;
		}

		public static void ShowInitFailedDialog(AceSdkResult result)
		{
		}
	}
}
