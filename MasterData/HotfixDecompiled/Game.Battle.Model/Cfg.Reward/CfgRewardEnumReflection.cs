namespace Cfg.Reward
{
	public static class CfgRewardEnumReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgRewardEnumReflection()
		{
			string[] array = new string[7];
			array[ExprUtility.Multiply((-1691519837), (0))] = "Chpjb25mL2NmZ19yZXdhcmRfZW51bS5wcm90bxIKY2ZnLnJld2FyZCqaAQoL";
			array[1] = "RVJhbmRvbVR5cGUSIQodRVJhbmRvbVR5cGVfRU1QVFlfUExBQ0VIT0xERVIQ";
			array[2] = "ABIUChBFUmFuZG9tVHlwZV9TV09SEAESEwoPRVJhbmRvbVR5cGVfU1dSEAIS";
			array[3] = "EgoORVJhbmRvbVR5cGVfSVIQAxISCg5FUmFuZG9tVHlwZV9OUhAEEhUKEUVS";
			array[4] = "YW5kb21UeXBlX0VTV09SEGQqVwoJRUl0ZW1UeXBlEh8KG0VJdGVtVHlwZV9F";
			array[5] = "TVBUWV9QTEFDRUhPTERFUhAAEhIKDkVJdGVtVHlwZV9JVEVNEGUSFQoQRUl0";
			array[6] = "ZW1UeXBlX1JFV0FSRBDnB2IGcHJvdG8z";
			byte[] array2 = Convert.FromBase64String(string.Concat(array));
			FileDescriptor[] array3 = new FileDescriptor[0];
			System.Type[] array4 = new System.Type[2];
			array4[0] = typeof(ERandomType);
			array4[1] = typeof(EItemType);
			descriptor = FileDescriptor.FromGeneratedCode((array2), (array3), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(array4, null, null)));
		}
	}
}
