namespace Cfg.Vtuberchallenge
{
	public static class CfgVtuberchallengeEnumReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgVtuberchallengeEnumReflection()
		{
			byte[] array = Convert.FromBase64String("CiNjb25mL2NmZ192dHViZXJjaGFsbGVuZ2VfZW51bS5wcm90bxITY2ZnLnZ0" + "dWJlcmNoYWxsZW5nZSpLChBFbGx1c3RyYXRpb25UeXBlEhsKF0VsbHVzdHJh" + "dGlvblR5cGVfTm9ybWFsEAASGgoWRWxsdXN0cmF0aW9uVHlwZV9WdHlwZRAB" + "YgZwcm90bzM=");
			FileDescriptor[] array2 = new FileDescriptor[0];
			System.Type[] array3 = new System.Type[ExprUtility.Xor((-2097817526), (-2097817525))];
			array3[0] = typeof(EllustrationType);
			descriptor = FileDescriptor.FromGeneratedCode((array), (array2), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(array3, null, null)));
		}
	}
}
