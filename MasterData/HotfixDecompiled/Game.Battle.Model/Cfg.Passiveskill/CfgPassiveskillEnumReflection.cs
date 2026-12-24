namespace Cfg.Passiveskill
{
	public static class CfgPassiveskillEnumReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgPassiveskillEnumReflection()
		{
			string[] array = new string[6];
			array[ExprUtility.Multiply((-1691519837), (0))] = "CiBjb25mL2NmZ19wYXNzaXZlc2tpbGxfZW51bS5wcm90bxIQY2ZnLnBhc3Np";
			array[1] = "dmVza2lsbCqmAQoNU2tpbGxJY29uVHlwZRIXChNTa2lsbEljb25UeXBlX1Nt";
			array[2] = "YWxsEAASFwoTU2tpbGxJY29uVHlwZV9XaGl0ZRABEhcKE1NraWxsSWNvblR5";
			array[3] = "cGVfR3JlZW4QAhIWChJTa2lsbEljb25UeXBlX0JsdWUQAxIYChRTa2lsbElj";
			array[4] = "b25UeXBlX1B1cnBsZRAEEhgKFFNraWxsSWNvblR5cGVfT3JhbmdlEAViBnBy";
			array[5] = "b3RvMw==";
			byte[] array2 = Convert.FromBase64String(string.Concat(array));
			FileDescriptor[] array3 = new FileDescriptor[0];
			System.Type[] array4 = new System.Type[ExprUtility.Xor((-2097817526), (-2097817525))];
			array4[0] = typeof(SkillIconType);
			descriptor = FileDescriptor.FromGeneratedCode((array2), (array3), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(array4, null, null)));
		}
	}
}
