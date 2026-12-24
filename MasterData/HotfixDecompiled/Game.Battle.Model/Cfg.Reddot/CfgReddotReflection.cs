namespace Cfg.Reddot
{
	public static class CfgReddotReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgReddotReflection()
		{
			byte[] array = Convert.FromBase64String("ChVjb25mL2NmZ19yZWRkb3QucHJvdG8SCmNmZy5yZWRkb3QaGmNvbmYvY2Zn" + "X3JlZGRvdF9lbnVtLnByb3RvIioKB0NSZWREb3QSHwoCaWQYASABKA4yEy5j" + "ZmcucmVkZG90LkVSZWREb3QiNgoIVGJSZWREb3QSKgoJZGF0YV9saXN0GAEg" + "AygLMhMuY2ZnLnJlZGRvdC5DUmVkRG90QgIQAGIGcHJvdG8z");
			FileDescriptor[] array2 = new FileDescriptor[ExprUtility.Xor((-2097817526), (-2097817525))];
			array2[ExprUtility.Multiply((-1691519837), (0))] = CfgReddotEnumReflection.Descriptor;
			GeneratedClrTypeInfo[] array3 = new GeneratedClrTypeInfo[2];
			int num = ExprUtility.Multiply((-1691519837), (0));
			System.Type typeFromHandle = typeof(CRedDot);
			MessageParser<CRedDot> parser = Cfg.Reddot.CRedDot.Parser;
			string[] array4 = new string[ExprUtility.Xor((-2097817526), (-2097817525))];
			array4[ExprUtility.Multiply((-1691519837), (0))] = "Id";
			array3[num] = new GeneratedClrTypeInfo(typeFromHandle, parser, array4, null, null, null, null);
			int num2 = 1;
			System.Type typeFromHandle2 = typeof(TbRedDot);
			MessageParser<TbRedDot> parser2 = Cfg.Reddot.TbRedDot.Parser;
			string[] array5 = new string[ExprUtility.Xor((-2097817526), (-2097817525))];
			array5[ExprUtility.Multiply((-1691519837), (0))] = "DataList";
			array3[num2] = new GeneratedClrTypeInfo(typeFromHandle2, parser2, array5, null, null, null, null);
			descriptor = FileDescriptor.FromGeneratedCode((array), (array2), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(null, null, array3)));
		}
	}
}
