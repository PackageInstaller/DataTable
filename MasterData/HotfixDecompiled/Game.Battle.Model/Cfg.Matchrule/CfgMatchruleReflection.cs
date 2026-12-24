namespace Cfg.Matchrule
{
	public static class CfgMatchruleReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgMatchruleReflection()
		{
			string[] array = new string[7];
			array[0] = "Chhjb25mL2NmZ19tYXRjaHJ1bGUucHJvdG8SDWNmZy5tYXRjaHJ1bGUiogEK";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = "CkNNYXRjaFJ1bGUSDAoEdHlwZRgBIAEoBRISCgpkdW5nZW9uX2lkGAIgASgF";
			array[2] = "EhsKD21hdGNoX3RpbWVfbGlzdBgDIAMoBUICEAESHAoQbWF0Y2hfc2NvcmVf";
			array[3] = "bGlzdBgEIAMoBUICEAESHAoQcm9ib3Rfc2NvcmVfbGlzdBgFIAMoBUICEAES";
			array[ExprUtility.Add((2018297415), (-2018297411))] = "GQoNcm9ib3RfaWRfbGlzdBgGIAMoBUICEAEiPwoLVEJNYXRjaFJ1bGUSMAoJ";
			array[5] = "ZGF0YV9saXN0GAEgAygLMhkuY2ZnLm1hdGNocnVsZS5DTWF0Y2hSdWxlQgIQ";
			array[6] = "AGIGcHJvdG8z";
			byte[] array2 = Convert.FromBase64String(string.Concat(array));
			FileDescriptor[] array3 = new FileDescriptor[0];
			GeneratedClrTypeInfo[] array4 = new GeneratedClrTypeInfo[2];
			int num = 0;
			System.Type typeFromHandle = typeof(CMatchRule);
			MessageParser<CMatchRule> parser = CMatchRule.Parser;
			string[] array5 = new string[6];
			array5[0] = "Type";
			array5[1] = "DungeonId";
			array5[2] = "MatchTimeList";
			array5[3] = "MatchScoreList";
			array5[4] = "RobotScoreList";
			array5[5] = "RobotIdList";
			array4[num] = new GeneratedClrTypeInfo(typeFromHandle, parser, array5, null, null, null, null);
			int num2 = 1;
			System.Type typeFromHandle2 = typeof(TBMatchRule);
			MessageParser<TBMatchRule> parser2 = TBMatchRule.Parser;
			string[] array6 = new string[1];
			array6[0] = "DataList";
			array4[num2] = new GeneratedClrTypeInfo(typeFromHandle2, parser2, array6, null, null, null, null);
			descriptor = FileDescriptor.FromGeneratedCode((array2), (array3), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(null, null, array4)));
		}
	}
}
