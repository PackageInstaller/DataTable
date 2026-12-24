namespace Cfg
{
	public static class TeamExtraBuildDataReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static TeamExtraBuildDataReflection()
		{
			string[] array = new string[ExprUtility.Multiply((-875938825), (1760768908))];
			array[0] = "Ch1jb25mL1RlYW1FeHRyYUJ1aWxkRGF0YS5wcm90bxIDY2ZnGhtjb25mL2Nm";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = "Z19jb21tb25lZmZlY3QucHJvdG8aEmNvbmYvQ2VsbEJveC5wcm90byIkCgpQ";
			array[2] = "U2tpbGxJbmZvEgoKAmlkGAEgASgFEgoKAmx2GAIgASgFIjAKEUNoYXJhY3Rl";
			array[3] = "ckF0dHJEYXRhEgwKBGF0dHIYASABKAUSDQoFdmFsdWUYAiABKAUiNgoSQ2hh";
			array[4] = "cmFjdGVyU3R5bGVJbmZvEg8KB3Z0eXBlSUQYASABKAUSDwoHc3R5bGVJRBgC";
			array[5] = "IAMoBSKWAgoXQ2hhcmFjdGVyRXh0cmFCdWlsZERhdGESDAoEaXBpZBgBIAEo";
			array[6] = "BRIkCgRkYXRhGAIgAygLMhYuY2ZnLkNoYXJhY3RlckF0dHJEYXRhEigKDE9u";
			array[7] = "U3RhZ2VTdGF0ZRgDIAEoDjISLmNmZy5FT25TdGFnZVN0YXRlEiQKC0V4dHJh";
			array[8] = "UFNraWxsGAQgAygLMg8uY2ZnLlBTa2lsbEluZm8SEQoJU3RhckxldmVsGAUg";
			array[9] = "ASgFEioKCVN0eWxlTGlzdBgGIAMoCzIXLmNmZy5DaGFyYWN0ZXJTdHlsZUlu";
			array[ExprUtility.Add((-201418147), (201418157))] = "Zm8SOAoMRXh0cmFOdW1lcmljGAcgAygLMiIuY2ZnLmNvbW1vbmVmZmVjdC5D";
			array[11] = "aGVzc051bWVyaWNQYWlyIjYKCENlbGxCdWZmEhwKA3BvcxgBIAEoCzIPLmNm";
			array[12] = "Zy5WZWN0b3IyaW50EgwKBGJ1ZmYYAiABKAUi+wEKElRlYW1FeHRyYUJ1aWxk";
			array[13] = "RGF0YRIqCgRkYXRhGAEgAygLMhwuY2ZnLkNoYXJhY3RlckV4dHJhQnVpbGRE";
			array[14] = "YXRhEgwKBGZhbnMYAiABKAUSEAoIdGVhbU5hbWUYBCABKAkSEAoIdGVhbUlj";
			array[ExprUtility.Xor((2145438344), (2145438343))] = "b24YBSABKAkSFgoOcmFua05hbWVUZXh0SUQYBiABKAUSEQoJcmFua0xldmVs";
			array[16] = "GAcgASgFEg0KBXNjb3JlGAggASgFEiAKCUNlbGxzRGF0YRgJIAMoCzINLmNm";
			array[17] = "Zy5DZWxsQnVmZhIVCg1FeHRyYUZlYXR1cmVzGAogAygFEhQKDGRpc3BsYXlT";
			array[18] = "Y29yZRgLIAEoBSo4Cg1FT25TdGFnZVN0YXRlEgoKBk5vcmFtbBAAEgsKB0Zv";
			array[ExprUtility.Add((-603827156), (603827175))] = "cmNlT24QARIOCgpGb3JjZUxlYXZlEAJiBnByb3RvMw==";
			byte[] array2 = Convert.FromBase64String(string.Concat(array));
			FileDescriptor[] array3 = new FileDescriptor[2];
			array3[0] = CfgCommoneffectReflection.Descriptor;
			array3[1] = CellBoxReflection.Descriptor;
			System.Type[] array4 = new System.Type[1];
			array4[0] = typeof(EOnStageState);
			GeneratedClrTypeInfo[] array5 = new GeneratedClrTypeInfo[6];
			int num = ExprUtility.Multiply((-1691519837), (0));
			System.Type typeFromHandle = typeof(PSkillInfo);
			MessageParser<PSkillInfo> parser = Cfg.PSkillInfo.Parser;
			string[] array6 = new string[2];
			array6[0] = "Id";
			array6[1] = "Lv";
			array5[num] = new GeneratedClrTypeInfo(typeFromHandle, parser, array6, null, null, null, null);
			int num2 = 1;
			System.Type typeFromHandle2 = typeof(CharacterAttrData);
			MessageParser<CharacterAttrData> parser2 = Cfg.CharacterAttrData.Parser;
			string[] array7 = new string[2];
			array7[0] = "Attr";
			array7[ExprUtility.Xor((-2097817526), (-2097817525))] = "Value";
			array5[num2] = new GeneratedClrTypeInfo(typeFromHandle2, parser2, array7, null, null, null, null);
			int num3 = 2;
			System.Type typeFromHandle3 = typeof(CharacterStyleInfo);
			MessageParser<CharacterStyleInfo> parser3 = Cfg.CharacterStyleInfo.Parser;
			string[] array8 = new string[2];
			array8[0] = "VtypeID";
			array8[1] = "StyleID";
			array5[num3] = new GeneratedClrTypeInfo(typeFromHandle3, parser3, array8, null, null, null, null);
			int num4 = 3;
			System.Type typeFromHandle4 = typeof(CharacterExtraBuildData);
			MessageParser<CharacterExtraBuildData> parser4 = Cfg.CharacterExtraBuildData.Parser;
			string[] array9 = new string[7];
			array9[0] = "Ipid";
			array9[1] = "Data";
			array9[2] = "OnStageState";
			array9[3] = "ExtraPSkill";
			array9[4] = "StarLevel";
			array9[5] = "StyleList";
			array9[6] = "ExtraNumeric";
			array5[num4] = new GeneratedClrTypeInfo(typeFromHandle4, parser4, array9, null, null, null, null);
			int num5 = 4;
			System.Type typeFromHandle5 = typeof(CellBuff);
			MessageParser<CellBuff> parser5 = Cfg.CellBuff.Parser;
			string[] array10 = new string[2];
			array10[0] = "Pos";
			array10[1] = "Buff";
			array5[num5] = new GeneratedClrTypeInfo(typeFromHandle5, parser5, array10, null, null, null, null);
			int num6 = 5;
			System.Type typeFromHandle6 = typeof(TeamExtraBuildData);
			MessageParser<TeamExtraBuildData> parser6 = Cfg.TeamExtraBuildData.Parser;
			string[] array11 = new string[10];
			array11[0] = "Data";
			array11[ExprUtility.Xor((-2097817526), (-2097817525))] = "Fans";
			array11[2] = "TeamName";
			array11[3] = "TeamIcon";
			array11[4] = "RankNameTextID";
			array11[5] = "RankLevel";
			array11[6] = "Score";
			array11[7] = "CellsData";
			array11[8] = "ExtraFeatures";
			array11[9] = "DisplayScore";
			array5[num6] = new GeneratedClrTypeInfo(typeFromHandle6, parser6, array11, null, null, null, null);
			descriptor = FileDescriptor.FromGeneratedCode((array2), (array3), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(array4, null, array5)));
		}
	}
}
