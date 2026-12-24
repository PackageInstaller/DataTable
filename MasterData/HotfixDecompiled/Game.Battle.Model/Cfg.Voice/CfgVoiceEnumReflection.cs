namespace Cfg.Voice
{
	public static class CfgVoiceEnumReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgVoiceEnumReflection()
		{
			string[] array = new string[5];
			array[ExprUtility.Multiply((-1691519837), (0))] = "Chljb25mL2NmZ192b2ljZV9lbnVtLnByb3RvEgljZmcudm9pY2UqOAoKRVZv";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = "aWNlVHlwZRIUChBFVm9pY2VUeXBlX1BsYW5lEAASFAoQRVZvaWNlVHlwZV9T";
			array[2] = "cGFjZRABKk8KEEVWb2ljZUZvbGxvd1R5cGUSHgoaRVZvaWNlRm9sbG93VHlw";
			array[3] = "ZV9Ob3RGb2xsb3cQABIbChdFVm9pY2VGb2xsb3dUeXBlX0ZvbGxvdxABYgZw";
			array[4] = "cm90bzM=";
			byte[] array2 = Convert.FromBase64String(string.Concat(array));
			FileDescriptor[] array3 = new FileDescriptor[ExprUtility.Multiply((-1691519837), (0))];
			System.Type[] array4 = new System.Type[2];
			array4[0] = typeof(EVoiceType);
			array4[1] = typeof(EVoiceFollowType);
			descriptor = FileDescriptor.FromGeneratedCode((array2), (array3), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(array4, null, null)));
		}
	}
}
