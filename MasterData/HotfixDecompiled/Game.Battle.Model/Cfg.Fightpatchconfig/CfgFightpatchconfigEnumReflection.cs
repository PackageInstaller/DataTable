namespace Cfg.Fightpatchconfig
{
	public static class CfgFightpatchconfigEnumReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgFightpatchconfigEnumReflection()
		{
			string[] array = new string[ExprUtility.Add((-201418147), (201418157))];
			array[0] = "CiRjb25mL2NmZ19maWdodHBhdGNoY29uZmlnX2VudW0ucHJvdG8SFGNmZy5m";
			array[1] = "aWdodHBhdGNoY29uZmlnKu0CChNQYXRjaENvbmZpZ1R5cGVFbnVtEhwKGFBh";
			array[2] = "dGNoQ29uZmlnVHlwZUVudW1fTm9uZRAAEhwKGFBhdGNoQ29uZmlnVHlwZUVu";
			array[3] = "dW1fVEVTVBABEh8KG1BhdGNoQ29uZmlnVHlwZUVudW1fTnVtZXJpYxACEigK";
			array[4] = "JFBhdGNoQ29uZmlnVHlwZUVudW1fQ2hhcmFjdGVyTnVtZXJpYxADEiQKIFBh";
			array[5] = "dGNoQ29uZmlnVHlwZUVudW1fTnVtZXJpY1NraWxsEAQSJAogUGF0Y2hDb25m";
			array[6] = "aWdUeXBlRW51bV9QYXNzaXZlU2tpbGwQBRIkCiBQYXRjaENvbmZpZ1R5cGVF";
			array[7] = "bnVtX0RhbWFnZURlZmluZRAGEh0KGVBhdGNoQ29uZmlnVHlwZUVudW1fQ2hl";
			array[8] = "c3MQBxIfChtQYXRjaENvbmZpZ1R5cGVFbnVtX0ZlYXR1cmUQCBIdChlQYXRj";
			array[9] = "aENvbmZpZ1R5cGVFbnVtX1Rva2VuEAliBnByb3RvMw==";
			byte[] array2 = Convert.FromBase64String(string.Concat(array));
			FileDescriptor[] array3 = new FileDescriptor[0];
			System.Type[] array4 = new System.Type[1];
			array4[0] = typeof(PatchConfigTypeEnum);
			descriptor = FileDescriptor.FromGeneratedCode((array2), (array3), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(array4, null, null)));
		}
	}
}
