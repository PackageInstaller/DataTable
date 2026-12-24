namespace Cfg.Voicebattle
{
	public static class CfgVoicebattleEnumReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgVoicebattleEnumReflection()
		{
			string[] array = new string[5];
			array[0] = "Ch9jb25mL2NmZ192b2ljZWJhdHRsZV9lbnVtLnByb3RvEg9jZmcudm9pY2Vi";
			array[1] = "YXR0bGUqOAoKRVNvdW5kVHlwZRITCg9FU291bmRUeXBlX1R3b0QQABIVChFF";
			array[2] = "U291bmRUeXBlX1RocmVlRBABKk8KEEVTb3VuZEZvbGxvd1R5cGUSHgoaRVNv";
			array[3] = "dW5kRm9sbG93VHlwZV9Ob3RGb2xsb3cQABIbChdFU291bmRGb2xsb3dUeXBl";
			array[4] = "X0ZvbGxvdxABYgZwcm90bzM=";
			byte[] array2 = Convert.FromBase64String(string.Concat(array));
			FileDescriptor[] array3 = new FileDescriptor[ExprUtility.Multiply((-1691519837), (0))];
			System.Type[] array4 = new System.Type[2];
			array4[0] = typeof(ESoundType);
			array4[ExprUtility.Xor((-2097817526), (-2097817525))] = typeof(ESoundFollowType);
			descriptor = FileDescriptor.FromGeneratedCode((array2), (array3), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(array4, null, null)));
		}
	}
}
