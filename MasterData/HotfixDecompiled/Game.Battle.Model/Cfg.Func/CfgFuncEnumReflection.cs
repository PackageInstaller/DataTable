namespace Cfg.Func
{
	public static class CfgFuncEnumReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgFuncEnumReflection()
		{
			string[] array = new string[8];
			array[ExprUtility.Multiply((-1691519837), (0))] = "Chhjb25mL2NmZ19mdW5jX2VudW0ucHJvdG8SCGNmZy5mdW5jKpYCCgdFRnVu";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = "Y0lkEhAKDEVGdW5jSWRfTm9uZRAAEhEKDEVGdW5jSWRfTW9vZBDoBxIXChJF";
			array[2] = "RnVuY0lkX1NhdHVyYXRpb24Q6QcSGAoTRUZ1bmNJZF9DbGVhbmxpbmVzcxDq";
			array[3] = "BxIaChVFRnVuY0lkX0VudGVydGFpbm1lbnQQ6wcSEgoNRUZ1bmNJZF9Qb3dl";
			array[4] = "chDsBxIRCgxFRnVuY0lkX05wYzgQ7QcSFQoQRUZ1bmNJZF9Xb3JsZE1hcBDR";
			array[5] = "DxITCg5FRnVuY0lkX0RhbmdlchDSDxIUCg9FRnVuY0lkX1NoaXBBY2MQ0w8S";
			array[6] = "FwoSRUZ1bmNJZF9Jc2xhbmRGdWVsENQPEhUKEEVGdW5jSWRfVGVjaHRyZWUQ";
			array[7] = "1Q9iBnByb3RvMw==";
			byte[] array2 = Convert.FromBase64String(string.Concat(array));
			FileDescriptor[] array3 = new FileDescriptor[0];
			System.Type[] array4 = new System.Type[1];
			array4[ExprUtility.Multiply((-1691519837), (0))] = typeof(EFuncId);
			descriptor = FileDescriptor.FromGeneratedCode((array2), (array3), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(array4, null, null)));
		}
	}
}
