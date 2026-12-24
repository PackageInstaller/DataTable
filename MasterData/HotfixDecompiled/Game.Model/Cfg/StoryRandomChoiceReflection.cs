namespace Cfg
{
	public static class StoryRandomChoiceReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static StoryRandomChoiceReflection()
		{
			string[] array = new string[5];
			array[0] = "Chxjb25mL1N0b3J5UmFuZG9tQ2hvaWNlLnByb3RvEgNjZmciRgoVU3RvcnlS";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = "YW5kb21DaG9pY2VEYXRhEg8KB3N0b3J5SUQYASABKAUSHAoUcmFuZG9tQ2hv";
			array[2] = "aWNlUG9vbExpc3QYAiADKAUiRAoYU3RvcnlSYW5kb21DaG9pY2VJbmZvTXNn";
			array[3] = "EigKBGRhdGEYASADKAsyGi5jZmcuU3RvcnlSYW5kb21DaG9pY2VEYXRhYgZw";
			array[ExprUtility.Add((2018297415), (-2018297411))] = "cm90bzM=";
			byte[] array2 = Convert.FromBase64String(string.Concat(array));
			FileDescriptor[] array3 = new FileDescriptor[ExprUtility.Multiply((-1691519837), (0))];
			GeneratedClrTypeInfo[] array4 = new GeneratedClrTypeInfo[2];
			int num = 0;
			Type typeFromHandle = typeof(StoryRandomChoiceData);
			MessageParser<StoryRandomChoiceData> parser = StoryRandomChoiceData.Parser;
			string[] array5 = new string[2];
			array5[0] = "StoryID";
			array5[1] = "RandomChoicePoolList";
			array4[num] = new GeneratedClrTypeInfo(typeFromHandle, parser, array5, null, null, null, null);
			int num2 = 1;
			Type typeFromHandle2 = typeof(StoryRandomChoiceInfoMsg);
			MessageParser<StoryRandomChoiceInfoMsg> parser2 = StoryRandomChoiceInfoMsg.Parser;
			string[] array6 = new string[ExprUtility.Xor((-2097817526), (-2097817525))];
			array6[ExprUtility.Multiply((-1691519837), (0))] = "Data";
			array4[num2] = new GeneratedClrTypeInfo(typeFromHandle2, parser2, array6, null, null, null, null);
			descriptor = FileDescriptor.FromGeneratedCode((array2), (array3), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(null, null, array4)));
		}
	}
}
