namespace Game.Base.Runtime.Network
{
	public static class NetworkSettings
	{
		public static bool UseIPv6 = (byte)(0) != 0;

		public static bool CheckUDPRemoteIP = (byte)(1) != 0;
	}
}
