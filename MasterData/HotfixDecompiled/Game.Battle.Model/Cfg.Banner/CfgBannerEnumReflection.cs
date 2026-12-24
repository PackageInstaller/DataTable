namespace Cfg.Banner
{
	public static class CfgBannerEnumReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgBannerEnumReflection()
		{
			byte[] array = Convert.FromBase64String("Chpjb25mL2NmZ19iYW5uZXJfZW51bS5wcm90bxIKY2ZnLmJhbm5lcipLCgtF" + "QmFubmVyVHlwZRIhCh1FQmFubmVyVHlwZV9FTVBUWV9QTEFDRUhPTERFUhAA" + "EhkKFUVCYW5uZXJUeXBlX01haW5Mb2JieRABYgZwcm90bzM=");
			FileDescriptor[] array2 = new FileDescriptor[ExprUtility.Multiply((-1691519837), (0))];
			System.Type[] array3 = new System.Type[ExprUtility.Xor((-2097817526), (-2097817525))];
			array3[0] = typeof(EBannerType);
			descriptor = FileDescriptor.FromGeneratedCode((array), (array2), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(array3, null, null)));
		}
	}
}
