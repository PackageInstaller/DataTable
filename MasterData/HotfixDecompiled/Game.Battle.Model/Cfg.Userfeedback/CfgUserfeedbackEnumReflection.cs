namespace Cfg.Userfeedback
{
	public static class CfgUserfeedbackEnumReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgUserfeedbackEnumReflection()
		{
			byte[] array = Convert.FromBase64String("CiBjb25mL2NmZ191c2VyZmVlZGJhY2tfZW51bS5wcm90bxIQY2ZnLnVzZXJm" + "ZWVkYmFjayp1CgRUeXBlEg0KCVR5cGVfTm9uZRAAEhQKEFR5cGVfQkxPQ0tJ" + "TkdCVUcQARIUChBUeXBlX0dBTUVQTEFZQlVHEAISGQoVVHlwZV9QRVJGT1JN" + "QU5DRUlTU1VFEAMSFwoTVHlwZV9BRFZJQ0VGRUVEQkFDSxAEYgZwcm90bzM=");
			FileDescriptor[] array2 = new FileDescriptor[ExprUtility.Multiply((-1691519837), (0))];
			System.Type[] array3 = new System.Type[1];
			array3[0] = typeof(Type);
			descriptor = FileDescriptor.FromGeneratedCode((array), (array2), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(array3, null, null)));
		}
	}
}
