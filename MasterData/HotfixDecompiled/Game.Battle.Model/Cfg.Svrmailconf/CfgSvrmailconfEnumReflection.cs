namespace Cfg.Svrmailconf
{
	public static class CfgSvrmailconfEnumReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgSvrmailconfEnumReflection()
		{
			string[] array = new string[5];
			array[ExprUtility.Multiply((-1691519837), (0))] = "Ch9jb25mL2NmZ19zdnJtYWlsY29uZl9lbnVtLnByb3RvEg9jZmcuc3ZybWFp";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = "bGNvbmYqhwEKDEVNYWlsU3JjVHlwZRIYChRFTWFpbFNyY1R5cGVfSW52YWxp";
			array[2] = "ZBAAEhcKE0VNYWlsU3JjVHlwZV9TeXN0ZW0QARIUChBFTWFpbFNyY1R5cGVf";
			array[3] = "QmFuEAISFQoRRU1haWxTcmNUeXBlX0lESVAQAxIXChNFTWFpbFNyY1R5cGVf";
			array[4] = "VnR1YmVyEARiBnByb3RvMw==";
			byte[] array2 = Convert.FromBase64String(string.Concat(array));
			FileDescriptor[] array3 = new FileDescriptor[0];
			System.Type[] array4 = new System.Type[ExprUtility.Xor((-2097817526), (-2097817525))];
			array4[ExprUtility.Multiply((-1691519837), (0))] = typeof(EMailSrcType);
			descriptor = FileDescriptor.FromGeneratedCode((array2), (array3), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(array4, null, null)));
		}
	}
}
