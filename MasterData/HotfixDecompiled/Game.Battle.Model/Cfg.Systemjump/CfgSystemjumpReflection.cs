namespace Cfg.Systemjump
{
	public static class CfgSystemjumpReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgSystemjumpReflection()
		{
			string[] array = new string[ExprUtility.Add((-201418147), (201418157))];
			array[ExprUtility.Multiply((-1691519837), (0))] = "Chljb25mL2NmZ19zeXN0ZW1qdW1wLnByb3RvEg5jZmcuc3lzdGVtanVtcBod";
			array[1] = "Y29uZi9jZmdfc3lzY29tbW9uX2VudW0ucHJvdG8ilgIKD0NTeXN0ZW1KdW1w";
			array[2] = "Q29uZhIOCgZKdW1wSWQYASABKAUSOgoQTmF2aWdhdGlvblN5c3RlbRgCIAEo";
			array[3] = "DjIgLmNmZy5zeXNjb21tb24uRVN5c3RlbURvbWFpblR5cGUSFwoPTmF2aWdh";
			array[4] = "dGlvblBhbmVsGAMgASgJEjoKFlJlcXVpcmVkVW5sb2NrZWRTeXN0ZW0YBCAB";
			array[5] = "KA4yGi5jZmcuc3lzY29tbW9uLkVTeXN0ZW1UeXBlEhIKClBhcmFtZXRlcjEY";
			array[6] = "BSABKAkSEgoKUGFyYW1ldGVyMhgGIAEoCRISCgpQYXJhbWV0ZXIzGAcgASgJ";
			array[7] = "EhIKClBhcmFtZXRlcjQYCCABKAkSEgoKUGFyYW1ldGVyNRgJIAEoCSJGCgxU";
			array[8] = "YlN5c3RlbUp1bXASNgoJZGF0YV9saXN0GAEgAygLMh8uY2ZnLnN5c3RlbWp1";
			array[9] = "bXAuQ1N5c3RlbUp1bXBDb25mQgIQAGIGcHJvdG8z";
			byte[] array2 = Convert.FromBase64String(string.Concat(array));
			FileDescriptor[] array3 = new FileDescriptor[ExprUtility.Xor((-2097817526), (-2097817525))];
			array3[0] = CfgSyscommonEnumReflection.Descriptor;
			GeneratedClrTypeInfo[] array4 = new GeneratedClrTypeInfo[2];
			int num = ExprUtility.Multiply((-1691519837), (0));
			System.Type typeFromHandle = typeof(CSystemJumpConf);
			MessageParser<CSystemJumpConf> parser = Cfg.Systemjump.CSystemJumpConf.Parser;
			string[] array5 = new string[9];
			array5[0] = "JumpId";
			array5[1] = "NavigationSystem";
			array5[2] = "NavigationPanel";
			array5[3] = "RequiredUnlockedSystem";
			array5[ExprUtility.Add((2018297415), (-2018297411))] = "Parameter1";
			array5[5] = "Parameter2";
			array5[6] = "Parameter3";
			array5[7] = "Parameter4";
			array5[8] = "Parameter5";
			array4[num] = new GeneratedClrTypeInfo(typeFromHandle, parser, array5, null, null, null, null);
			int num2 = ExprUtility.Xor((-2097817526), (-2097817525));
			System.Type typeFromHandle2 = typeof(TbSystemJump);
			MessageParser<TbSystemJump> parser2 = Cfg.Systemjump.TbSystemJump.Parser;
			string[] array6 = new string[ExprUtility.Xor((-2097817526), (-2097817525))];
			array6[0] = "DataList";
			array4[num2] = new GeneratedClrTypeInfo(typeFromHandle2, parser2, array6, null, null, null, null);
			descriptor = FileDescriptor.FromGeneratedCode((array2), (array3), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(null, null, array4)));
		}
	}
}
