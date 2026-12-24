namespace Cfg
{
	public static class StoryCmdReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static StoryCmdReflection()
		{
			string[] array = new string[6];
			array[ExprUtility.Multiply((-1691519837), (0))] = "ChNjb25mL1N0b3J5Q21kLnByb3RvEgNjZmciUQoMU3RvcnlDbWROb2RlEg4K";
			array[1] = "Bm5vZGVJRBgBIAEoBRIWCg5leGNsdXNpb25Hcm91cBgCIAEoBRILCgNjbWQY";
			array[2] = "AyABKAUSDAoEYXJncxgEIAMoBSJGChFTdG9yeUNtZFN0b3J5SW5mbxIPCgdz";
			array[3] = "dG9yeUlEGAEgASgFEiAKBW5vZGVzGAIgAygLMhEuY2ZnLlN0b3J5Q21kTm9k";
			array[ExprUtility.Add((2018297415), (-2018297411))] = "ZSI3Cg9TdG9yeUNtZEluZm9Nc2cSJAoEZGF0YRgBIAMoCzIWLmNmZy5TdG9y";
			array[5] = "eUNtZFN0b3J5SW5mb2IGcHJvdG8z";
			byte[] array2 = Convert.FromBase64String(string.Concat(array));
			FileDescriptor[] array3 = new FileDescriptor[0];
			GeneratedClrTypeInfo[] array4 = new GeneratedClrTypeInfo[3];
			int num = 0;
			Type typeFromHandle = typeof(StoryCmdNode);
			MessageParser<StoryCmdNode> parser = StoryCmdNode.Parser;
			string[] array5 = new string[4];
			array5[0] = "NodeID";
			array5[ExprUtility.Xor((-2097817526), (-2097817525))] = "ExclusionGroup";
			array5[2] = "Cmd";
			array5[3] = "Args";
			array4[num] = new GeneratedClrTypeInfo(typeFromHandle, parser, array5, null, null, null, null);
			int num2 = 1;
			Type typeFromHandle2 = typeof(StoryCmdStoryInfo);
			MessageParser<StoryCmdStoryInfo> parser2 = StoryCmdStoryInfo.Parser;
			string[] array6 = new string[2];
			array6[0] = "StoryID";
			array6[ExprUtility.Xor((-2097817526), (-2097817525))] = "Nodes";
			array4[num2] = new GeneratedClrTypeInfo(typeFromHandle2, parser2, array6, null, null, null, null);
			int num3 = 2;
			Type typeFromHandle3 = typeof(StoryCmdInfoMsg);
			MessageParser<StoryCmdInfoMsg> parser3 = StoryCmdInfoMsg.Parser;
			string[] array7 = new string[1];
			array7[ExprUtility.Multiply((-1691519837), (0))] = "Data";
			array4[num3] = new GeneratedClrTypeInfo(typeFromHandle3, parser3, array7, null, null, null, null);
			descriptor = FileDescriptor.FromGeneratedCode((array2), (array3), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(null, null, array4)));
		}
	}
}
