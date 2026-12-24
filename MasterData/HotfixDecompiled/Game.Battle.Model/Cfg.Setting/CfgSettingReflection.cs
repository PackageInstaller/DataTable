namespace Cfg.Setting
{
	public static class CfgSettingReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgSettingReflection()
		{
			string[] array = new string[13];
			array[ExprUtility.Multiply((-1691519837), (0))] = "ChZjb25mL2NmZ19zZXR0aW5nLnByb3RvEgtjZmcuc2V0dGluZxobY29uZi9j";
			array[1] = "Zmdfc2V0dGluZ19lbnVtLnByb3RvIu0CCg5DQ2xpZW50VmVyc2lvbhILCgNJ";
			array[2] = "ZHgYASABKAUSNQoNSW9zQXBwVmVyc2lvbhgCIAEoCzIeLmNmZy5zZXR0aW5n";
			array[3] = "LkNsaWVudFZlcnNpb25JbmZvEjUKDUlvc1Jlc1ZlcnNpb24YAyABKAsyHi5j";
			array[ExprUtility.Add((2018297415), (-2018297411))] = "Zmcuc2V0dGluZy5DbGllbnRWZXJzaW9uSW5mbxI5ChFBbmRyb2lkQXBwVmVy";
			array[5] = "c2lvbhgEIAEoCzIeLmNmZy5zZXR0aW5nLkNsaWVudFZlcnNpb25JbmZvEjkK";
			array[6] = "EUFuZHJvaWRSZXNWZXJzaW9uGAUgASgLMh4uY2ZnLnNldHRpbmcuQ2xpZW50";
			array[7] = "VmVyc2lvbkluZm8SNAoMUENBcHBWZXJzaW9uGAYgASgLMh4uY2ZnLnNldHRp";
			array[8] = "bmcuQ2xpZW50VmVyc2lvbkluZm8SNAoMUENSZXNWZXJzaW9uGAcgASgLMh4u";
			array[9] = "Y2ZnLnNldHRpbmcuQ2xpZW50VmVyc2lvbkluZm8iQAoRQ2xpZW50VmVyc2lv";
			array[10] = "bkluZm8SEwoLbWluX3ZlcnNpb24YASABKAUSFgoObGF0ZXN0X3ZlcnNpb24Y";
			array[11] = "AiABKAUiRQoPVGJDbGllbnRWZXJzaW9uEjIKCWRhdGFfbGlzdBgBIAMoCzIb";
			array[ExprUtility.Xor((-2121671537), (-2121671549))] = "LmNmZy5zZXR0aW5nLkNDbGllbnRWZXJzaW9uQgIQAGIGcHJvdG8z";
			byte[] array2 = Convert.FromBase64String(string.Concat(array));
			FileDescriptor[] array3 = new FileDescriptor[1];
			array3[0] = CfgSettingEnumReflection.Descriptor;
			GeneratedClrTypeInfo[] array4 = new GeneratedClrTypeInfo[3];
			int num = 0;
			System.Type typeFromHandle = typeof(CClientVersion);
			MessageParser<CClientVersion> parser = CClientVersion.Parser;
			string[] array5 = new string[7];
			array5[0] = "Idx";
			array5[ExprUtility.Xor((-2097817526), (-2097817525))] = "IosAppVersion";
			array5[2] = "IosResVersion";
			array5[3] = "AndroidAppVersion";
			array5[ExprUtility.Add((2018297415), (-2018297411))] = "AndroidResVersion";
			array5[5] = "PCAppVersion";
			array5[6] = "PCResVersion";
			array4[num] = new GeneratedClrTypeInfo(typeFromHandle, parser, array5, null, null, null, null);
			int num2 = 1;
			System.Type typeFromHandle2 = typeof(ClientVersionInfo);
			MessageParser<ClientVersionInfo> parser2 = ClientVersionInfo.Parser;
			string[] array6 = new string[2];
			array6[ExprUtility.Multiply((-1691519837), (0))] = "MinVersion";
			array6[1] = "LatestVersion";
			array4[num2] = new GeneratedClrTypeInfo(typeFromHandle2, parser2, array6, null, null, null, null);
			int num3 = 2;
			System.Type typeFromHandle3 = typeof(TbClientVersion);
			MessageParser<TbClientVersion> parser3 = TbClientVersion.Parser;
			string[] array7 = new string[ExprUtility.Xor((-2097817526), (-2097817525))];
			array7[0] = "DataList";
			array4[num3] = new GeneratedClrTypeInfo(typeFromHandle3, parser3, array7, null, null, null, null);
			descriptor = FileDescriptor.FromGeneratedCode((array2), (array3), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(null, null, array4)));
		}
	}
}
