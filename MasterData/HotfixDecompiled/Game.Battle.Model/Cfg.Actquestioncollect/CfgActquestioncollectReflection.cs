namespace Cfg.Actquestioncollect
{
	public static class CfgActquestioncollectReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgActquestioncollectReflection()
		{
			string[] array = new string[6];
			array[0] = "CiFjb25mL2NmZ19hY3RxdWVzdGlvbmNvbGxlY3QucHJvdG8SFmNmZy5hY3Rx";
			array[1] = "dWVzdGlvbmNvbGxlY3QidQoOQ1F1ZXN0aW9ubmFpcmUSDQoFQWN0SUQYASAB";
			array[2] = "KAUSFwoPUXVlc3Rpb25uYWlyZUlEGAIgASgFEg4KBlRhc2tJRBgDIAEoBRIM";
			array[3] = "CgROYW1lGAQgASgJEgsKA1VybBgFIAEoCRIQCghQcmlvcml0eRgGIAEoBSJQ";
			array[ExprUtility.Add((2018297415), (-2018297411))] = "Cg9UYlF1ZXN0aW9ubmFpcmUSPQoJZGF0YV9saXN0GAEgAygLMiYuY2ZnLmFj";
			array[5] = "dHF1ZXN0aW9uY29sbGVjdC5DUXVlc3Rpb25uYWlyZUICEABiBnByb3RvMw==";
			byte[] array2 = Convert.FromBase64String(string.Concat(array));
			FileDescriptor[] array3 = new FileDescriptor[0];
			GeneratedClrTypeInfo[] array4 = new GeneratedClrTypeInfo[2];
			int num = 0;
			System.Type typeFromHandle = typeof(CQuestionnaire);
			MessageParser<CQuestionnaire> parser = CQuestionnaire.Parser;
			string[] array5 = new string[6];
			array5[ExprUtility.Multiply((-1691519837), (0))] = "ActID";
			array5[1] = "QuestionnaireID";
			array5[2] = "TaskID";
			array5[3] = "Name";
			array5[4] = "Url";
			array5[5] = "Priority";
			array4[num] = new GeneratedClrTypeInfo(typeFromHandle, parser, array5, null, null, null, null);
			int num2 = ExprUtility.Xor((-2097817526), (-2097817525));
			System.Type typeFromHandle2 = typeof(TbQuestionnaire);
			MessageParser<TbQuestionnaire> parser2 = TbQuestionnaire.Parser;
			string[] array6 = new string[ExprUtility.Xor((-2097817526), (-2097817525))];
			array6[ExprUtility.Multiply((-1691519837), (0))] = "DataList";
			array4[num2] = new GeneratedClrTypeInfo(typeFromHandle2, parser2, array6, null, null, null, null);
			descriptor = FileDescriptor.FromGeneratedCode((array2), (array3), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(null, null, array4)));
		}
	}
}
