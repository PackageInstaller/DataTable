namespace Cfg.Serverconfig
{
	public static class CfgServerconfigEnumReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgServerconfigEnumReflection()
		{
			byte[] array = Convert.FromBase64String("CiBjb25mL2NmZ19zZXJ2ZXJjb25maWdfZW51bS5wcm90bxIQY2ZnLnNlcnZl" + "cmNvbmZpZypZCg5FU2VydmVyRW52VHlwZRIWChJFU2VydmVyRW52VHlwZV9E" + "ZXYQABIWChJFU2VydmVyRW52VHlwZV9JZGMQARIXChNFU2VydmVyRW52VHlw" + "ZV9TZWxmEAJiBnByb3RvMw==");
			FileDescriptor[] array2 = new FileDescriptor[ExprUtility.Multiply((-1691519837), (0))];
			System.Type[] array3 = new System.Type[ExprUtility.Xor((-2097817526), (-2097817525))];
			array3[ExprUtility.Multiply((-1691519837), (0))] = typeof(EServerEnvType);
			descriptor = FileDescriptor.FromGeneratedCode((array), (array2), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(array3, null, null)));
		}
	}
}
