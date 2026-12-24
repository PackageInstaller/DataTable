namespace Cfg.Coach
{
	public static class CfgCoachEnumReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgCoachEnumReflection()
		{
			byte[] array = Convert.FromBase64String("Chljb25mL2NmZ19jb2FjaF9lbnVtLnByb3RvEgljZmcuY29hY2gqUAoLRUNv" + "YWNoR3JhZGUSEwoPRUNvYWNoR3JhZGVfTG93EAASFgoSRUNvYWNoR3JhZGVf" + "TWlkZGxlEAESFAoQRUNvYWNoR3JhZGVfSGlnaBACYgZwcm90bzM=");
			FileDescriptor[] array2 = new FileDescriptor[0];
			System.Type[] array3 = new System.Type[1];
			array3[ExprUtility.Multiply((-1691519837), (0))] = typeof(ECoachGrade);
			descriptor = FileDescriptor.FromGeneratedCode((array), (array2), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(array3, null, null)));
		}
	}
}
