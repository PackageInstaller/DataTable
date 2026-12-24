namespace Cfg.Profile
{
	public static class CfgProfileEnumReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgProfileEnumReflection()
		{
			string[] array = new string[8];
			array[0] = "Chtjb25mL2NmZ19wcm9maWxlX2VudW0ucHJvdG8SC2NmZy5wcm9maWxlKnUK";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = "C0VEZXZpY2VUeXBlEiEKHUVEZXZpY2VUeXBlX0VNUFRZX1BMQUNFSE9MREVS";
			array[2] = "EAASEwoPRURldmljZVR5cGVfZVBDEAESGAoURURldmljZVR5cGVfZUFuZHJv";
			array[3] = "aWQQAhIUChBFRGV2aWNlVHlwZV9lSU9TEAMqkwEKEEVEZXZpY2VNYXRjaFR5";
			array[4] = "cGUSJgoiRURldmljZU1hdGNoVHlwZV9FTVBUWV9QTEFDRUhPTERFUhAAEiEK";
			array[5] = "HUVEZXZpY2VNYXRjaFR5cGVfZURldmljZU1vZGVsEAESGQoVRURldmljZU1h";
			array[6] = "dGNoVHlwZV9lR1BVEAISGQoVRURldmljZU1hdGNoVHlwZV9lQ1BVEANiBnBy";
			array[7] = "b3RvMw==";
			byte[] array2 = Convert.FromBase64String(string.Concat(array));
			FileDescriptor[] array3 = new FileDescriptor[0];
			System.Type[] array4 = new System.Type[2];
			array4[0] = typeof(EDeviceType);
			array4[1] = typeof(EDeviceMatchType);
			descriptor = FileDescriptor.FromGeneratedCode((array2), (array3), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(array4, null, null)));
		}
	}
}
