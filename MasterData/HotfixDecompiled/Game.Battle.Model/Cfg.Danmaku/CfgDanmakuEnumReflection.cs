namespace Cfg.Danmaku
{
	public static class CfgDanmakuEnumReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgDanmakuEnumReflection()
		{
			byte[] array = Convert.FromBase64String("Chtjb25mL2NmZ19kYW5tYWt1X2VudW0ucHJvdG8SC2NmZy5kYW5tYWt1KiwK" + "BUVUeXBlEhEKDUVUeXBlX0ZJTExJTkcQABIQCgxFVHlwZV9OT1JNQUwQAWIG" + "cHJvdG8z");
			FileDescriptor[] array2 = new FileDescriptor[0];
			System.Type[] array3 = new System.Type[1];
			array3[0] = typeof(EType);
			descriptor = FileDescriptor.FromGeneratedCode((array), (array2), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(array3, null, null)));
		}
	}
}
