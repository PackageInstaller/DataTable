namespace Cfg.Svrwhitelistconf
{
	public static class CfgSvrwhitelistconfReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgSvrwhitelistconfReflection()
		{
			string[] array = new string[11];
			array[0] = "Ch9jb25mL2NmZ19zdnJ3aGl0ZWxpc3Rjb25mLnByb3RvEhRjZmcuc3Zyd2hp";
			array[1] = "dGVsaXN0Y29uZiIeChBMb2dpbldoaXRlSVBDb25mEgoKAklQGAEgASgJIjgK";
			array[2] = "FENTdnJTdnJXaGl0ZUxpc3RDb25mEg8KB0dvcGVuSWQYASABKAkSDwoHQ29t";
			array[3] = "bWVudBgCIAEoCSI7ChdDU3ZyV2hpdGVMaXN0T25saW5lQ29uZhIPCgdHb3Bl";
			array[4] = "bklkGAEgASgJEg8KB0NvbW1lbnQYAiABKAkiUwoSVGJMb2dpbldoaXRlSVBD";
			array[5] = "b25mEj0KCWRhdGFfbGlzdBgBIAMoCzImLmNmZy5zdnJ3aGl0ZWxpc3Rjb25m";
			array[6] = "LkxvZ2luV2hpdGVJUENvbmZCAhAAIlcKElRiU3ZyV2hpdGVMaXN0Q29uZhJB";
			array[7] = "CglkYXRhX2xpc3QYASADKAsyKi5jZmcuc3Zyd2hpdGVsaXN0Y29uZi5DU3Zy";
			array[8] = "U3ZyV2hpdGVMaXN0Q29uZkICEAAiYAoYVGJTdnJXaGl0ZUxpc3RPbmxpbmVD";
			array[9] = "b25mEkQKCWRhdGFfbGlzdBgBIAMoCzItLmNmZy5zdnJ3aGl0ZWxpc3Rjb25m";
			array[10] = "LkNTdnJXaGl0ZUxpc3RPbmxpbmVDb25mQgIQAGIGcHJvdG8z";
			byte[] array2 = Convert.FromBase64String(string.Concat(array));
			FileDescriptor[] array3 = new FileDescriptor[0];
			GeneratedClrTypeInfo[] array4 = new GeneratedClrTypeInfo[6];
			int num = 0;
			System.Type typeFromHandle = typeof(LoginWhiteIPConf);
			MessageParser<LoginWhiteIPConf> parser = LoginWhiteIPConf.Parser;
			string[] array5 = new string[1];
			array5[ExprUtility.Multiply((-1691519837), (0))] = "IP";
			array4[num] = new GeneratedClrTypeInfo(typeFromHandle, parser, array5, null, null, null, null);
			int num2 = ExprUtility.Xor((-2097817526), (-2097817525));
			System.Type typeFromHandle2 = typeof(CSvrSvrWhiteListConf);
			MessageParser<CSvrSvrWhiteListConf> parser2 = CSvrSvrWhiteListConf.Parser;
			string[] array6 = new string[2];
			array6[ExprUtility.Multiply((-1691519837), (0))] = "GopenId";
			array6[1] = "Comment";
			array4[num2] = new GeneratedClrTypeInfo(typeFromHandle2, parser2, array6, null, null, null, null);
			int num3 = 2;
			System.Type typeFromHandle3 = typeof(CSvrWhiteListOnlineConf);
			MessageParser<CSvrWhiteListOnlineConf> parser3 = CSvrWhiteListOnlineConf.Parser;
			string[] array7 = new string[2];
			array7[0] = "GopenId";
			array7[ExprUtility.Xor((-2097817526), (-2097817525))] = "Comment";
			array4[num3] = new GeneratedClrTypeInfo(typeFromHandle3, parser3, array7, null, null, null, null);
			int num4 = 3;
			System.Type typeFromHandle4 = typeof(TbLoginWhiteIPConf);
			MessageParser<TbLoginWhiteIPConf> parser4 = TbLoginWhiteIPConf.Parser;
			string[] array8 = new string[1];
			array8[0] = "DataList";
			array4[num4] = new GeneratedClrTypeInfo(typeFromHandle4, parser4, array8, null, null, null, null);
			int num5 = 4;
			System.Type typeFromHandle5 = typeof(TbSvrWhiteListConf);
			MessageParser<TbSvrWhiteListConf> parser5 = TbSvrWhiteListConf.Parser;
			string[] array9 = new string[1];
			array9[ExprUtility.Multiply((-1691519837), (0))] = "DataList";
			array4[num5] = new GeneratedClrTypeInfo(typeFromHandle5, parser5, array9, null, null, null, null);
			int num6 = 5;
			System.Type typeFromHandle6 = typeof(TbSvrWhiteListOnlineConf);
			MessageParser<TbSvrWhiteListOnlineConf> parser6 = TbSvrWhiteListOnlineConf.Parser;
			string[] array10 = new string[ExprUtility.Xor((-2097817526), (-2097817525))];
			array10[0] = "DataList";
			array4[num6] = new GeneratedClrTypeInfo(typeFromHandle6, parser6, array10, null, null, null, null);
			descriptor = FileDescriptor.FromGeneratedCode((array2), (array3), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(null, null, array4)));
		}
	}
}
