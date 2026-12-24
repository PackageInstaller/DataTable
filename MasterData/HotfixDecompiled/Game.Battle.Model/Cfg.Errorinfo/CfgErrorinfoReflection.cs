namespace Cfg.Errorinfo
{
	public static class CfgErrorinfoReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgErrorinfoReflection()
		{
			string[] array = new string[6];
			array[ExprUtility.Multiply((-1691519837), (0))] = "Chhjb25mL2NmZ19lcnJvcmluZm8ucHJvdG8SDWNmZy5lcnJvcmluZm8aHWNv";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = "bmYvY2ZnX2Vycm9yaW5mb19lbnVtLnByb3RvImwKCkNFcnJvckluZm8SCgoC";
			array[2] = "SUQYASABKAUSDAoEVGV4dBgCIAEoCRIUCgxEaXNwbGF5b3JOb3QYAyABKAUS";
			array[3] = "LgoLRVByb21wdFR5cGUYBCABKA4yGS5jZmcuZXJyb3JpbmZvLlByb21wdFR5";
			array[4] = "cGUiPwoLVGJFcnJvckluZm8SMAoJZGF0YV9saXN0GAEgAygLMhkuY2ZnLmVy";
			array[5] = "cm9yaW5mby5DRXJyb3JJbmZvQgIQAGIGcHJvdG8z";
			byte[] array2 = Convert.FromBase64String(string.Concat(array));
			FileDescriptor[] array3 = new FileDescriptor[1];
			array3[0] = CfgErrorinfoEnumReflection.Descriptor;
			GeneratedClrTypeInfo[] array4 = new GeneratedClrTypeInfo[2];
			int num = 0;
			System.Type typeFromHandle = typeof(CErrorInfo);
			MessageParser<CErrorInfo> parser = Cfg.Errorinfo.CErrorInfo.Parser;
			string[] array5 = new string[4];
			array5[0] = "ID";
			array5[1] = "Text";
			array5[2] = "DisplayorNot";
			array5[3] = "EPromptType";
			array4[num] = new GeneratedClrTypeInfo(typeFromHandle, parser, array5, null, null, null, null);
			int num2 = 1;
			System.Type typeFromHandle2 = typeof(TbErrorInfo);
			MessageParser<TbErrorInfo> parser2 = Cfg.Errorinfo.TbErrorInfo.Parser;
			string[] array6 = new string[1];
			array6[ExprUtility.Multiply((-1691519837), (0))] = "DataList";
			array4[num2] = new GeneratedClrTypeInfo(typeFromHandle2, parser2, array6, null, null, null, null);
			descriptor = FileDescriptor.FromGeneratedCode((array2), (array3), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(null, null, array4)));
		}
	}
}
