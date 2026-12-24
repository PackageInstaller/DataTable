namespace Cfg.Style
{
	public static class CfgStyleReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgStyleReflection()
		{
			string[] array = new string[23];
			array[0] = "ChRjb25mL2NmZ19zdHlsZS5wcm90bxIJY2ZnLnN0eWxlGhljb25mL2NmZ19z";
			array[1] = "dHlsZV9lbnVtLnByb3RvGhljb25mL2NmZ190b2tlbl9lbnVtLnByb3RvGhRj";
			array[2] = "b25mL2NmZ19ib2FyZC5wcm90byKAAQoUQ0NoYXJhY3RlckxvZ2ljTGV2ZWwS";
			array[3] = "EAoIY29uZmlnSUQYASABKAUSDQoFTGV2ZWwYAiABKAUSDQoFTG9naWMYAyAB";
			array[4] = "KAUSKgoITnVtR3JvdXAYBCABKAsyGC5jZmcuYm9hcmQuQ2hlc3NOdW1Hcm91";
			array[5] = "cBIMCgREZXNjGAUgASgJIvIBCg9DQ2hhcmFjdGVyU2tpbGwSEAoIY29uZmln";
			array[6] = "SUQYASABKAUSDwoHU2tpbGxJRBgCIAEoBRIMCgRuYW1lGAMgASgJEgwKBElj";
			array[7] = "b24YBCABKAkSHQoRQ29uZGl0aW9uU2tpbGxJRHMYBSADKAVCAhABEh0KEUNv";
			array[8] = "bmRpdGlvblN0eWxlSURzGAYgAygFQgIQARIXCg9VbmxvY2tMaWtlR3JhZGUY";
			array[9] = "ByABKAUSFwoPVW5sb2NrU2hvd1ZhbHVlGAggASgFEgwKBERlc2MYCSABKAkS";
			array[10] = "EQoJVmlkZW9QYXRoGAogASgJEg8KB1dXaXNlSUQYCyABKAUiuAIKD0NDaGFy";
			array[11] = "YWN0ZXJTdHlsZRIQCghjb25maWdJRBgBIAEoBRIPCgdTdHlsZUlEGAIgASgF";
			array[ExprUtility.Xor((-2121671537), (-2121671549))] = "EgwKBG5hbWUYAyABKAkSDAoESWNvbhgEIAEoCRIbCg9EZWZhdWx0UFNraWxs";
			array[13] = "SUQYBSADKAVCAhABEi8KCkNoYW5nZVR5cGUYBiABKA4yGy5jZmcuc3R5bGUu";
			array[ExprUtility.Add((1343776737), (-1343776723))] = "RVN0eWxlQ2hhbmdlVHlwZRIMCgREZXNjGAcgASgJEi0KClN0eWxlVG9rZW4Y";
			array[ExprUtility.Xor((2145438344), (2145438343))] = "CCADKA4yFS5jZmcudG9rZW4uRVRva2VuVHlwZUICEAASEQoJVmlkZW9QYXRo";
			array[16] = "GAkgASgJEg8KB1dXaXNlSUQYCiABKAUSFAoIU2tpbGxJRHMYCyADKAVCAhAB";
			array[17] = "EiEKA1RhZxgMIAEoDjIULmNmZy5zdHlsZS5FU3R5bGVUYWciTwoVVEJDaGFy";
			array[18] = "YWN0ZXJMb2dpY0xldmVsEjYKCWRhdGFfbGlzdBgBIAMoCzIfLmNmZy5zdHls";
			array[19] = "ZS5DQ2hhcmFjdGVyTG9naWNMZXZlbEICEAAiRQoQVEJDaGFyYWN0ZXJTa2ls";
			array[ExprUtility.Multiply((-875938825), (1760768908))] = "bBIxCglkYXRhX2xpc3QYASADKAsyGi5jZmcuc3R5bGUuQ0NoYXJhY3RlclNr";
			array[21] = "aWxsQgIQACJFChBUQkNoYXJhY3RlclN0eWxlEjEKCWRhdGFfbGlzdBgBIAMo";
			array[22] = "CzIaLmNmZy5zdHlsZS5DQ2hhcmFjdGVyU3R5bGVCAhAAYgZwcm90bzM=";
			byte[] array2 = Convert.FromBase64String(string.Concat(array));
			FileDescriptor[] array3 = new FileDescriptor[3];
			array3[0] = CfgStyleEnumReflection.Descriptor;
			array3[ExprUtility.Xor((-2097817526), (-2097817525))] = CfgTokenEnumReflection.Descriptor;
			array3[2] = CfgBoardReflection.Descriptor;
			GeneratedClrTypeInfo[] array4 = new GeneratedClrTypeInfo[6];
			int num = 0;
			System.Type typeFromHandle = typeof(CCharacterLogicLevel);
			MessageParser<CCharacterLogicLevel> parser = CCharacterLogicLevel.Parser;
			string[] array5 = new string[5];
			array5[ExprUtility.Multiply((-1691519837), (0))] = "ConfigID";
			array5[1] = "Level";
			array5[2] = "Logic";
			array5[3] = "NumGroup";
			array5[4] = "Desc";
			array4[num] = new GeneratedClrTypeInfo(typeFromHandle, parser, array5, null, null, null, null);
			int num2 = ExprUtility.Xor((-2097817526), (-2097817525));
			System.Type typeFromHandle2 = typeof(CCharacterSkill);
			MessageParser<CCharacterSkill> parser2 = Cfg.Style.CCharacterSkill.Parser;
			string[] array6 = new string[11];
			array6[0] = "ConfigID";
			array6[1] = "SkillID";
			array6[2] = "Name";
			array6[3] = "Icon";
			array6[ExprUtility.Add((2018297415), (-2018297411))] = "ConditionSkillIDs";
			array6[5] = "ConditionStyleIDs";
			array6[6] = "UnlockLikeGrade";
			array6[7] = "UnlockShowValue";
			array6[8] = "Desc";
			array6[9] = "VideoPath";
			array6[10] = "WWiseID";
			array4[num2] = new GeneratedClrTypeInfo(typeFromHandle2, parser2, array6, null, null, null, null);
			int num3 = 2;
			System.Type typeFromHandle3 = typeof(CCharacterStyle);
			MessageParser<CCharacterStyle> parser3 = Cfg.Style.CCharacterStyle.Parser;
			string[] array7 = new string[12];
			array7[0] = "ConfigID";
			array7[1] = "StyleID";
			array7[2] = "Name";
			array7[3] = "Icon";
			array7[ExprUtility.Add((2018297415), (-2018297411))] = "DefaultPSkillID";
			array7[5] = "ChangeType";
			array7[6] = "Desc";
			array7[7] = "StyleToken";
			array7[8] = "VideoPath";
			array7[9] = "WWiseID";
			array7[10] = "SkillIDs";
			array7[11] = "Tag";
			array4[num3] = new GeneratedClrTypeInfo(typeFromHandle3, parser3, array7, null, null, null, null);
			int num4 = 3;
			System.Type typeFromHandle4 = typeof(TBCharacterLogicLevel);
			MessageParser<TBCharacterLogicLevel> parser4 = TBCharacterLogicLevel.Parser;
			string[] array8 = new string[ExprUtility.Xor((-2097817526), (-2097817525))];
			array8[0] = "DataList";
			array4[num4] = new GeneratedClrTypeInfo(typeFromHandle4, parser4, array8, null, null, null, null);
			int num5 = 4;
			System.Type typeFromHandle5 = typeof(TBCharacterSkill);
			MessageParser<TBCharacterSkill> parser5 = Cfg.Style.TBCharacterSkill.Parser;
			string[] array9 = new string[1];
			array9[ExprUtility.Multiply((-1691519837), (0))] = "DataList";
			array4[num5] = new GeneratedClrTypeInfo(typeFromHandle5, parser5, array9, null, null, null, null);
			int num6 = 5;
			System.Type typeFromHandle6 = typeof(TBCharacterStyle);
			MessageParser<TBCharacterStyle> parser6 = Cfg.Style.TBCharacterStyle.Parser;
			string[] array10 = new string[1];
			array10[0] = "DataList";
			array4[num6] = new GeneratedClrTypeInfo(typeFromHandle6, parser6, array10, null, null, null, null);
			descriptor = FileDescriptor.FromGeneratedCode((array2), (array3), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(null, null, array4)));
		}
	}
}
