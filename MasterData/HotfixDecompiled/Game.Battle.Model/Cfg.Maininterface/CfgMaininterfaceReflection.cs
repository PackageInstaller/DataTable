namespace Cfg.Maininterface
{
	public static class CfgMaininterfaceReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgMaininterfaceReflection()
		{
			string[] array = new string[25];
			array[0] = "Chxjb25mL2NmZ19tYWluaW50ZXJmYWNlLnByb3RvEhFjZmcubWFpbmludGVy";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = "ZmFjZRofY29uZi9jZmdfY3VsdGl2YXRpb25fZW51bS5wcm90bxogY29uZi9j";
			array[2] = "ZmdfaXBfY2hhcmFjdGVyX2VudW0ucHJvdG8ibAoQQ1NjZW5lVGltZVBlcmlv";
			array[3] = "ZBI0CgZtb21lbnQYASABKA4yJC5jZmcuY3VsdGl2YXRpb24uRVNjaGVkdWxl";
			array[4] = "TW9tZW50VHlwZRIQCghzY2VuZV9pZBgCIAEoBRIQCghzdGF0ZV9pZBgDIAEo";
			array[5] = "BSKKAwoYQ01haW5BY3Rpdml0eVBlcmZvcm1hbmNlEgoKAklEGAEgASgFEg0K";
			array[6] = "BUFjdElEGAIgASgFEi8KBElQSUQYAyABKA4yIS5jZmcuaXBfY2hhcmFjdGVy";
			array[7] = "LklQQ2hhcmFjdGVyRW51bRIYChBSZXBlbElkbGVQZXJmb3JtGAQgASgIEhwK";
			array[8] = "FFJlcGVsUGVyc29uYWxQZXJmb3JtGAUgASgIEg4KBkJpdFNldBgGIAEoBRIQ";
			array[9] = "CghQcmlvcml0eRgHIAEoBRIVCg1QZXJmb3JtYW5jZUlEGAggASgFEhwKFEF2";
			array[10] = "YXRhclBlcmZvcm1Mb2dpY0lEGAkgASgFEh8KF0F2YXRhclRyYW5zaXRpb25M";
			array[ExprUtility.Multiply((-1698596379), (-1555418321))] = "b2dpY0lEGAogASgFEhQKDFN0b3J5TG9naWNJZBgLIAEoBRIXCg9BdmF0YXJH";
			array[12] = "dWlkZUljb24YDCABKAkSQwoJSnVkZ2VMaXN0GA0gAygLMiwuY2ZnLm1haW5p";
			array[13] = "bnRlcmZhY2UuQ01haW5QZXJmb3JtSnVkZ2VCYXNlSXRlbUICEAAi5QEKGUNN";
			array[ExprUtility.Add((1343776737), (-1343776723))] = "YWluUGVyZm9ybUp1ZGdlQmFzZUl0ZW0SOwoOQ0lwVW5sb2NrSnVkZ2UYAiAB";
			array[0x7FE0CA88 ^ 2145438343] = "KAsyIS5jZmcubWFpbmludGVyZmFjZS5DSXBVbmxvY2tKdWRnZUgAEjsKDkNG";
			array[16] = "dW5zQ2FyZEp1ZGdlGAEgASgLMiEuY2ZnLm1haW5pbnRlcmZhY2UuQ0Z1bnND";
			array[17] = "YXJkSnVkZ2VIABJFChNDQ3VyQWN0Tm9uZUNvbXBsZXRlGAMgASgLMiYuY2Zn";
			array[18] = "Lm1haW5pbnRlcmZhY2UuQ0N1ckFjdE5vbmVDb21wbGV0ZUgAQgcKBXZhbHVl";
			array[19] = "IkEKDkNGdW5zQ2FyZEp1ZGdlEi8KBElQSUQYASABKA4yIS5jZmcuaXBfY2hh";
			array[20] = "cmFjdGVyLklQQ2hhcmFjdGVyRW51bSJBCg5DSXBVbmxvY2tKdWRnZRIvCgRJ";
			array[ExprUtility.Add((-225272162), (225272183))] = "UElEGAEgASgOMiEuY2ZnLmlwX2NoYXJhY3Rlci5JUENoYXJhY3RlckVudW0i";
			array[22] = "FQoTQ0N1ckFjdE5vbmVDb21wbGV0ZSJfChlUYk1haW5BY3Rpdml0eVBlcmZv";
			array[23] = "cm1hbmNlEkIKCWRhdGFfbGlzdBgBIAMoCzIrLmNmZy5tYWluaW50ZXJmYWNl";
			array[24] = "LkNNYWluQWN0aXZpdHlQZXJmb3JtYW5jZUICEABiBnByb3RvMw==";
			byte[] array2 = Convert.FromBase64String(string.Concat(array));
			FileDescriptor[] array3 = new FileDescriptor[2];
			array3[0] = CfgCultivationEnumReflection.Descriptor;
			array3[1] = CfgIpCharacterEnumReflection.Descriptor;
			GeneratedClrTypeInfo[] array4 = new GeneratedClrTypeInfo[7];
			int num = 0;
			System.Type typeFromHandle = typeof(CSceneTimePeriod);
			MessageParser<CSceneTimePeriod> parser = Cfg.Maininterface.CSceneTimePeriod.Parser;
			string[] array5 = new string[3];
			array5[0] = "Moment";
			array5[1] = "SceneId";
			array5[2] = "StateId";
			array4[num] = new GeneratedClrTypeInfo(typeFromHandle, parser, array5, null, null, null, null);
			int num2 = 1;
			System.Type typeFromHandle2 = typeof(CMainActivityPerformance);
			MessageParser<CMainActivityPerformance> parser2 = Cfg.Maininterface.CMainActivityPerformance.Parser;
			string[] array6 = new string[13];
			array6[0] = "ID";
			array6[ExprUtility.Xor((-2097817526), (-2097817525))] = "ActID";
			array6[2] = "IPID";
			array6[3] = "RepelIdlePerform";
			array6[4] = "RepelPersonalPerform";
			array6[5] = "BitSet";
			array6[6] = "Priority";
			array6[7] = "PerformanceID";
			array6[8] = "AvatarPerformLogicID";
			array6[9] = "AvatarTransitionLogicID";
			array6[10] = "StoryLogicId";
			array6[11] = "AvatarGuideIcon";
			array6[ExprUtility.Xor((-2121671537), (-2121671549))] = "JudgeList";
			array4[num2] = new GeneratedClrTypeInfo(typeFromHandle2, parser2, array6, null, null, null, null);
			int num3 = 2;
			System.Type typeFromHandle3 = typeof(CMainPerformJudgeBaseItem);
			MessageParser<CMainPerformJudgeBaseItem> parser3 = Cfg.Maininterface.CMainPerformJudgeBaseItem.Parser;
			string[] array7 = new string[3];
			array7[0] = "CIpUnlockJudge";
			array7[1] = "CFunsCardJudge";
			array7[2] = "CCurActNoneComplete";
			string[] array8 = new string[1];
			array8[0] = "Value";
			array4[num3] = new GeneratedClrTypeInfo(typeFromHandle3, parser3, array7, array8, null, null, null);
			int num4 = 3;
			System.Type typeFromHandle4 = typeof(CFunsCardJudge);
			MessageParser<CFunsCardJudge> parser4 = Cfg.Maininterface.CFunsCardJudge.Parser;
			string[] array9 = new string[1];
			array9[0] = "IPID";
			array4[num4] = new GeneratedClrTypeInfo(typeFromHandle4, parser4, array9, null, null, null, null);
			int num5 = ExprUtility.Add((2018297415), (-2018297411));
			System.Type typeFromHandle5 = typeof(CIpUnlockJudge);
			MessageParser<CIpUnlockJudge> parser5 = Cfg.Maininterface.CIpUnlockJudge.Parser;
			string[] array10 = new string[ExprUtility.Xor((-2097817526), (-2097817525))];
			array10[0] = "IPID";
			array4[num5] = new GeneratedClrTypeInfo(typeFromHandle5, parser5, array10, null, null, null, null);
			array4[5] = new GeneratedClrTypeInfo(typeof(CCurActNoneComplete), Cfg.Maininterface.CCurActNoneComplete.Parser, null, null, null, null, null);
			int num6 = 6;
			System.Type typeFromHandle6 = typeof(TbMainActivityPerformance);
			MessageParser<TbMainActivityPerformance> parser6 = Cfg.Maininterface.TbMainActivityPerformance.Parser;
			string[] array11 = new string[ExprUtility.Xor((-2097817526), (-2097817525))];
			array11[ExprUtility.Multiply((-1691519837), (0))] = "DataList";
			array4[num6] = new GeneratedClrTypeInfo(typeFromHandle6, parser6, array11, null, null, null, null);
			descriptor = FileDescriptor.FromGeneratedCode((array2), (array3), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(null, null, array4)));
		}
	}
}
