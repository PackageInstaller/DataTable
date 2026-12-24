namespace Cfg.Taskconf
{
	public static class CfgTaskconfEnumReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgTaskconfEnumReflection()
		{
			string[] array = new string[10];
			array[ExprUtility.Multiply((-1691519837), (0))] = "Chxjb25mL2NmZ190YXNrY29uZl9lbnVtLnByb3RvEgxjZmcudGFza2NvbmYq";
			array[1] = "fQoJRVRhc2tUeXBlEhIKDkVUYXNrVHlwZV9NYWluEAASEwoPRVRhc2tUeXBl";
			array[2] = "X0RhaWx5EAESGQoVRVRhc2tUeXBlX0FjaGlldmVtZW50EAISFAoQRVRhc2tU";
			array[3] = "eXBlX1NlYXNvbhADEhYKEkVUYXNrVHlwZV9BY3Rpdml0eRAEKkkKCVJlc2V0";
			array[4] = "VHlwZRIQCgxSZXNldFR5cGVfTm8QABISCg5SZXNldFR5cGVfVGltZRABEhYK";
			array[5] = "ElJlc2V0VHlwZV9Db21wbGV0ZRACKjMKCkF1dG9SZXdhcmQSEQoNQXV0b1Jl";
			array[6] = "d2FyZF9ObxAAEhIKDkF1dG9SZXdhcmRfWWVzEAEqagoXQ2xpZW50QWN0aW9u";
			array[7] = "VHJpZ2dlclR5cGUSJwojQ2xpZW50QWN0aW9uVHJpZ2dlclR5cGVfSW1tZWRp";
			array[8] = "YXRlbHkQABImCiJDbGllbnRBY3Rpb25UcmlnZ2VyVHlwZV9FbnRlckxvYmJ5";
			array[9] = "EAFiBnByb3RvMw==";
			byte[] array2 = Convert.FromBase64String(string.Concat(array));
			FileDescriptor[] array3 = new FileDescriptor[ExprUtility.Multiply((-1691519837), (0))];
			System.Type[] array4 = new System.Type[ExprUtility.Add((2018297415), (-2018297411))];
			array4[ExprUtility.Multiply((-1691519837), (0))] = typeof(ETaskType);
			array4[1] = typeof(ResetType);
			array4[2] = typeof(AutoReward);
			array4[3] = typeof(ClientActionTriggerType);
			descriptor = FileDescriptor.FromGeneratedCode((array2), (array3), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(array4, null, null)));
		}
	}
}
