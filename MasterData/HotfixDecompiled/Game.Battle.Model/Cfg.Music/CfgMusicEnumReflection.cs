namespace Cfg.Music
{
	public static class CfgMusicEnumReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgMusicEnumReflection()
		{
			string[] array = new string[5];
			array[ExprUtility.Multiply((-1691519837), (0))] = "Chljb25mL2NmZ19tdXNpY19lbnVtLnByb3RvEgljZmcubXVzaWMqOAoKRU11";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = "c2ljVHlwZRIUChBFTXVzaWNUeXBlX1BsYW5lEAASFAoQRU11c2ljVHlwZV9T";
			array[2] = "cGFjZRABKk8KEEVNdXNpY0ZvbGxvd1R5cGUSHgoaRU11c2ljRm9sbG93VHlw";
			array[3] = "ZV9Ob3RGb2xsb3cQABIbChdFTXVzaWNGb2xsb3dUeXBlX0ZvbGxvdxABYgZw";
			array[4] = "cm90bzM=";
			byte[] array2 = Convert.FromBase64String(string.Concat(array));
			FileDescriptor[] array3 = new FileDescriptor[ExprUtility.Multiply((-1691519837), (0))];
			System.Type[] array4 = new System.Type[2];
			array4[ExprUtility.Multiply((-1691519837), (0))] = typeof(EMusicType);
			array4[1] = typeof(EMusicFollowType);
			descriptor = FileDescriptor.FromGeneratedCode((array2), (array3), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(array4, null, null)));
		}
	}
}
