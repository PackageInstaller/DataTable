namespace Cfg.Act
{
	public static class CfgActEnumReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgActEnumReflection()
		{
			string[] array = new string[12];
			array[ExprUtility.Multiply((-1691519837), (0))] = "Chdjb25mL2NmZ19hY3RfZW51bS5wcm90bxIHY2ZnLmFjdCrLAQoIRUFjdFR5";
			array[1] = "cGUSEQoNRUFjdFR5cGVfTk9ORRAAEhcKE0VBY3RUeXBlX0NvbW1vblRhc2sQ";
			array[2] = "ARIcChhFQWN0VHlwZV9WdHViZXJDaGFsbGVuZ2UQAhIYChRFQWN0VHlwZV9W";
			array[3] = "dHViZXJCbGVzcxADEhoKFkVBY3RUeXBlX05ld1NldmVuR3VpZGUQBBIhCh1F";
			array[4] = "QWN0VHlwZV9RdWVzdGlvbm5haXJlQ29sbGVjdBAFEhwKGEVBY3RUeXBlX1Jl";
			array[5] = "dHVybkdpZnRTdG9yeRAGKp4CCgxFQWN0U2hvd1R5cGUSFQoRRUFjdFNob3dU";
			array[6] = "eXBlX05PTkUQABIbChdFQWN0U2hvd1R5cGVfU2V2ZW5Mb2dpbhABEiAKHEVB";
			array[7] = "Y3RTaG93VHlwZV9WdHViZXJDaGFsbGVuZ2UQAhIcChhFQWN0U2hvd1R5cGVf";
			array[8] = "VnR1YmVyQmxlc3MQAxIeChpFQWN0U2hvd1R5cGVfTmV3U2V2ZW5HdWlkZRAE";
			array[9] = "EhYKEkVBY3RTaG93VHlwZV9EYWlseRAFEiUKIUVBY3RTaG93VHlwZV9RdWVz";
			array[10] = "dGlvbm5haXJlQ29sbGVjdBAGEhwKGEVBY3RTaG93VHlwZV9TZXZlbkxvZ2lu";
			array[11] = "MhAHEh0KGUVBY3RTaG93VHlwZV9Ob25lQWN0aXZpdHkQCGIGcHJvdG8z";
			byte[] array2 = Convert.FromBase64String(string.Concat(array));
			FileDescriptor[] array3 = new FileDescriptor[0];
			System.Type[] array4 = new System.Type[2];
			array4[0] = typeof(EActType);
			array4[1] = typeof(EActShowType);
			descriptor = FileDescriptor.FromGeneratedCode((array2), (array3), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(array4, null, null)));
		}
	}
}
