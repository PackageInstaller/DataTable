namespace Cfg.Buffuiview
{
	public static class CfgBuffuiviewEnumReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgBuffuiviewEnumReflection()
		{
			byte[] array = Convert.FromBase64String("Ch5jb25mL2NmZ19idWZmdWl2aWV3X2VudW0ucHJvdG8SDmNmZy5idWZmdWl2" + "aWV3KnUKD0VCdWZmVUlWaWV3VHlwZRIYChRFQnVmZlVJVmlld1R5cGVfTnVs" + "bBAAEiAKHEVCdWZmVUlWaWV3VHlwZV9Gb3JiaWRfVGFmZWkQARImCiJFQnVm" + "ZlVJVmlld1R5cGVfRm9yYmlkX1poZXl1YW5sdWx1EAJiBnByb3RvMw==");
			FileDescriptor[] array2 = new FileDescriptor[0];
			System.Type[] array3 = new System.Type[1];
			array3[0] = typeof(EBuffUIViewType);
			descriptor = FileDescriptor.FromGeneratedCode((array), (array2), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(array3, null, null)));
		}
	}
}
