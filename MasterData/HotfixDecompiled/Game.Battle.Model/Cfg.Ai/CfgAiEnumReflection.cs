namespace Cfg.Ai
{
	public static class CfgAiEnumReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgAiEnumReflection()
		{
			string[] array = new string[21];
			array[0] = "ChZjb25mL2NmZ19haV9lbnVtLnByb3RvEgZjZmcuYWkq+wYKDkVCZWhhdmlv";
			array[1] = "dXJUeXBlEhcKE0VCZWhhdmlvdXJUeXBlX05vbmUQABIXChNFQmVoYXZpb3Vy";
			array[2] = "VHlwZV9QaWNrEAESHgoaRUJlaGF2aW91clR5cGVfQ3V0RG93blRyZWUQAhIj";
			array[3] = "Ch9FQmVoYXZpb3VyVHlwZV9FbmNvdXJhZ2VDb2xsZWN0EAMSFwoTRUJlaGF2";
			array[ExprUtility.Add((2018297415), (-2018297411))] = "aW91clR5cGVfRmFybRAEEiAKHEVCZWhhdmlvdXJUeXBlX0VuY291cmFnZUZh";
			array[5] = "cm0QBRIWChJFQmVoYXZpb3VyVHlwZV9FYXQQBhIZChVFQmVoYXZpb3VyVHlw";
			array[6] = "ZV9DYXN1YWwQBxIYChRFQmVoYXZpb3VyVHlwZV9DbGVhbhAIEhsKF0VCZWhh";
			array[7] = "dmlvdXJUeXBlX1BsYXlHYW1lEAkSFwoTRUJlaGF2aW91clR5cGVfU2luZxAK";
			array[8] = "EhcKE0VCZWhhdmlvdXJUeXBlX0RyYXcQCxIfChtFQmVoYXZpb3VyVHlwZV9X";
			array[9] = "YW5kZXJSYW5kb20QDBIiCh5FQmVoYXZpb3VyVHlwZV9XYW5kZXJBbG9uZ1Bh";
			array[ExprUtility.Add((-201418147), (201418157))] = "dGgQDRIZChVFQmVoYXZpb3VyVHlwZV9Gb2xsb3cQDhIWChJFQmVoYXZpb3Vy";
			array[11] = "VHlwZV9GaXgQDxIZChVFQmVoYXZpb3VyVHlwZV9Eb1dvcmsQEBInCiNFQmVo";
			array[ExprUtility.Xor((-2121671537), (-2121671549))] = "YXZpb3VyVHlwZV9fREVQUkVDQVRFRF9DaGVtaWNhbBAREiMKH0VCZWhhdmlv";
			array[13] = "dXJUeXBlX19ERVBSRUNBVEVEX0Nvb2sQEhIqCiZFQmVoYXZpb3VyVHlwZV9f";
			array[14] = "REVQUkVDQVRFRF9FbmdpbmVlcmluZxATEhsKF0VCZWhhdmlvdXJUeXBlX0J1";
			array[0x7FE0CA88 ^ 2145438343] = "aWxkaW5nEBQSGAoURUJlaGF2aW91clR5cGVfRGFuY2UQFRIaChZFQmVoYXZp";
			array[16] = "b3VyVHlwZV9NZWRpY2FsEBYSHAoYRUJlaGF2aW91clR5cGVfSHVzYmFuZHJ5";
			array[17] = "EBcSFwoTRUJlaGF2aW91clR5cGVfSHVydBAYEhcKE0VCZWhhdmlvdXJUeXBl";
			array[18] = "X1Jlc3QQGRIYChRFQmVoYXZpb3VyVHlwZV9UcmljaxAaEhoKFkVCZWhhdmlv";
			array[19] = "dXJUeXBlX1RyaWNrZWQQGxIbChdFQmVoYXZpb3VyVHlwZV9TbGFja09mZhAc";
			array[20] = "EhgKFEVCZWhhdmlvdXJUeXBlX1NsZWVwEB1iBnByb3RvMw==";
			byte[] array2 = Convert.FromBase64String(string.Concat(array));
			FileDescriptor[] array3 = new FileDescriptor[0];
			System.Type[] array4 = new System.Type[1];
			array4[0] = typeof(EBehaviourType);
			descriptor = FileDescriptor.FromGeneratedCode((array2), (array3), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(array4, null, null)));
		}
	}
}
