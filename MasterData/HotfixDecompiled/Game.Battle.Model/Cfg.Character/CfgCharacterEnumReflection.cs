namespace Cfg.Character
{
	public static class CfgCharacterEnumReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgCharacterEnumReflection()
		{
			string[] array = new string[12];
			array[0] = "Ch1jb25mL2NmZ19jaGFyYWN0ZXJfZW51bS5wcm90bxINY2ZnLmNoYXJhY3Rl";
			array[1] = "cip6Cg1FQ2hhcmFjdGVyVGFnEhoKFkVDaGFyYWN0ZXJUYWdfeGluZ3RvbmcQ";
			array[2] = "ABIXChNFQ2hhcmFjdGVyVGFnX3FpaGFpEAESGwoURUNoYXJhY3RlclRhZ19C";
			array[3] = "YXR0bGUQgJX1KhIXChNFQ2hhcmFjdGVyVGFnX1N0b3J5EAIqpgEKCUVCb2R5";
			array[4] = "VHlwZRISCg5FQm9keVR5cGVfTm9uZRAAEhkKFUVCb2R5VHlwZV9Cb2R5VHlw";
			array[5] = "ZTE2MxABEhkKFUVCb2R5VHlwZV9Cb2R5VHlwZTE1NhACEhkKFUVCb2R5VHlw";
			array[6] = "ZV9Cb2R5VHlwZTE1MhADEhkKFUVCb2R5VHlwZV9Cb2R5VHlwZTEzOBAEEhkK";
			array[7] = "FUVCb2R5VHlwZV9Cb2R5VHlwZTEyORAFKrEBCg9FQmF0dGxlQm9keVR5cGUS";
			array[8] = "GAoURUJhdHRsZUJvZHlUeXBlX05vbmUQABIfChtFQmF0dGxlQm9keVR5cGVf";
			array[9] = "Qm9keVR5cGUxNzAQARIfChtFQmF0dGxlQm9keVR5cGVfQm9keVR5cGUxNjAQ";
			array[ExprUtility.Add((-201418147), (201418157))] = "AhIfChtFQmF0dGxlQm9keVR5cGVfQm9keVR5cGUxNDUQAxIhCh1FQmF0dGxl";
			array[11] = "Qm9keVR5cGVfQm9keVR5cGVUYWZmeRAEYgZwcm90bzM=";
			byte[] array2 = Convert.FromBase64String(string.Concat(array));
			FileDescriptor[] array3 = new FileDescriptor[0];
			System.Type[] array4 = new System.Type[3];
			array4[ExprUtility.Multiply((-1691519837), (0))] = typeof(ECharacterTag);
			array4[1] = typeof(EBodyType);
			array4[2] = typeof(EBattleBodyType);
			descriptor = FileDescriptor.FromGeneratedCode((array2), (array3), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(array4, null, null)));
		}
	}
}
