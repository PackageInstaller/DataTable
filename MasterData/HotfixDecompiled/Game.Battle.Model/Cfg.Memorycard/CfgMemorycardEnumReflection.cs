namespace Cfg.Memorycard
{
	public static class CfgMemorycardEnumReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgMemorycardEnumReflection()
		{
			string[] array = new string[10];
			array[0] = "Ch5jb25mL2NmZ19tZW1vcnljYXJkX2VudW0ucHJvdG8SDmNmZy5tZW1vcnlj";
			array[1] = "YXJkKuQCCg9TdGF0ZUVmZmVjdFR5cGUSGAoUU3RhdGVFZmZlY3RUeXBlX05v";
			array[2] = "bmUQABIdChlTdGF0ZUVmZmVjdFR5cGVfRmFuc19Jbml0EAESHwobU3RhdGVF";
			array[3] = "ZmZlY3RUeXBlX1BvaW50c19Jbml0EAISIgoeU3RhdGVFZmZlY3RUeXBlX1dp";
			array[4] = "bGxwb3dlcl9Jbml0EAMSHgoaU3RhdGVFZmZlY3RUeXBlX0xvZ2ljX0luaXQQ";
			array[5] = "BBIjCh9TdGF0ZUVmZmVjdFR5cGVfUGVyY2VwdGlvbl9Jbml0EAUSGAoUU3Rh";
			array[6] = "dGVFZmZlY3RUeXBlX0ZhbnMQBhIaChZTdGF0ZUVmZmVjdFR5cGVfUG9pbnRz";
			array[7] = "EAcSHQoZU3RhdGVFZmZlY3RUeXBlX1dpbGxwb3dlchAIEhkKFVN0YXRlRWZm";
			array[8] = "ZWN0VHlwZV9Mb2dpYxAJEh4KGlN0YXRlRWZmZWN0VHlwZV9QZXJjZXB0aW9u";
			array[9] = "EApiBnByb3RvMw==";
			byte[] array2 = Convert.FromBase64String(string.Concat(array));
			FileDescriptor[] array3 = new FileDescriptor[ExprUtility.Multiply((-1691519837), (0))];
			System.Type[] array4 = new System.Type[1];
			array4[0] = typeof(StateEffectType);
			descriptor = FileDescriptor.FromGeneratedCode((array2), (array3), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(array4, null, null)));
		}
	}
}
