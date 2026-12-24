namespace Cfg.Storyvar
{
	public static class CfgStoryvarEnumReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgStoryvarEnumReflection()
		{
			string[] array = new string[5];
			array[0] = "Chxjb25mL2NmZ19zdG9yeXZhcl9lbnVtLnByb3RvEgxjZmcuc3Rvcnl2YXIq";
			array[1] = "gQEKCkVWYWx1ZVR5cGUSFwoTRVZhbHVlVHlwZV9QUkVTU1VSRRAAEhsKF0VW";
			array[2] = "YWx1ZVR5cGVfUkVMQVRJT05TSElQEAESFQoRRVZhbHVlVHlwZV9TVEFUVVMQ";
			array[3] = "AhITCg9FVmFsdWVUeXBlX0ZBTlMQAxIRCg1FVmFsdWVUeXBlX1BUEARiBnBy";
			array[4] = "b3RvMw==";
			byte[] array2 = Convert.FromBase64String(string.Concat(array));
			FileDescriptor[] array3 = new FileDescriptor[0];
			System.Type[] array4 = new System.Type[1];
			array4[0] = typeof(EValueType);
			descriptor = FileDescriptor.FromGeneratedCode((array2), (array3), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(array4, null, null)));
		}
	}
}
