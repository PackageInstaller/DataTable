namespace Cfg.Svrglobalconf
{
	public static class CfgSvrglobalconfEnumReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgSvrglobalconfEnumReflection()
		{
			byte[] array = Convert.FromBase64String("CiFjb25mL2NmZ19zdnJnbG9iYWxjb25mX2VudW0ucHJvdG8SEWNmZy5zdnJn" + "bG9iYWxjb25mKmsKCkVWYWx1ZVR5cGUSFAoQRVZhbHVlVHlwZV9ESUdJVBAA" + "EhsKF0VWYWx1ZVR5cGVfRElHSVRfVkVDVE9SEAESFQoRRVZhbHVlVHlwZV9T" + "VFJJTkcQAhITCg9FVmFsdWVUeXBlX1RJTUUQA2IGcHJvdG8z");
			FileDescriptor[] array2 = new FileDescriptor[0];
			System.Type[] array3 = new System.Type[1];
			array3[0] = typeof(EValueType);
			descriptor = FileDescriptor.FromGeneratedCode((array), (array2), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(array3, null, null)));
		}
	}
}
