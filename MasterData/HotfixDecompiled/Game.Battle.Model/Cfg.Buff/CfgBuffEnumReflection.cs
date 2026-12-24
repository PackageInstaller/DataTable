namespace Cfg.Buff
{
	public static class CfgBuffEnumReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgBuffEnumReflection()
		{
			string[] array = new string[16];
			array[0] = "Chhjb25mL2NmZ19idWZmX2VudW0ucHJvdG8SCGNmZy5idWZmKnQKDUVCdWZm";
			array[1] = "Vmlld1R5cGUSGAoURUJ1ZmZWaWV3VHlwZV9Ob3JtYWwQABIVChFFQnVmZlZp";
			array[2] = "ZXdUeXBlX051bRABEhkKFUVCdWZmVmlld1R5cGVfUGVyY2VudBACEhcKE0VC";
			array[3] = "dWZmVmlld1R5cGVfVG9rZW4QAypOCg9FQnVmZkVmZmVjdFR5cGUSGwoXRUJ1";
			array[4] = "ZmZFZmZlY3RUeXBlX0FkZEJ1ZmYQABIeChpFQnVmZkVmZmVjdFR5cGVfUmVt";
			array[5] = "b3ZlQnVmZhABKm8KEEVCdWZmVHJpZ2dlclR5cGUSHgoaRUJ1ZmZUcmlnZ2Vy";
			array[6] = "VHlwZV9CdWZmQmVnaW4QABIcChhFQnVmZlRyaWdnZXJUeXBlX0J1ZmZFbmQQ";
			array[7] = "ARIdChlFQnVmZlRyaWdnZXJUeXBlX0J1ZmZUaWNrEAIqpgEKEEVCdWZmRGlz";
			array[8] = "cGxheVR5cGUSGAoURUJ1ZmZEaXNwbGF5VHlwZV9NaXgQABIZChVFQnVmZkRp";
			array[9] = "c3BsYXlUeXBlX0J1ZmYQARIbChdFQnVmZkRpc3BsYXlUeXBlX0RlYnVmZhAC";
			array[10] = "EhsKF0VCdWZmRGlzcGxheVR5cGVfSGlkZGVuEAMSIwofRUJ1ZmZEaXNwbGF5";
			array[ExprUtility.Multiply((-1698596379), (-1555418321))] = "VHlwZV9DaGFyYWN0ZXJTdGF0ZRAEKlQKCUVCdWZmVHlwZRISCg5FQnVmZlR5";
			array[ExprUtility.Xor((-2121671537), (-2121671549))] = "cGVfTm9uZRAAEhUKEUVCdWZmVHlwZV9EZWZhdWx0EAESHAoYRUJ1ZmZUeXBl";
			array[13] = "X0NoYXJhY3RlclN0YXRlEAIqVwoLRU9wQXR0clR5cGUSFQoRRU9wQXR0clR5";
			array[14] = "cGVfT3BBZGQQABIaChZFT3BBdHRyVHlwZV9PcE11bHRpcGx5EAESFQoRRU9w";
			array[0x7FE0CA88 ^ 2145438343] = "QXR0clR5cGVfT3BTZXQQAmIGcHJvdG8z";
			byte[] array2 = Convert.FromBase64String(string.Concat(array));
			FileDescriptor[] array3 = new FileDescriptor[ExprUtility.Multiply((-1691519837), (0))];
			System.Type[] array4 = new System.Type[6];
			array4[0] = typeof(EBuffViewType);
			array4[1] = typeof(EBuffEffectType);
			array4[2] = typeof(EBuffTriggerType);
			array4[3] = typeof(EBuffDisplayType);
			array4[ExprUtility.Add((2018297415), (-2018297411))] = typeof(EBuffType);
			array4[5] = typeof(EOpAttrType);
			descriptor = FileDescriptor.FromGeneratedCode((array2), (array3), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(array4, null, null)));
		}
	}
}
