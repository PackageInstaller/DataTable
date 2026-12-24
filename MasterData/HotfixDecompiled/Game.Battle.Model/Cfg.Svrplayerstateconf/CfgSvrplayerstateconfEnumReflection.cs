namespace Cfg.Svrplayerstateconf
{
	public static class CfgSvrplayerstateconfEnumReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgSvrplayerstateconfEnumReflection()
		{
			string[] array = new string[7];
			array[ExprUtility.Multiply((-1691519837), (0))] = "CiZjb25mL2NmZ19zdnJwbGF5ZXJzdGF0ZWNvbmZfZW51bS5wcm90bxIWY2Zn";
			array[1] = "LnN2cnBsYXllcnN0YXRlY29uZirLAQoKRVN0YXRlVHlwZRIVChFFU3RhdGVU";
			array[2] = "eXBlX05PUk1BTBAAEhgKFEVTdGF0ZVR5cGVfTUFUQ0hfUFZFEGUSGAoURVN0";
			array[3] = "YXRlVHlwZV9NQVRDSF9QVlAQZhIZChRFU3RhdGVUeXBlX0ZJR0hUX1BWRRDJ";
			array[ExprUtility.Add((2018297415), (-2018297411))] = "ARIZChRFU3RhdGVUeXBlX0ZJR0hUX1BWUBDKARIfChpFU3RhdGVUeXBlX2Zp";
			array[5] = "Z2h0X3B2cF90cmFpbhDLARIbChZFU3RhdGVUeXBlX09GRkxJTkVfUFZQEMwB";
			array[6] = "YgZwcm90bzM=";
			byte[] array2 = Convert.FromBase64String(string.Concat(array));
			FileDescriptor[] array3 = new FileDescriptor[0];
			System.Type[] array4 = new System.Type[1];
			array4[ExprUtility.Multiply((-1691519837), (0))] = typeof(EStateType);
			descriptor = FileDescriptor.FromGeneratedCode((array2), (array3), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(array4, null, null)));
		}
	}
}
