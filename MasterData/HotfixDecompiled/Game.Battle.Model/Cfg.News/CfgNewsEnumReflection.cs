namespace Cfg.News
{
	public static class CfgNewsEnumReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgNewsEnumReflection()
		{
			byte[] array = Convert.FromBase64String("Chhjb25mL2NmZ19uZXdzX2VudW0ucHJvdG8SCGNmZy5uZXdzKjYKCE5ld3NU" + "eXBlEhUKEU5ld3NUeXBlX0hFQURMSU5FEAASEwoPTmV3c1R5cGVfTk9STUFM" + "EAFiBnByb3RvMw==");
			FileDescriptor[] array2 = new FileDescriptor[0];
			System.Type[] array3 = new System.Type[1];
			array3[ExprUtility.Multiply((-1691519837), (0))] = typeof(NewsType);
			descriptor = FileDescriptor.FromGeneratedCode((array), (array2), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(array3, null, null)));
		}
	}
}
