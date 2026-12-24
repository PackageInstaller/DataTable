namespace Cfg.Commoneffect
{
	public static class CfgCommoneffectEnumReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgCommoneffectEnumReflection()
		{
			string[] array = new string[5];
			array[ExprUtility.Multiply((-1691519837), (0))] = "CiBjb25mL2NmZ19jb21tb25lZmZlY3RfZW51bS5wcm90bxIQY2ZnLmNvbW1v";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = "bmVmZmVjdCp6CgtFRWZmZWN0VHlwZRIhCh1FRWZmZWN0VHlwZV9FTVBUWV9Q";
			array[2] = "TEFDRUhPTERFUhAAEhYKEkVFZmZlY3RUeXBlX0FjdGl2ZRABEhcKE0VFZmZl";
			array[3] = "Y3RUeXBlX1Bhc3NpdmUQAhIXChNFRWZmZWN0VHlwZV9PbmVTaG90EANiBnBy";
			array[4] = "b3RvMw==";
			byte[] array2 = Convert.FromBase64String(string.Concat(array));
			FileDescriptor[] array3 = new FileDescriptor[0];
			System.Type[] array4 = new System.Type[1];
			array4[ExprUtility.Multiply((-1691519837), (0))] = typeof(EEffectType);
			descriptor = FileDescriptor.FromGeneratedCode((array2), (array3), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(array4, null, null)));
		}
	}
}
