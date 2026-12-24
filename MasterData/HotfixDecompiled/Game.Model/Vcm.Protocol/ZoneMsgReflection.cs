namespace Vcm.Protocol
{
	public static class ZoneMsgReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static ZoneMsgReflection()
		{
			byte[] array = Convert.FromBase64String("Cg56b25lX21zZy5wcm90bxIMdmNtLnByb3RvY29sGhFwYnBfb3B0aW9ucy5w" + "cm90bxoRY29tbW9uX2RhdGEucHJvdG9CGZKCGRVjb21faW5jbHVkZS9jb21f" + "ZGVmLmhiBnByb3RvMw==");
			FileDescriptor[] array2 = new FileDescriptor[2];
			array2[0] = PbpOptionsReflection.Descriptor;
			array2[ExprUtility.Xor((-2097817526), (-2097817525))] = CommonDataReflection.Descriptor;
			descriptor = FileDescriptor.FromGeneratedCode((array), (array2), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(null, null, null)));
		}
	}
}
