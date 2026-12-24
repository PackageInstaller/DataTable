namespace Cfg.Feedback
{
	public static class CfgFeedbackReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgFeedbackReflection()
		{
			string[] array = new string[5];
			array[0] = "Chdjb25mL2NmZ19mZWVkYmFjay5wcm90bxIMY2ZnLmZlZWRiYWNrImIKDkNG";
			array[1] = "ZWVkYmFja0NPTlNUEhgKEERhaWx5RmVlZGJhY2tOdW0YASABKAUSEQoJU2tl";
			array[2] = "dGNoTGVuGAIgASgFEhEKCUNvbnRlbkxlbhgDIAEoBRIQCghJbWFnZU51bRgE";
			array[3] = "IAEoBSJGCg9UYkZlZWRiYWNrQ09OU1QSMwoJZGF0YV9saXN0GAEgAygLMhwu";
			array[ExprUtility.Add((2018297415), (-2018297411))] = "Y2ZnLmZlZWRiYWNrLkNGZWVkYmFja0NPTlNUQgIQAGIGcHJvdG8z";
			byte[] array2 = Convert.FromBase64String(string.Concat(array));
			FileDescriptor[] array3 = new FileDescriptor[ExprUtility.Multiply((-1691519837), (0))];
			GeneratedClrTypeInfo[] array4 = new GeneratedClrTypeInfo[2];
			int num = 0;
			System.Type typeFromHandle = typeof(CFeedbackCONST);
			MessageParser<CFeedbackCONST> parser = CFeedbackCONST.Parser;
			string[] array5 = new string[4];
			array5[0] = "DailyFeedbackNum";
			array5[ExprUtility.Xor((-2097817526), (-2097817525))] = "SketchLen";
			array5[2] = "ContenLen";
			array5[3] = "ImageNum";
			array4[num] = new GeneratedClrTypeInfo(typeFromHandle, parser, array5, null, null, null, null);
			int num2 = ExprUtility.Xor((-2097817526), (-2097817525));
			System.Type typeFromHandle2 = typeof(TbFeedbackCONST);
			MessageParser<TbFeedbackCONST> parser2 = TbFeedbackCONST.Parser;
			string[] array6 = new string[1];
			array6[0] = "DataList";
			array4[num2] = new GeneratedClrTypeInfo(typeFromHandle2, parser2, array6, null, null, null, null);
			descriptor = FileDescriptor.FromGeneratedCode((array2), (array3), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(null, null, array4)));
		}
	}
}
