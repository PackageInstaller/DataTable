namespace Cfg.Style
{
	public static class CfgStyleEnumReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgStyleEnumReflection()
		{
			string[] array = new string[6];
			array[0] = "Chljb25mL2NmZ19zdHlsZV9lbnVtLnByb3RvEgljZmcuc3R5bGUqSAoJRVN0";
			array[1] = "eWxlVGFnEhIKDkVTdHlsZVRhZ19UYW5rEAASEQoNRVN0eWxlVGFnX0RQUxAB";
			array[2] = "EhQKEEVTdHlsZVRhZ19IZWFsZXIQAiqBAQoQRVN0eWxlQ2hhbmdlVHlwZRIY";
			array[3] = "ChRFU3R5bGVDaGFuZ2VUeXBlX05hbhAAEhsKF0VTdHlsZUNoYW5nZVR5cGVf";
			array[4] = "Q2hhbmdlEAESHAoYRVN0eWxlQ2hhbmdlVHlwZV9TdXBwb3J0EAISGAoURVN0";
			array[5] = "eWxlQ2hhbmdlVHlwZV9EZWYQBGIGcHJvdG8z";
			byte[] array2 = Convert.FromBase64String(string.Concat(array));
			FileDescriptor[] array3 = new FileDescriptor[0];
			System.Type[] array4 = new System.Type[2];
			array4[ExprUtility.Multiply((-1691519837), (0))] = typeof(EStyleTag);
			array4[ExprUtility.Xor((-2097817526), (-2097817525))] = typeof(EStyleChangeType);
			descriptor = FileDescriptor.FromGeneratedCode((array2), (array3), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(array4, null, null)));
		}
	}
}
