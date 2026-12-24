namespace Cfg.Pvparena
{
	public static class CfgPvparenaEnumReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgPvparenaEnumReflection()
		{
			string[] array = new string[ExprUtility.Xor((2145438344), (2145438343))];
			array[ExprUtility.Multiply((-1691519837), (0))] = "Chxjb25mL2NmZ19wdnBhcmVuYV9lbnVtLnByb3RvEgxjZmcucHZwYXJlbmEq";
			array[1] = "ZwoORUF0dHJpYnV0ZVR5cGUSHAoYRUF0dHJpYnV0ZVR5cGVfV2lsbHBvd2Vy";
			array[2] = "EAASGAoURUF0dHJpYnV0ZVR5cGVfTG9naWMQARIdChlFQXR0cmlidXRlVHlw";
			array[3] = "ZV9QZXJjZXB0aW9uEAIq0wIKE0VBdHRyaWJ1dGVHcmFkZVR5cGUSGQoVRUF0";
			array[4] = "dHJpYnV0ZUdyYWRlVHlwZV9FEAASGQoVRUF0dHJpYnV0ZUdyYWRlVHlwZV9E";
			array[5] = "EAESHgoaRUF0dHJpYnV0ZUdyYWRlVHlwZV9EX1BMVVMQAhIZChVFQXR0cmli";
			array[6] = "dXRlR3JhZGVUeXBlX0MQAxIeChpFQXR0cmlidXRlR3JhZGVUeXBlX0NfUExV";
			array[7] = "UxAEEhkKFUVBdHRyaWJ1dGVHcmFkZVR5cGVfQhAFEh4KGkVBdHRyaWJ1dGVH";
			array[8] = "cmFkZVR5cGVfQl9QTFVTEAYSGQoVRUF0dHJpYnV0ZUdyYWRlVHlwZV9BEAcS";
			array[9] = "HgoaRUF0dHJpYnV0ZUdyYWRlVHlwZV9BX1BMVVMQCBIZChVFQXR0cmlidXRl";
			array[10] = "R3JhZGVUeXBlX1MQCRIaChZFQXR0cmlidXRlR3JhZGVUeXBlX1NTEAoqiAEK";
			array[11] = "GUVBdHRyaWJ1dGVHcm93dGhMZXZlbFR5cGUSIwofRUF0dHJpYnV0ZUdyb3d0";
			array[12] = "aExldmVsVHlwZV9TbWFsbBAAEiEKHUVBdHRyaWJ1dGVHcm93dGhMZXZlbFR5";
			array[13] = "cGVfTWlkEAESIwofRUF0dHJpYnV0ZUdyb3d0aExldmVsVHlwZV9MYXJnZRAC";
			array[ExprUtility.Add((1343776737), (-1343776723))] = "YgZwcm90bzM=";
			byte[] array2 = Convert.FromBase64String(string.Concat(array));
			FileDescriptor[] array3 = new FileDescriptor[0];
			System.Type[] array4 = new System.Type[3];
			array4[0] = typeof(EAttributeType);
			array4[1] = typeof(EAttributeGradeType);
			array4[2] = typeof(EAttributeGrowthLevelType);
			descriptor = FileDescriptor.FromGeneratedCode((array2), (array3), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(array4, null, null)));
		}
	}
}
