namespace FrameSync.Utils
{
	public class VersionUtils
	{
		public static string GetValidVerString(ulong clientVersion)
		{
			uint appVer = GetAppVer(clientVersion);
			uint resVer = GetResVer(clientVersion);
			return GetValidVerStringInternal(appVer) + "_" + GetValidVerStringInternal(resVer);
		}

		public static ulong GetValidVer(string vername)
		{
			string[] array = vername.Split(new char[1] { '_' });
			return GetValidVer(array[0], array[1]);
		}

		public static ulong GetValidVer(string appVername, string resVername)
		{
			uint validVerInternal = GetValidVerInternal(appVername);
			uint validVerInternal2 = GetValidVerInternal(resVername);
			return (ulong)(((long)(validVerInternal / 1000000) * 1000000L << 32) | (validVerInternal2 / 1000000 * 1000000));
		}

		public static ulong GetValidVer(ulong clientVersion)
		{
			uint appVer = GetAppVer(clientVersion);
			uint resVer = GetResVer(clientVersion);
			return (ulong)(((long)(appVer / 1000000) * 1000000L << 32) | (resVer / 1000000 * 1000000));
		}

		public static uint GetAppVer(ulong ver64)
		{
			return (uint)(ver64 >> 32);
		}

		public static uint GetResVer(ulong ver64)
		{
			return (uint)(ver64 & 0xFFFFFFFFu);
		}

		private static string GetValidVerStringInternal(uint vernum)
		{
			uint num = vernum / 100000000;
			vernum %= 100000000;
			uint num2 = vernum / 1000000;
			vernum %= 1000000;
			return num + "." + num2;
		}

		private static uint GetValidVerInternal(string verstr)
		{
			string[] array = verstr.Split(new char[1] { '.' });
			return array[0].ToUInt() * 100000000 + array[1].ToUInt() * 1000000;
		}
	}
}
