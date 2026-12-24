namespace Cfg.Phone
{
	public static class CfgPhoneEnumReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgPhoneEnumReflection()
		{
			string[] array = new string[5];
			array[0] = "Chljb25mL2NmZ19waG9uZV9lbnVtLnByb3RvEgljZmcucGhvbmUqYwoNRGly";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = "ZWN0b3J5VHlwZRIcChhEaXJlY3RvcnlUeXBlX0lORElWSURVQUwQABIXChNE";
			array[2] = "aXJlY3RvcnlUeXBlX0dST1VQEAESGwoXRGlyZWN0b3J5VHlwZV9URUFNR1JP";
			array[3] = "VVAQAioyCglDb25kaXRpb24SEgoOQ29uZGl0aW9uX1BMT1QQABIRCg1Db25k";
			array[4] = "aXRpb25fREVWEAFiBnByb3RvMw==";
			byte[] array2 = Convert.FromBase64String(string.Concat(array));
			FileDescriptor[] array3 = new FileDescriptor[0];
			System.Type[] array4 = new System.Type[2];
			array4[ExprUtility.Multiply((-1691519837), (0))] = typeof(DirectoryType);
			array4[1] = typeof(Condition);
			descriptor = FileDescriptor.FromGeneratedCode((array2), (array3), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(array4, null, null)));
		}
	}
}
