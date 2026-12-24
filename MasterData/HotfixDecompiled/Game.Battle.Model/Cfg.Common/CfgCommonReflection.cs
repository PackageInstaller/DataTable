namespace Cfg.Common
{
	public static class CfgCommonReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgCommonReflection()
		{
			string[] array = new string[17];
			array[ExprUtility.Multiply((-1691519837), (0))] = "ChVjb25mL2NmZ19jb21tb24ucHJvdG8SCmNmZy5jb21tb24aGmNvbmYvY2Zn";
			array[1] = "X2NvbW1vbl9lbnVtLnByb3RvIs0CCgZCUGFyYW0SIAoEQkludBgBIAEoCzIQ";
			array[2] = "LmNmZy5jb21tb24uQkludEgAEiIKBUJCb29sGAggASgLMhEuY2ZnLmNvbW1v";
			array[3] = "bi5CQm9vbEgAEigKCEJMaXN0SW50GAUgASgLMhQuY2ZnLmNvbW1vbi5CTGlz";
			array[ExprUtility.Add((2018297415), (-2018297411))] = "dEludEgAEiYKB0JTaW5nbGUYAiABKAsyEy5jZmcuY29tbW9uLkJTaW5nbGVI";
			array[5] = "ABImCgdCU3RyaW5nGAMgASgLMhMuY2ZnLmNvbW1vbi5CU3RyaW5nSAASMAoM";
			array[6] = "Qkxpc3RTa2lsbElEGAcgASgLMhguY2ZnLmNvbW1vbi5CTGlzdFNraWxsSURI";
			array[7] = "ABIeCgNCRlAYBCABKAsyDy5jZmcuY29tbW9uLkJGUEgAEigKCEJTa2lsbElE";
			array[8] = "GAYgASgLMhQuY2ZnLmNvbW1vbi5CU2tpbGxJREgAQgcKBXZhbHVlIiMKBEJJ";
			array[9] = "bnQSDAoEbmFtZRgBIAEoCRINCgV2YWx1ZRgCIAEoBSImCgdCU2luZ2xlEgwK";
			array[10] = "BG5hbWUYASABKAkSDQoFdmFsdWUYAiABKAIiJgoHQlN0cmluZxIMCgRuYW1l";
			array[11] = "GAEgASgJEg0KBXZhbHVlGAIgASgJIiIKA0JGUBIMCgRuYW1lGAEgASgJEg0K";
			array[12] = "BXZhbHVlGAIgASgQIisKCEJMaXN0SW50EgwKBG5hbWUYASABKAkSEQoFdmFs";
			array[13] = "dWUYAiADKAVCAhABIicKCEJTa2lsbElEEgwKBG5hbWUYASABKAkSDQoFdmFs";
			array[ExprUtility.Add((1343776737), (-1343776723))] = "dWUYAiABKAUiLwoMQkxpc3RTa2lsbElEEgwKBG5hbWUYASABKAkSEQoFdmFs";
			array[0x7FE0CA88 ^ 2145438343] = "dWUYAiADKAVCAhABIiQKBUJCb29sEgwKBG5hbWUYASABKAkSDQoFdmFsdWUY";
			array[16] = "AiABKAhiBnByb3RvMw==";
			byte[] array2 = Convert.FromBase64String(string.Concat(array));
			FileDescriptor[] array3 = new FileDescriptor[1];
			array3[0] = CfgCommonEnumReflection.Descriptor;
			GeneratedClrTypeInfo[] array4 = new GeneratedClrTypeInfo[9];
			int num = 0;
			System.Type typeFromHandle = typeof(BParam);
			MessageParser<BParam> parser = Cfg.Common.BParam.Parser;
			string[] array5 = new string[8];
			array5[0] = "BInt";
			array5[ExprUtility.Xor((-2097817526), (-2097817525))] = "BBool";
			array5[2] = "BListInt";
			array5[3] = "BSingle";
			array5[4] = "BString";
			array5[5] = "BListSkillID";
			array5[6] = "BFP";
			array5[7] = "BSkillID";
			string[] array6 = new string[1];
			array6[0] = "Value";
			array4[num] = new GeneratedClrTypeInfo(typeFromHandle, parser, array5, array6, null, null, null);
			int num2 = 1;
			System.Type typeFromHandle2 = typeof(BInt);
			MessageParser<BInt> parser2 = Cfg.Common.BInt.Parser;
			string[] array7 = new string[2];
			array7[0] = "Name";
			array7[1] = "Value";
			array4[num2] = new GeneratedClrTypeInfo(typeFromHandle2, parser2, array7, null, null, null, null);
			int num3 = 2;
			System.Type typeFromHandle3 = typeof(BSingle);
			MessageParser<BSingle> parser3 = Cfg.Common.BSingle.Parser;
			string[] array8 = new string[2];
			array8[0] = "Name";
			array8[1] = "Value";
			array4[num3] = new GeneratedClrTypeInfo(typeFromHandle3, parser3, array8, null, null, null, null);
			int num4 = 3;
			System.Type typeFromHandle4 = typeof(BString);
			MessageParser<BString> parser4 = Cfg.Common.BString.Parser;
			string[] array9 = new string[2];
			array9[0] = "Name";
			array9[ExprUtility.Xor((-2097817526), (-2097817525))] = "Value";
			array4[num4] = new GeneratedClrTypeInfo(typeFromHandle4, parser4, array9, null, null, null, null);
			int num5 = 4;
			System.Type typeFromHandle5 = typeof(BFP);
			MessageParser<BFP> parser5 = Cfg.Common.BFP.Parser;
			string[] array10 = new string[2];
			array10[0] = "Name";
			array10[1] = "Value";
			array4[num5] = new GeneratedClrTypeInfo(typeFromHandle5, parser5, array10, null, null, null, null);
			int num6 = 5;
			System.Type typeFromHandle6 = typeof(BListInt);
			MessageParser<BListInt> parser6 = Cfg.Common.BListInt.Parser;
			string[] array11 = new string[2];
			array11[0] = "Name";
			array11[1] = "Value";
			array4[num6] = new GeneratedClrTypeInfo(typeFromHandle6, parser6, array11, null, null, null, null);
			int num7 = 6;
			System.Type typeFromHandle7 = typeof(BSkillID);
			MessageParser<BSkillID> parser7 = Cfg.Common.BSkillID.Parser;
			string[] array12 = new string[2];
			array12[0] = "Name";
			array12[1] = "Value";
			array4[num7] = new GeneratedClrTypeInfo(typeFromHandle7, parser7, array12, null, null, null, null);
			int num8 = 7;
			System.Type typeFromHandle8 = typeof(BListSkillID);
			MessageParser<BListSkillID> parser8 = Cfg.Common.BListSkillID.Parser;
			string[] array13 = new string[2];
			array13[0] = "Name";
			array13[1] = "Value";
			array4[num8] = new GeneratedClrTypeInfo(typeFromHandle8, parser8, array13, null, null, null, null);
			int num9 = 8;
			System.Type typeFromHandle9 = typeof(BBool);
			MessageParser<BBool> parser9 = Cfg.Common.BBool.Parser;
			string[] array14 = new string[2];
			array14[0] = "Name";
			array14[1] = "Value";
			array4[num9] = new GeneratedClrTypeInfo(typeFromHandle9, parser9, array14, null, null, null, null);
			descriptor = FileDescriptor.FromGeneratedCode((array2), (array3), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(null, null, array4)));
		}
	}
}
