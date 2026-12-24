namespace Cfg.Mall
{
	public static class CfgMallEnumReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgMallEnumReflection()
		{
			byte[] array = Convert.FromBase64String("Chhjb25mL2NmZ19tYWxsX2VudW0ucHJvdG8SCGNmZy5tYWxsKk4KBEVUYWIS" + "EgoORVRhYl9SRUNPTU1FTkQQABINCglFVGFiX0dJRlQQARITCg9FVGFiX0NP" + "TlNVTUFCTEUQAhIOCgpFVGFiX1RPS0VOEANiBnByb3RvMw==");
			FileDescriptor[] array2 = new FileDescriptor[0];
			System.Type[] array3 = new System.Type[1];
			array3[ExprUtility.Multiply((-1691519837), (0))] = typeof(ETab);
			descriptor = FileDescriptor.FromGeneratedCode((array), (array2), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(array3, null, null)));
		}
	}
}
