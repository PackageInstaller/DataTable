namespace Cfg.Accountinitial
{
	public static class CfgAccountinitialReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgAccountinitialReflection()
		{
			string[] array = new string[7];
			array[0] = "Ch1jb25mL2NmZ19hY2NvdW50aW5pdGlhbC5wcm90bxISY2ZnLmFjY291bnRp";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = "bml0aWFsGiJjb25mL2NmZ19hY2NvdW50aW5pdGlhbF9lbnVtLnByb3RvImUK";
			array[2] = "DENJbml0aWFsSXRlbRIOCgZJdGVtSWQYASABKAUSEQoJSXRlbUNvdW50GAIg";
			array[3] = "ASgFEjIKBlJlYXNvbhgDIAEoDjIiLmNmZy5hY2NvdW50aW5pdGlhbC5FSW5p";
			array[4] = "dGlhbFJlYXNvbiJICg1UYkluaXRpYWxJdGVtEjcKCWRhdGFfbGlzdBgBIAMo";
			array[5] = "CzIgLmNmZy5hY2NvdW50aW5pdGlhbC5DSW5pdGlhbEl0ZW1CAhAAYgZwcm90";
			array[6] = "bzM=";
			byte[] array2 = Convert.FromBase64String(string.Concat(array));
			FileDescriptor[] array3 = new FileDescriptor[ExprUtility.Xor((-2097817526), (-2097817525))];
			array3[0] = CfgAccountinitialEnumReflection.Descriptor;
			GeneratedClrTypeInfo[] array4 = new GeneratedClrTypeInfo[2];
			int num = 0;
			System.Type typeFromHandle = typeof(CInitialItem);
			MessageParser<CInitialItem> parser = CInitialItem.Parser;
			string[] array5 = new string[3];
			array5[ExprUtility.Multiply((-1691519837), (0))] = "ItemId";
			array5[ExprUtility.Xor((-2097817526), (-2097817525))] = "ItemCount";
			array5[2] = "Reason";
			array4[num] = new GeneratedClrTypeInfo(typeFromHandle, parser, array5, null, null, null, null);
			int num2 = 1;
			System.Type typeFromHandle2 = typeof(TbInitialItem);
			MessageParser<TbInitialItem> parser2 = TbInitialItem.Parser;
			string[] array6 = new string[1];
			array6[ExprUtility.Multiply((-1691519837), (0))] = "DataList";
			array4[num2] = new GeneratedClrTypeInfo(typeFromHandle2, parser2, array6, null, null, null, null);
			descriptor = FileDescriptor.FromGeneratedCode((array2), (array3), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(null, null, array4)));
		}
	}
}
