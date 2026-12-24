namespace Cfg.Storyvariable
{
	public static class CfgStoryvariableReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgStoryvariableReflection()
		{
			string[] array = new string[8];
			array[0] = "Chxjb25mL2NmZ19zdG9yeXZhcmlhYmxlLnByb3RvEhFjZmcuc3Rvcnl2YXJp";
			array[1] = "YWJsZRoaY29uZi9jZmdfc3RvcnlyZXdhcmQucHJvdG8iVQoJQ1N0b3J5VmFy";
			array[2] = "EhAKCENoYW5nZUlEGAEgASgFEjYKCkNoYW5nZUxpc3QYAiADKAsyHi5jZmcu";
			array[3] = "c3Rvcnl2YXJpYWJsZS5TdG9yeVZhckNtZEICEAAiaQoLU3RvcnlWYXJDbWQS";
			array[4] = "NAoPU3RvcnlSZXdhcmRJbmZvGAEgASgLMhsuY2ZnLnN0b3J5cmV3YXJkLlJl";
			array[5] = "d2FyZEJhc2USEAoIU2hvd1RpcHMYAiABKAgSEgoKVGlwc1RleHRJRBgDIAEo";
			array[6] = "BSJBCgpUYlN0b3J5VmFyEjMKCWRhdGFfbGlzdBgBIAMoCzIcLmNmZy5zdG9y";
			array[7] = "eXZhcmlhYmxlLkNTdG9yeVZhckICEABiBnByb3RvMw==";
			byte[] array2 = Convert.FromBase64String(string.Concat(array));
			FileDescriptor[] array3 = new FileDescriptor[1];
			array3[0] = CfgStoryrewardReflection.Descriptor;
			GeneratedClrTypeInfo[] array4 = new GeneratedClrTypeInfo[3];
			int num = 0;
			System.Type typeFromHandle = typeof(CStoryVar);
			MessageParser<CStoryVar> parser = Cfg.Storyvariable.CStoryVar.Parser;
			string[] array5 = new string[2];
			array5[0] = "ChangeID";
			array5[1] = "ChangeList";
			array4[num] = new GeneratedClrTypeInfo(typeFromHandle, parser, array5, null, null, null, null);
			int num2 = 1;
			System.Type typeFromHandle2 = typeof(StoryVarCmd);
			MessageParser<StoryVarCmd> parser2 = Cfg.Storyvariable.StoryVarCmd.Parser;
			string[] array6 = new string[3];
			array6[0] = "StoryRewardInfo";
			array6[1] = "ShowTips";
			array6[2] = "TipsTextID";
			array4[num2] = new GeneratedClrTypeInfo(typeFromHandle2, parser2, array6, null, null, null, null);
			int num3 = 2;
			System.Type typeFromHandle3 = typeof(TbStoryVar);
			MessageParser<TbStoryVar> parser3 = Cfg.Storyvariable.TbStoryVar.Parser;
			string[] array7 = new string[ExprUtility.Xor((-2097817526), (-2097817525))];
			array7[0] = "DataList";
			array4[num3] = new GeneratedClrTypeInfo(typeFromHandle3, parser3, array7, null, null, null, null);
			descriptor = FileDescriptor.FromGeneratedCode((array2), (array3), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(null, null, array4)));
		}
	}
}
