namespace Cfg.Numeric
{
	public static class CfgNumericReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgNumericReflection()
		{
			string[] array = new string[ExprUtility.Xor((1470916642), (1470916667))];
			array[0] = "ChZjb25mL2NmZ19udW1lcmljLnByb3RvEgtjZmcubnVtZXJpYxobY29uZi9j";
			array[1] = "ZmdfbnVtZXJpY19lbnVtLnByb3RvGhVjb25mL2NmZ19zY3JpcHQucHJvdG8i";
			array[2] = "pgEKEUNDaGFyYWN0ZXJOdW1lcmljEgoKAmlkGAEgASgFEg0KBWxldmVsGAIg";
			array[3] = "ASgFEkMKC251bWVyaWNfbWFwGAMgAygLMi4uY2ZnLm51bWVyaWMuQ0NoYXJh";
			array[4] = "Y3Rlck51bWVyaWMuTnVtZXJpY01hcEVudHJ5GjEKD051bWVyaWNNYXBFbnRy";
			array[5] = "eRILCgNrZXkYASABKAUSDQoFdmFsdWUYAiABKBA6AjgBIrUBCgtDRXhwcmVz";
			array[6] = "c2lvbhIwCg5FeHByZXNzaW9uVHlwZRgBIAEoDjIYLmNmZy5udW1lcmljLkVF";
			array[7] = "eHByZXNzaW9uEjAKCVJhbmRSYW5nZRgCIAEoDjIdLmNmZy5udW1lcmljLkVF";
			array[8] = "eHByZXNzaW9uUmFuZ2USQgoTQ29uZGl0aW9uRXhwcmVzc2lvbhgDIAMoCzIh";
			array[9] = "LmNmZy5udW1lcmljLkNDb25kaXRpb25FeHByZXNzaW9uQgIQACJiChRDQ29u";
			array[10] = "ZGl0aW9uRXhwcmVzc2lvbhISCgpFeHByZXNzaW9uGAEgASgJEjYKDmNvbmRp";
			array[11] = "dGlvbl9saXN0GAIgAygLMhouY2ZnLnNjcmlwdC5DQ29uZGl0aW9uVGFza0IC";
			array[12] = "EAAi4AEKB051bWVyaWMSIwoCaWQYASABKA4yFy5jZmcubnVtZXJpYy5FTnVt";
			array[13] = "ZXJpY0lkEicKBHR5cGUYAyABKA4yGS5jZmcubnVtZXJpYy5FTnVtZXJpY1R5";
			array[ExprUtility.Add((1343776737), (-1343776723))] = "cGUSKQoFb3duZXIYBCABKA4yGi5jZmcubnVtZXJpYy5FTnVtZXJpY093bmVy";
			array[ExprUtility.Xor((2145438344), (2145438343))] = "Eg8KB2RlZmF1bHQYBSABKBASCwoDbWluGAYgASgQEgsKA21heBgHIAEoEBIx";
			array[16] = "Cgl2YWx1ZVR5cGUYCSABKA4yHi5jZmcubnVtZXJpYy5FTnVtZXJpY1ZhbHVl";
			array[17] = "VHlwZSJDCg9DTnVtZXJpY0NvZGVNYXASMAoPc3dvcmRfcGxheV9wcm9iGAEg";
			array[18] = "ASgOMhcuY2ZnLm51bWVyaWMuRU51bWVyaWNJZCJLChJUYkNoYXJhY3Rlck51";
			array[19] = "bWVyaWMSNQoJZGF0YV9saXN0GAEgAygLMh4uY2ZnLm51bWVyaWMuQ0NoYXJh";
			array[20] = "Y3Rlck51bWVyaWNCAhAAIj8KDFRiRXhwcmVzc2lvbhIvCglkYXRhX2xpc3QY";
			array[21] = "ASADKAsyGC5jZmcubnVtZXJpYy5DRXhwcmVzc2lvbkICEAAiOAoJVGJOdW1l";
			array[ExprUtility.Multiply((-1705688535), (-2088206810))] = "cmljEisKCWRhdGFfbGlzdBgBIAMoCzIULmNmZy5udW1lcmljLk51bWVyaWNC";
			array[23] = "AhAAIkcKEFRiTnVtZXJpY0NvZGVNYXASMwoJZGF0YV9saXN0GAEgAygLMhwu";
			array[ExprUtility.Xor((-1461353317), (-1461353341))] = "Y2ZnLm51bWVyaWMuQ051bWVyaWNDb2RlTWFwQgIQAGIGcHJvdG8z";
			byte[] array2 = Convert.FromBase64String(string.Concat(array));
			FileDescriptor[] array3 = new FileDescriptor[2];
			array3[0] = CfgNumericEnumReflection.Descriptor;
			array3[1] = CfgScriptReflection.Descriptor;
			GeneratedClrTypeInfo[] array4 = new GeneratedClrTypeInfo[9];
			int num = 0;
			System.Type typeFromHandle = typeof(CCharacterNumeric);
			MessageParser<CCharacterNumeric> parser = Cfg.Numeric.CCharacterNumeric.Parser;
			string[] array5 = new string[3];
			array5[ExprUtility.Multiply((-1691519837), (0))] = "Id";
			array5[1] = "Level";
			array5[2] = "NumericMap";
			array4[num] = new GeneratedClrTypeInfo(typeFromHandle, parser, array5, null, null, null, new GeneratedClrTypeInfo[ExprUtility.Xor((-2097817526), (-2097817525))]);
			int num2 = 1;
			System.Type typeFromHandle2 = typeof(CExpression);
			MessageParser<CExpression> parser2 = Cfg.Numeric.CExpression.Parser;
			string[] array6 = new string[3];
			array6[0] = "ExpressionType";
			array6[1] = "RandRange";
			array6[2] = "ConditionExpression";
			array4[num2] = new GeneratedClrTypeInfo(typeFromHandle2, parser2, array6, null, null, null, null);
			int num3 = 2;
			System.Type typeFromHandle3 = typeof(CConditionExpression);
			MessageParser<CConditionExpression> parser3 = Cfg.Numeric.CConditionExpression.Parser;
			string[] array7 = new string[2];
			array7[0] = "Expression";
			array7[1] = "ConditionList";
			array4[num3] = new GeneratedClrTypeInfo(typeFromHandle3, parser3, array7, null, null, null, null);
			int num4 = 3;
			System.Type typeFromHandle4 = typeof(Numeric);
			MessageParser<Numeric> parser4 = Cfg.Numeric.Numeric.Parser;
			string[] array8 = new string[7];
			array8[0] = "Id";
			array8[ExprUtility.Xor((-2097817526), (-2097817525))] = "Type";
			array8[2] = "Owner";
			array8[3] = "Default";
			array8[ExprUtility.Add((2018297415), (-2018297411))] = "Min";
			array8[5] = "Max";
			array8[6] = "ValueType";
			array4[num4] = new GeneratedClrTypeInfo(typeFromHandle4, parser4, array8, null, null, null, null);
			int num5 = 4;
			System.Type typeFromHandle5 = typeof(CNumericCodeMap);
			MessageParser<CNumericCodeMap> parser5 = Cfg.Numeric.CNumericCodeMap.Parser;
			string[] array9 = new string[1];
			array9[0] = "SwordPlayProb";
			array4[num5] = new GeneratedClrTypeInfo(typeFromHandle5, parser5, array9, null, null, null, null);
			int num6 = 5;
			System.Type typeFromHandle6 = typeof(TbCharacterNumeric);
			MessageParser<TbCharacterNumeric> parser6 = Cfg.Numeric.TbCharacterNumeric.Parser;
			string[] array10 = new string[1];
			array10[0] = "DataList";
			array4[num6] = new GeneratedClrTypeInfo(typeFromHandle6, parser6, array10, null, null, null, null);
			int num7 = 6;
			System.Type typeFromHandle7 = typeof(TbExpression);
			MessageParser<TbExpression> parser7 = Cfg.Numeric.TbExpression.Parser;
			string[] array11 = new string[1];
			array11[0] = "DataList";
			array4[num7] = new GeneratedClrTypeInfo(typeFromHandle7, parser7, array11, null, null, null, null);
			int num8 = 7;
			System.Type typeFromHandle8 = typeof(TbNumeric);
			MessageParser<TbNumeric> parser8 = Cfg.Numeric.TbNumeric.Parser;
			string[] array12 = new string[ExprUtility.Xor((-2097817526), (-2097817525))];
			array12[0] = "DataList";
			array4[num8] = new GeneratedClrTypeInfo(typeFromHandle8, parser8, array12, null, null, null, null);
			int num9 = 8;
			System.Type typeFromHandle9 = typeof(TbNumericCodeMap);
			MessageParser<TbNumericCodeMap> parser9 = Cfg.Numeric.TbNumericCodeMap.Parser;
			string[] array13 = new string[1];
			array13[0] = "DataList";
			array4[num9] = new GeneratedClrTypeInfo(typeFromHandle9, parser9, array13, null, null, null, null);
			descriptor = FileDescriptor.FromGeneratedCode((array2), (array3), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(null, null, array4)));
		}
	}
}
