namespace Cfg.Systemstory
{
	public static class CfgSystemstoryEnumReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgSystemstoryEnumReflection()
		{
			string[] array = new string[6];
			array[0] = "Ch9jb25mL2NmZ19zeXN0ZW1zdG9yeV9lbnVtLnByb3RvEg9jZmcuc3lzdGVt";
			array[1] = "c3RvcnkqZQoLRU1vZHVsZVR5cGUSFwoTRU1vZHVsZVR5cGVfUHJlZmFjZRAA";
			array[2] = "Eh0KGUVNb2R1bGVUeXBlX01haW5TdG9yeWxpbmUQARIeChpFTW9kdWxlVHlw";
			array[3] = "ZV9BZnRlckN1bHRpdmF0ZRACKkcKDEVTdG9yeUlEVHlwZRIYChRFU3RvcnlJ";
			array[4] = "RFR5cGVfTG9naWNJRBAAEh0KGUVTdG9yeUlEVHlwZV9TdG9yeUZpbGVzSUQQ";
			array[5] = "AWIGcHJvdG8z";
			byte[] array2 = Convert.FromBase64String(string.Concat(array));
			FileDescriptor[] array3 = new FileDescriptor[ExprUtility.Multiply((-1691519837), (0))];
			System.Type[] array4 = new System.Type[2];
			array4[0] = typeof(EModuleType);
			array4[1] = typeof(EStoryIDType);
			descriptor = FileDescriptor.FromGeneratedCode((array2), (array3), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(array4, null, null)));
		}
	}
}
