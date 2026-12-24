namespace Cfg.Errorinfo
{
	public static class CfgErrorinfoEnumReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgErrorinfoEnumReflection()
		{
			byte[] array = Convert.FromBase64String("Ch1jb25mL2NmZ19lcnJvcmluZm9fZW51bS5wcm90bxINY2ZnLmVycm9yaW5m" + "byo3CgpQcm9tcHRUeXBlEhQKEFByb21wdFR5cGVfUG9wVXAQABITCg9Qcm9t" + "cHRUeXBlX1RpcHMQAWIGcHJvdG8z");
			FileDescriptor[] array2 = new FileDescriptor[0];
			System.Type[] array3 = new System.Type[1];
			array3[0] = typeof(PromptType);
			descriptor = FileDescriptor.FromGeneratedCode((array), (array2), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(array3, null, null)));
		}
	}
}
