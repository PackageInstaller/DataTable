namespace Cfg.Teamname
{
	public static class CfgTeamnameEnumReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgTeamnameEnumReflection()
		{
			string[] array = new string[10];
			array[0] = "Chxjb25mL2NmZ190ZWFtbmFtZV9lbnVtLnByb3RvEgxjZmcudGVhbW5hbWUq";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = "7AIKBlRlYW1JRBIPCgtUZWFtSURfTm9uZRAAEhkKFVRlYW1JRF9Gb3VyTGVh";
			array[2] = "ZkNsb3ZlchABEhQKEFRlYW1JRF9QeWdtYWxpb24QAhIQCgxUZWFtSURfWHVT";
			array[3] = "aGkQAxIRCg1UZWFtSURfQW50aGVtEAQSEAoMVGVhbUlEX0Nob2lyEAUSGAoU";
			array[4] = "VGVhbUlEX05hdHVyYWxGb3JjZXMQBhIUChBUZWFtSURfTm9ydGhXaW5kEAcS";
			array[5] = "EgoOVGVhbUlEX1RoZVBhc3QQCBIRCg1UZWFtSURfUmh5dGhtEAkSEQoNVGVh";
			array[6] = "bUlEX1JpZGRsZRAKEhEKDVRlYW1JRF9QdXJpdHkQCxISCg1UZWFtSURfTGFp";
			array[7] = "Q2FpEOcHEhgKE1RlYW1JRF9XZXN0ZXJuU3RhcnMQ6AcSEwoOVGVhbUlEX0Ns";
			array[8] = "b3ZlcnMQ6QcSFAoPVGVhbUlEX0Nsb3ZlcnMyEOoHEhMKDVRlYW1JRF9TaGFy";
			array[9] = "ZWQQn40GYgZwcm90bzM=";
			byte[] array2 = Convert.FromBase64String(string.Concat(array));
			FileDescriptor[] array3 = new FileDescriptor[0];
			System.Type[] array4 = new System.Type[1];
			array4[0] = typeof(TeamID);
			descriptor = FileDescriptor.FromGeneratedCode((array2), (array3), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(array4, null, null)));
		}
	}
}
