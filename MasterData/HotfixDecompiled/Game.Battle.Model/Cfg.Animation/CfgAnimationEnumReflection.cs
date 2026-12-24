namespace Cfg.Animation
{
	public static class CfgAnimationEnumReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgAnimationEnumReflection()
		{
			string[] array = new string[18];
			array[0] = "Ch1jb25mL2NmZ19hbmltYXRpb25fZW51bS5wcm90bxINY2ZnLmFuaW1hdGlv";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = "birMBAoIRUFuaW1UYWcSEQoNRUFuaW1UYWdfTm9uZRAAEhUKD0VBbmltVGFn";
			array[2] = "X1NfSWRsZRDwqisSFQoPRUFuaW1UYWdfU19Nb3ZlEPGqKxIXChFFQW5pbVRh";
			array[3] = "Z19TX0F0dGF0axDyqisSFQoPRUFuaW1UYWdfU19KdW1wEPOqKxIWChBFQW5p";
			array[4] = "bVRhZ19TX1NraWxsEPSqKxIVCg9FQW5pbVRhZ19TX0h1cnQQ9aorEhYKEEVB";
			array[5] = "bmltVGFnX1NfRG9kZ2UQ9qorEhcKEUVBbmltVGFnX1NfUGluZGFvEPeqKxIW";
			array[6] = "ChBFQW5pbVRhZ19QX1Bvc2UxEIH5KxIWChBFQW5pbVRhZ19QX1Bvc2UyEIL5";
			array[7] = "KxIaChRFQW5pbVRhZ19QX1hUX0xTdGFydBCD+SsSGQoTRUFuaW1UYWdfUF9Y";
			array[8] = "VF9MTG9vcBCE+SsSGgoURUFuaW1UYWdfUF9YVF9SU3RhcnQQhfkrEhkKE0VB";
			array[9] = "bmltVGFnX1BfWFRfUkxvb3AQhvkrEhYKEEVBbmltVGFnX1BfTEZEX1MQh/kr";
			array[10] = "EhYKEEVBbmltVGFnX1BfTEZEX0wQiPkrEhYKEEVBbmltVGFnX1BfTEZVX1MQ";
			array[11] = "ifkrEhYKEEVBbmltVGFnX1BfTEZVX0wQivkrEhUKD0VBbmltVGFnX1BfUkJf";
			array[ExprUtility.Xor((-2121671537), (-2121671549))] = "UxCL+SsSFQoPRUFuaW1UYWdfUF9SQl9MEIz5KxIVCg9FQW5pbVRhZ19QX0xC";
			array[13] = "X1MQjfkrEhUKD0VBbmltVGFnX1BfTEJfTBCO+SsSFQoPRUFuaW1UYWdfU19M";
			array[14] = "b29wEI/5Kyp7CgxFQW5pbVRhZ1R5cGUSIgoeRUFuaW1UYWdUeXBlX0VNUFRZ";
			array[0x7FE0CA88 ^ 2145438343] = "X1BMQUNFSE9MREVSEAASGAoTRUFuaW1UYWdUeXBlX1RhZ01vZBCQThIWChJF";
			array[16] = "QW5pbVRhZ1R5cGVfU3RhdGUQRxIVChFFQW5pbVRhZ1R5cGVfUG9zZRBIYgZw";
			array[17] = "cm90bzM=";
			byte[] array2 = Convert.FromBase64String(string.Concat(array));
			FileDescriptor[] array3 = new FileDescriptor[0];
			System.Type[] array4 = new System.Type[2];
			array4[ExprUtility.Multiply((-1691519837), (0))] = typeof(EAnimTag);
			array4[1] = typeof(EAnimTagType);
			descriptor = FileDescriptor.FromGeneratedCode((array2), (array3), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(array4, null, null)));
		}
	}
}
