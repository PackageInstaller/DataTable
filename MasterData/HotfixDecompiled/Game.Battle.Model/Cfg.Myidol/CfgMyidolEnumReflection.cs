namespace Cfg.Myidol
{
	public static class CfgMyidolEnumReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgMyidolEnumReflection()
		{
			byte[] array = Convert.FromBase64String("Chpjb25mL2NmZ19teWlkb2xfZW51bS5wcm90bxIKY2ZnLm15aWRvbCpCCg5T" + "dHJlYW1lclN0YXR1cxIXChNTdHJlYW1lclN0YXR1c19Ob25lEAASFwoTU3Ry" + "ZWFtZXJTdGF0dXNfU2hvdxABYgZwcm90bzM=");
			FileDescriptor[] array2 = new FileDescriptor[0];
			System.Type[] array3 = new System.Type[1];
			array3[ExprUtility.Multiply((-1691519837), (0))] = typeof(StreamerStatus);
			descriptor = FileDescriptor.FromGeneratedCode((array), (array2), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(array3, null, null)));
		}
	}
}
