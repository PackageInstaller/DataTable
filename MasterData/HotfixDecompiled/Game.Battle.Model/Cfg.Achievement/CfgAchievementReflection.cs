namespace Cfg.Achievement
{
	public static class CfgAchievementReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgAchievementReflection()
		{
			string[] array = new string[21];
			array[ExprUtility.Multiply((-1691519837), (0))] = "Chpjb25mL2NmZ19hY2hpZXZlbWVudC5wcm90bxIPY2ZnLmFjaGlldmVtZW50";
			array[1] = "Gh9jb25mL2NmZ19hY2hpZXZlbWVudF9lbnVtLnByb3RvIvYBCgxDQWNoaWV2";
			array[2] = "ZW1lbnQSCgoCSWQYASABKAUSDAoESWNvbhgCIAEoCRItCgtTdGF0dXNMZXZl";
			array[3] = "bBgDIAEoDjIYLmNmZy5hY2hpZXZlbWVudC5FUmFyaXR5EgwKBE5hbWUYBCAB";
			array[4] = "KAkSDAoERGVzYxgFIAEoCRIsCghTaG93VHlwZRgGIAEoDjIaLmNmZy5hY2hp";
			array[5] = "ZXZlbWVudC5FU2hvd1R5cGUSDgoGTmV4dElkGAcgASgFEhMKC0lzSGlkZVN0";
			array[6] = "YXRlGAggASgFEg4KBlRhc2tJRBgJIAEoBRINCgVTeXNJZBgKIAEoBRIPCgdT";
			array[7] = "eXNKdW1wGAsgASgJIlkKFENBY2hpZXZlbWVudFByb2dyZXNzEhAKCFByb2dy";
			array[8] = "ZXNzGAEgASgFEi8KClJld2FyZExpc3QYAiADKAsyFy5jZmcuYWNoaWV2ZW1l";
			array[9] = "bnQuUmV3YXJkQgIQACIoCgZSZXdhcmQSDwoHaXRlbV9pZBgBIAEoBRINCgVj";
			array[ExprUtility.Add((-201418147), (201418157))] = "b3VudBgCIAEoBSKEAQoUQ0ZpZ2h0U3ViS2V5Q2xhc3NpZnkSKgoCSUQYASAB";
			array[11] = "KA4yHi5jZmcuYWNoaWV2ZW1lbnQuRUJhdHRsZVN1YktleRJACg9TdGF0aXN0";
			array[12] = "aWNhbFR5cGUYAiABKA4yJy5jZmcuYWNoaWV2ZW1lbnQuRUJhdHRsZVN0YXRp";
			array[13] = "c3RpY2FsVHlwZSJFCg1UYkFjaGlldmVtZW50EjQKCWRhdGFfbGlzdBgBIAMo";
			array[ExprUtility.Add((1343776737), (-1343776723))] = "CzIdLmNmZy5hY2hpZXZlbWVudC5DQWNoaWV2ZW1lbnRCAhAAIlUKFVRiQWNo";
			array[0x7FE0CA88 ^ 2145438343] = "aWV2ZW1lbnRQcm9ncmVzcxI8CglkYXRhX2xpc3QYASADKAsyJS5jZmcuYWNo";
			array[16] = "aWV2ZW1lbnQuQ0FjaGlldmVtZW50UHJvZ3Jlc3NCAhAAIkkKEVRiQWNoaWV2";
			array[17] = "ZW1lbnRUZXN0EjQKCWRhdGFfbGlzdBgBIAMoCzIdLmNmZy5hY2hpZXZlbWVu";
			array[18] = "dC5DQWNoaWV2ZW1lbnRCAhAAIlUKFVRiRmlnaHRTdWJLZXlDbGFzc2lmeRI8";
			array[ExprUtility.Add((-603827156), (603827175))] = "CglkYXRhX2xpc3QYASADKAsyJS5jZmcuYWNoaWV2ZW1lbnQuQ0ZpZ2h0U3Vi";
			array[20] = "S2V5Q2xhc3NpZnlCAhAAYgZwcm90bzM=";
			byte[] array2 = Convert.FromBase64String(string.Concat(array));
			FileDescriptor[] array3 = new FileDescriptor[1];
			array3[ExprUtility.Multiply((-1691519837), (0))] = CfgAchievementEnumReflection.Descriptor;
			GeneratedClrTypeInfo[] array4 = new GeneratedClrTypeInfo[8];
			int num = 0;
			System.Type typeFromHandle = typeof(CAchievement);
			MessageParser<CAchievement> parser = Cfg.Achievement.CAchievement.Parser;
			string[] array5 = new string[11];
			array5[0] = "Id";
			array5[1] = "Icon";
			array5[2] = "StatusLevel";
			array5[3] = "Name";
			array5[4] = "Desc";
			array5[5] = "ShowType";
			array5[6] = "NextId";
			array5[7] = "IsHideState";
			array5[8] = "TaskID";
			array5[9] = "SysId";
			array5[ExprUtility.Add((-201418147), (201418157))] = "SysJump";
			array4[num] = new GeneratedClrTypeInfo(typeFromHandle, parser, array5, null, null, null, null);
			int num2 = 1;
			System.Type typeFromHandle2 = typeof(CAchievementProgress);
			MessageParser<CAchievementProgress> parser2 = Cfg.Achievement.CAchievementProgress.Parser;
			string[] array6 = new string[2];
			array6[ExprUtility.Multiply((-1691519837), (0))] = "Progress";
			array6[1] = "RewardList";
			array4[num2] = new GeneratedClrTypeInfo(typeFromHandle2, parser2, array6, null, null, null, null);
			int num3 = 2;
			System.Type typeFromHandle3 = typeof(Reward);
			MessageParser<Reward> parser3 = Cfg.Achievement.Reward.Parser;
			string[] array7 = new string[2];
			array7[0] = "ItemId";
			array7[1] = "Count";
			array4[num3] = new GeneratedClrTypeInfo(typeFromHandle3, parser3, array7, null, null, null, null);
			int num4 = 3;
			System.Type typeFromHandle4 = typeof(CFightSubKeyClassify);
			MessageParser<CFightSubKeyClassify> parser4 = CFightSubKeyClassify.Parser;
			string[] array8 = new string[2];
			array8[0] = "ID";
			array8[1] = "StatisticalType";
			array4[num4] = new GeneratedClrTypeInfo(typeFromHandle4, parser4, array8, null, null, null, null);
			int num5 = 4;
			System.Type typeFromHandle5 = typeof(TbAchievement);
			MessageParser<TbAchievement> parser5 = Cfg.Achievement.TbAchievement.Parser;
			string[] array9 = new string[1];
			array9[0] = "DataList";
			array4[num5] = new GeneratedClrTypeInfo(typeFromHandle5, parser5, array9, null, null, null, null);
			int num6 = 5;
			System.Type typeFromHandle6 = typeof(TbAchievementProgress);
			MessageParser<TbAchievementProgress> parser6 = Cfg.Achievement.TbAchievementProgress.Parser;
			string[] array10 = new string[1];
			array10[0] = "DataList";
			array4[num6] = new GeneratedClrTypeInfo(typeFromHandle6, parser6, array10, null, null, null, null);
			int num7 = 6;
			System.Type typeFromHandle7 = typeof(TbAchievementTest);
			MessageParser<TbAchievementTest> parser7 = Cfg.Achievement.TbAchievementTest.Parser;
			string[] array11 = new string[1];
			array11[ExprUtility.Multiply((-1691519837), (0))] = "DataList";
			array4[num7] = new GeneratedClrTypeInfo(typeFromHandle7, parser7, array11, null, null, null, null);
			int num8 = 7;
			System.Type typeFromHandle8 = typeof(TbFightSubKeyClassify);
			MessageParser<TbFightSubKeyClassify> parser8 = TbFightSubKeyClassify.Parser;
			string[] array12 = new string[1];
			array12[0] = "DataList";
			array4[num8] = new GeneratedClrTypeInfo(typeFromHandle8, parser8, array12, null, null, null, null);
			descriptor = FileDescriptor.FromGeneratedCode((array2), (array3), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(null, null, array4)));
		}
	}
}
