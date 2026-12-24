namespace Cfg.Commoncondition
{
	public static class CfgCommonconditionEnumReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgCommonconditionEnumReflection()
		{
			string[] array = new string[7];
			array[0] = "CiNjb25mL2NmZ19jb21tb25jb25kaXRpb25fZW51bS5wcm90bxITY2ZnLmNv";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = "bW1vbmNvbmRpdGlvbireAQopRVNjaGVkdWxlUGFydGljaXBhdGlvbkNvbXBh";
			array[2] = "cmVMYXN0U2NoZWR1bGUSNgoyRVNjaGVkdWxlUGFydGljaXBhdGlvbkNvbXBh";
			array[3] = "cmVMYXN0U2NoZWR1bGVfRG9udENhcmUQABI4CjRFU2NoZWR1bGVQYXJ0aWNp";
			array[4] = "cGF0aW9uQ29tcGFyZUxhc3RTY2hlZHVsZV9TYW1lQXNMYXN0EAESPwo7RVNj";
			array[5] = "aGVkdWxlUGFydGljaXBhdGlvbkNvbXBhcmVMYXN0U2NoZWR1bGVfRGlmZmVy";
			array[6] = "ZW50RnJvbUxhc3QQAmIGcHJvdG8z";
			byte[] array2 = Convert.FromBase64String(string.Concat(array));
			FileDescriptor[] array3 = new FileDescriptor[0];
			System.Type[] array4 = new System.Type[ExprUtility.Xor((-2097817526), (-2097817525))];
			array4[0] = typeof(EScheduleParticipationCompareLastSchedule);
			descriptor = FileDescriptor.FromGeneratedCode((array2), (array3), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(array4, null, null)));
		}
	}
}
