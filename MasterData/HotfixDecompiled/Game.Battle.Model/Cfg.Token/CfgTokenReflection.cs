namespace Cfg.Token
{
	public static class CfgTokenReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgTokenReflection()
		{
			string[] array = new string[18];
			array[ExprUtility.Multiply((-1691519837), (0))] = "ChRjb25mL2NmZ190b2tlbi5wcm90bxIJY2ZnLnRva2VuGhljb25mL2NmZ190";
			array[1] = "b2tlbl9lbnVtLnByb3RvGhtjb25mL2NmZ19udW1lcmljX2VudW0ucHJvdG8a";
			array[2] = "G2NvbmYvY2ZnX3Bhc3NpdmVza2lsbC5wcm90byLrAgoGQ1Rva2VuEiMKBFR5";
			array[3] = "cGUYASABKA4yFS5jZmcudG9rZW4uRVRva2VuVHlwZRINCgVTdGF0ZRgCIAEo";
			array[4] = "BRIQCghiSW5oZXJpdBgGIAEoCBIoCgl0b2tlbkZsYWcYByABKA4yFS5jZmcu";
			array[5] = "dG9rZW4uRVRva2VuRmxhZxIoCgdIb2xkTnVtGAggASgOMhcuY2ZnLm51bWVy";
			array[6] = "aWMuRU51bWVyaWNJZBIqCglBY3RpdmVOdW0YCSABKA4yFy5jZmcubnVtZXJp";
			array[7] = "Yy5FTnVtZXJpY0lkEigKB0Nvc3ROdW0YCiABKA4yFy5jZmcubnVtZXJpYy5F";
			array[8] = "TnVtZXJpY0lkEgsKA01heBgLIAEoBRInCgZUYXJnZXQYDCABKA4yFy5jZmcu";
			array[9] = "dG9rZW4uRVRva2VuVGFyZ2V0EisKA251bRgNIAMoCzIaLmNmZy5wYXNzaXZl";
			array[10] = "c2tpbGwuTnVtR3JvdXBCAhAAEg4KBnBTa2lsbBgOIAEoBSJ3Cg5DVG9rZW5U";
			array[11] = "ZW1wbGV0ZRIKCgJpZBgBIAEoBRIrCg5kZWZhdWx0Qm94VHlwZRgCIAEoDjIT";
			array[12] = "LmNmZy50b2tlbi5FQm94VHlwZRIsCgpDb3N0VG9rZW5zGAMgAygLMhQuY2Zn";
			array[13] = "LnRva2VuLkNvc3RUb2tlbkICEAAiQAoJQ29zdFRva2VuEiMKBFR5cGUYASAB";
			array[14] = "KA4yFS5jZmcudG9rZW4uRVRva2VuVHlwZRIOCgZiRW5lbXkYAiABKAgiMwoH";
			array[ExprUtility.Xor((2145438344), (2145438343))] = "VGJUb2tlbhIoCglkYXRhX2xpc3QYASADKAsyES5jZmcudG9rZW4uQ1Rva2Vu";
			array[16] = "QgIQACJDCg9UYlRva2VuVGVtcGxldGUSMAoJZGF0YV9saXN0GAEgAygLMhku";
			array[17] = "Y2ZnLnRva2VuLkNUb2tlblRlbXBsZXRlQgIQAGIGcHJvdG8z";
			byte[] array2 = Convert.FromBase64String(string.Concat(array));
			FileDescriptor[] array3 = new FileDescriptor[3];
			array3[0] = CfgTokenEnumReflection.Descriptor;
			array3[1] = CfgNumericEnumReflection.Descriptor;
			array3[2] = CfgPassiveskillReflection.Descriptor;
			GeneratedClrTypeInfo[] array4 = new GeneratedClrTypeInfo[5];
			int num = 0;
			System.Type typeFromHandle = typeof(CToken);
			MessageParser<CToken> parser = Cfg.Token.CToken.Parser;
			string[] array5 = new string[11];
			array5[0] = "Type";
			array5[1] = "State";
			array5[2] = "BInherit";
			array5[3] = "TokenFlag";
			array5[ExprUtility.Add((2018297415), (-2018297411))] = "HoldNum";
			array5[5] = "ActiveNum";
			array5[6] = "CostNum";
			array5[7] = "Max";
			array5[8] = "Target";
			array5[9] = "Num";
			array5[10] = "PSkill";
			array4[num] = new GeneratedClrTypeInfo(typeFromHandle, parser, array5, null, null, null, null);
			int num2 = 1;
			System.Type typeFromHandle2 = typeof(CTokenTemplete);
			MessageParser<CTokenTemplete> parser2 = Cfg.Token.CTokenTemplete.Parser;
			string[] array6 = new string[3];
			array6[0] = "Id";
			array6[1] = "DefaultBoxType";
			array6[2] = "CostTokens";
			array4[num2] = new GeneratedClrTypeInfo(typeFromHandle2, parser2, array6, null, null, null, null);
			int num3 = 2;
			System.Type typeFromHandle3 = typeof(CostToken);
			MessageParser<CostToken> parser3 = Cfg.Token.CostToken.Parser;
			string[] array7 = new string[2];
			array7[0] = "Type";
			array7[ExprUtility.Xor((-2097817526), (-2097817525))] = "BEnemy";
			array4[num3] = new GeneratedClrTypeInfo(typeFromHandle3, parser3, array7, null, null, null, null);
			int num4 = 3;
			System.Type typeFromHandle4 = typeof(TbToken);
			MessageParser<TbToken> parser4 = Cfg.Token.TbToken.Parser;
			string[] array8 = new string[1];
			array8[0] = "DataList";
			array4[num4] = new GeneratedClrTypeInfo(typeFromHandle4, parser4, array8, null, null, null, null);
			int num5 = ExprUtility.Add((2018297415), (-2018297411));
			System.Type typeFromHandle5 = typeof(TbTokenTemplete);
			MessageParser<TbTokenTemplete> parser5 = Cfg.Token.TbTokenTemplete.Parser;
			string[] array9 = new string[1];
			array9[0] = "DataList";
			array4[num5] = new GeneratedClrTypeInfo(typeFromHandle5, parser5, array9, null, null, null, null);
			descriptor = FileDescriptor.FromGeneratedCode((array2), (array3), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(null, null, array4)));
		}
	}
}
