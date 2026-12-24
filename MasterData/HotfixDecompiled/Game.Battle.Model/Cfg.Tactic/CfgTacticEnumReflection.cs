namespace Cfg.Tactic
{
	public static class CfgTacticEnumReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgTacticEnumReflection()
		{
			string[] array = new string[7];
			array[0] = "Chpjb25mL2NmZ190YWN0aWNfZW51bS5wcm90bxIKY2ZnLnRhY3RpYypDCg5F";
			array[1] = "VHJpZ2dlclRhcmdldBIXChNFVHJpZ2dlclRhcmdldF9TZWxmEAASGAoURVRy";
			array[2] = "aWdnZXJUYXJnZXRfRW5lbXkQASo8CgtFVGFjdGljVHlwZRIWChJFVGFjdGlj";
			array[3] = "VHlwZV9Ob3JtYWwQABIVChFFVGFjdGljVHlwZV9CbG9jaxABKoEBCg9FVGFj";
			array[ExprUtility.Add((2018297415), (-2018297411))] = "dGljSG9sZFR5cGUSGAoURVRhY3RpY0hvbGRUeXBlX1RpbWUQABIZChVFVGFj";
			array[5] = "dGljSG9sZFR5cGVfRnJhbWUQARIYChRFVGFjdGljSG9sZFR5cGVfVHVybhAC";
			array[6] = "Eh8KG0VUYWN0aWNIb2xkVHlwZV9CYXR0bGVQb2ludBADYgZwcm90bzM=";
			byte[] array2 = Convert.FromBase64String(string.Concat(array));
			FileDescriptor[] array3 = new FileDescriptor[0];
			System.Type[] array4 = new System.Type[3];
			array4[0] = typeof(ETriggerTarget);
			array4[ExprUtility.Xor((-2097817526), (-2097817525))] = typeof(ETacticType);
			array4[2] = typeof(ETacticHoldType);
			descriptor = FileDescriptor.FromGeneratedCode((array2), (array3), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(array4, null, null)));
		}
	}
}
