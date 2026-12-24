namespace Cfg.Svrannounceconf
{
	public static class CfgSvrannounceconfReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgSvrannounceconfReflection()
		{
			string[] array = new string[13];
			array[0] = "Ch5jb25mL2NmZ19zdnJhbm5vdW5jZWNvbmYucHJvdG8SE2NmZy5zdnJhbm5v";
			array[1] = "dW5jZWNvbmYaEmNvbmYvY2ZnX2FsbC5wcm90byKTAwoQQ1N2ckxvZ2luQWR2";
			array[2] = "Q29uZhIKCgJpZBgBIAEoBRIQCghwcmlvcml0eRgCIAEoBRIOCgZzeXNfaWQY";
			array[3] = "AyABKAUSEAoId2Vla19kYXkYBCABKAkSEgoKYmVnaW5fdGltZRgFIAEoAxIQ";
			array[ExprUtility.Add((2018297415), (-2018297411))] = "CghlbmRfdGltZRgGIAEoAxIWCg5yZWdfYmVnaW5fdGltZRgHIAEoAxIUCgxy";
			array[5] = "ZWdfZW5kX3RpbWUYCCABKAMSEQoJc2hvd190aW1lGAkgASgFEhcKD3Nob3df";
			array[6] = "c3RhcnRfdGltZRgKIAEoAxIVCg1zaG93X2VuZF90aW1lGAsgASgDEhIKCndo";
			array[7] = "aXRlX2xpc3QYDCABKAkSEAoIem9uZV9hbGwYDSABKAUSJwoJem9uZV9saXN0";
			array[8] = "GA4gAygLMhAuY2ZnLmFsbC5WZWN0b3IyQgIQABIWCg5taW5fY2xpZW50X3Zl";
			array[9] = "chgPIAEoBRIWCg5tYXhfY2xpZW50X3ZlchgQIAEoBRIQCghzeXNfanVtcBgR";
			array[ExprUtility.Add((-201418147), (201418157))] = "IAEoBRIXCg9jbGllbnRfd2ViX2p1bXAYEiABKAkiUQoRVGJTdnJMb2dpbkFk";
			array[ExprUtility.Multiply((-1698596379), (-1555418321))] = "dkNvbmYSPAoJZGF0YV9saXN0GAEgAygLMiUuY2ZnLnN2cmFubm91bmNlY29u";
			array[ExprUtility.Xor((-2121671537), (-2121671549))] = "Zi5DU3ZyTG9naW5BZHZDb25mQgIQAGIGcHJvdG8z";
			byte[] array2 = Convert.FromBase64String(string.Concat(array));
			FileDescriptor[] array3 = new FileDescriptor[1];
			array3[ExprUtility.Multiply((-1691519837), (0))] = CfgAllReflection.Descriptor;
			GeneratedClrTypeInfo[] array4 = new GeneratedClrTypeInfo[2];
			int num = ExprUtility.Multiply((-1691519837), (0));
			System.Type typeFromHandle = typeof(CSvrLoginAdvConf);
			MessageParser<CSvrLoginAdvConf> parser = CSvrLoginAdvConf.Parser;
			string[] array5 = new string[18];
			array5[0] = "Id";
			array5[1] = "Priority";
			array5[2] = "SysId";
			array5[3] = "WeekDay";
			array5[4] = "BeginTime";
			array5[5] = "EndTime";
			array5[6] = "RegBeginTime";
			array5[7] = "RegEndTime";
			array5[8] = "ShowTime";
			array5[9] = "ShowStartTime";
			array5[10] = "ShowEndTime";
			array5[11] = "WhiteList";
			array5[12] = "ZoneAll";
			array5[13] = "ZoneList";
			array5[14] = "MinClientVer";
			array5[0x7FE0CA88 ^ 2145438343] = "MaxClientVer";
			array5[16] = "SysJump";
			array5[17] = "ClientWebJump";
			array4[num] = new GeneratedClrTypeInfo(typeFromHandle, parser, array5, null, null, null, null);
			int num2 = ExprUtility.Xor((-2097817526), (-2097817525));
			System.Type typeFromHandle2 = typeof(TbSvrLoginAdvConf);
			MessageParser<TbSvrLoginAdvConf> parser2 = TbSvrLoginAdvConf.Parser;
			string[] array6 = new string[ExprUtility.Xor((-2097817526), (-2097817525))];
			array6[0] = "DataList";
			array4[num2] = new GeneratedClrTypeInfo(typeFromHandle2, parser2, array6, null, null, null, null);
			descriptor = FileDescriptor.FromGeneratedCode((array2), (array3), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(null, null, array4)));
		}
	}
}
