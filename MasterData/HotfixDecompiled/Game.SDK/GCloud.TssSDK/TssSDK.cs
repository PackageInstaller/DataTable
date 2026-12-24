namespace GCloud.TssSDK
{
	public static class TssSDK
	{
		[StructLayout(LayoutKind.Sequential)]
		private class AntiDataInfo
		{
			public ushort anti_data_len;

			public IntPtr anti_data;
		}

		[StructLayout(LayoutKind.Sequential)]
		private class SecScanInfo
		{
			public int sec_scan_status;

			public ushort scan_data_len;

			public IntPtr scan_data;
		}

		internal const string LibName = "tersafe";

		public static void Init(int gameId)
		{
			TssSDKInit(gameId);
		}

		public static void InitEx(int gameId, string key)
		{
			TssSDKInitEx(gameId, key);
		}

		public static void SetUserInfo(int entryId, string openId)
		{
			TssSDKSetUserInfo(entryId, openId);
		}

		public static void SetUserInfoWithLicense(int entryId, string openId, string license)
		{
			TssSDKSetUserInfoWithLicense(entryId, openId, license);
		}

		public static void OnPause()
		{
			TssSDKOnPause();
		}

		public static void OnResume()
		{
			TssSDKOnResume();
		}

		public static byte[] GetReportData()
		{
			IntPtr intPtr = TssSDKGetReportData();
			if (intPtr == IntPtr.Zero)
			{
				return null;
			}
			ushort num = (ushort)Marshal.ReadInt16(intPtr, 0);
			IntPtr intPtr2 = ReadIntPtr(intPtr, 2);
			if (intPtr2 == IntPtr.Zero)
			{
				TssSDKDelReportData(intPtr);
				return null;
			}
			byte[] array = new byte[num];
			Marshal.Copy(intPtr2, array, 0, num);
			TssSDKDelReportData(intPtr);
			return array;
		}

		public static void OnRecvData(byte[] data)
		{
			TssSDKOnRecvData(data, data.Length);
		}

		public static byte[] GetReportData2()
		{
			IntPtr intPtr = TssSDKGetReportData2();
			if (intPtr == IntPtr.Zero)
			{
				return null;
			}
			ushort num = (ushort)Marshal.ReadInt16(intPtr, 0);
			IntPtr intPtr2 = ReadIntPtr(intPtr, 2);
			if (intPtr2 == IntPtr.Zero || num > 2048)
			{
				return null;
			}
			byte[] array = new byte[num];
			Marshal.Copy(intPtr2, array, 0, num);
			return array;
		}

		public static byte[] GetReportData3()
		{
			IntPtr intPtr = TssSDKGetReportData3();
			if (intPtr == IntPtr.Zero)
			{
				return null;
			}
			ushort num = (ushort)Marshal.ReadInt16(intPtr, 0);
			IntPtr intPtr2 = ReadIntPtr(intPtr, 2);
			if (intPtr2 == IntPtr.Zero || num > 2048)
			{
				TssSDKDelReportData3(intPtr);
				return null;
			}
			byte[] array = new byte[num];
			Marshal.Copy(intPtr2, array, 0, num);
			TssSDKDelReportData3(intPtr);
			return array;
		}

		public static byte[] GetReportData4(uint token)
		{
			IntPtr intPtr = TssSDKGetReportData4(token);
			if (intPtr == IntPtr.Zero)
			{
				return null;
			}
			int num = Marshal.ReadInt32(intPtr, 0);
			ushort num2 = (ushort)Marshal.ReadInt16(intPtr, 4);
			IntPtr intPtr2 = ReadIntPtr(intPtr, 6);
			if (num == 0 || intPtr2 == IntPtr.Zero || num2 == 0)
			{
				TssSDKDelReportData4(intPtr);
				return null;
			}
			byte[] array = new byte[num2];
			Marshal.Copy(intPtr2, array, 0, num2);
			TssSDKDelReportData4(intPtr);
			return array;
		}

		public static void OnRecvSignature(string name, byte[] buf, uint buf_len, uint crc)
		{
			TssSDKOnRecvSignature(name, buf, buf_len, crc);
		}

		public static void SetLocale(int locale_id)
		{
			string cmd = "SetLocaleId:" + locale_id;
			TssSDKIoctl(18, cmd);
		}

		public static void EnableGameReport()
		{
			TssSDKIoctl(18, "EnableGameReport");
		}

		public static string Ioctl(int request, string cmd)
		{
			IntPtr intPtr = TssSDKIoctl(request, cmd);
			if (intPtr == IntPtr.Zero)
			{
				return null;
			}
			AntiDataInfo antiDataInfo = new AntiDataInfo();
			antiDataInfo.anti_data_len = (ushort)Marshal.ReadInt16(intPtr, 0);
			antiDataInfo.anti_data = ReadIntPtr(intPtr, 2);
			byte[] array = new byte[antiDataInfo.anti_data_len];
			Marshal.Copy(antiDataInfo.anti_data, array, 0, antiDataInfo.anti_data_len);
			TssSDKFree(intPtr);
			return Encoding.ASCII.GetString(array);
		}

		private static bool Is64bit()
		{
			return IntPtr.Size == 8;
		}

		private static bool Is32bit()
		{
			return IntPtr.Size == 4;
		}

		private static IntPtr ReadIntPtr(IntPtr addr, int off)
		{
			IntPtr result = IntPtr.Zero;
			if (Is64bit())
			{
				long value = Marshal.ReadInt64(addr, off);
				result = new IntPtr(value);
			}
			else if (Is32bit())
			{
				int value2 = Marshal.ReadInt32(addr, off);
				result = new IntPtr(value2);
			}
			return result;
		}

		[DllImport("tersafe")]
		private static extern void TssSDKInit(int gameID);

		[DllImport("tersafe")]
		private static extern void TssSDKInitEx(int gameID, string key);

		[DllImport("tersafe")]
		private static extern void TssSDKSetUserInfo(int entryId, string openId);

		[DllImport("tersafe")]
		private static extern void TssSDKSetUserInfoWithLicense(int entryId, string openId, string license);

		[DllImport("tersafe")]
		private static extern void TssSDKOnPause();

		[DllImport("tersafe")]
		private static extern void TssSDKOnResume();

		[DllImport("tersafe")]
		private static extern IntPtr TssSDKGetReportData();

		[DllImport("tersafe")]
		private static extern IntPtr TssSDKGetReportData2();

		[DllImport("tersafe")]
		private static extern IntPtr TssSDKGetReportData3();

		[DllImport("tersafe")]
		private static extern IntPtr TssSDKGetReportData4(uint token);

		[DllImport("tersafe")]
		private static extern void TssSDKDelReportData(IntPtr info);

		[DllImport("tersafe")]
		private static extern void TssSDKDelReportData3(IntPtr info);

		[DllImport("tersafe")]
		private static extern void TssSDKDelReportData4(IntPtr info);

		[DllImport("tersafe")]
		private static extern void TssSDKOnRecvData(byte[] data, int data_len);

		[DllImport("tersafe")]
		private static extern IntPtr TssSDKIoctl(int request, string cmd);

		[DllImport("tersafe")]
		private static extern void TssSDKFree(IntPtr info);

		[DllImport("tersafe")]
		private static extern int TssSDKOnRecvSignature(string name, byte[] data, uint data_len, uint crc);
	}
}
