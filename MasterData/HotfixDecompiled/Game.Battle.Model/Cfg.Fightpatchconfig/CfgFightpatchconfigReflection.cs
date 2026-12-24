namespace Cfg.Fightpatchconfig
{
	public static class CfgFightpatchconfigReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgFightpatchconfigReflection()
		{
			string[] array = new string[7];
			array[0] = "Ch9jb25mL2NmZ19maWdodHBhdGNoY29uZmlnLnByb3RvEhRjZmcuZmlnaHRw";
			array[1] = "YXRjaGNvbmZpZxokY29uZi9jZmdfZmlnaHRwYXRjaGNvbmZpZ19lbnVtLnBy";
			array[2] = "b3RvImsKEUNGaWdodFBhdGNoQ29uZmlnEjcKBFR5cGUYASABKA4yKS5jZmcu";
			array[3] = "ZmlnaHRwYXRjaGNvbmZpZy5QYXRjaENvbmZpZ1R5cGVFbnVtEgwKBE5hbWUY";
			array[ExprUtility.Add((2018297415), (-2018297411))] = "AiABKAkSDwoHVmVyc2lvbhgDIAEoCSJUChJUYkZpZ2h0UGF0Y2hDb25maWcS";
			array[5] = "PgoJZGF0YV9saXN0GAEgAygLMicuY2ZnLmZpZ2h0cGF0Y2hjb25maWcuQ0Zp";
			array[6] = "Z2h0UGF0Y2hDb25maWdCAhAAYgZwcm90bzM=";
			byte[] array2 = Convert.FromBase64String(string.Concat(array));
			FileDescriptor[] array3 = new FileDescriptor[1];
			array3[ExprUtility.Multiply((-1691519837), (0))] = CfgFightpatchconfigEnumReflection.Descriptor;
			GeneratedClrTypeInfo[] array4 = new GeneratedClrTypeInfo[2];
			int num = ExprUtility.Multiply((-1691519837), (0));
			System.Type typeFromHandle = typeof(CFightPatchConfig);
			MessageParser<CFightPatchConfig> parser = CFightPatchConfig.Parser;
			string[] array5 = new string[3];
			array5[0] = "Type";
			array5[1] = "Name";
			array5[2] = "Version";
			array4[num] = new GeneratedClrTypeInfo(typeFromHandle, parser, array5, null, null, null, null);
			int num2 = ExprUtility.Xor((-2097817526), (-2097817525));
			System.Type typeFromHandle2 = typeof(TbFightPatchConfig);
			MessageParser<TbFightPatchConfig> parser2 = TbFightPatchConfig.Parser;
			string[] array6 = new string[1];
			array6[ExprUtility.Multiply((-1691519837), (0))] = "DataList";
			array4[num2] = new GeneratedClrTypeInfo(typeFromHandle2, parser2, array6, null, null, null, null);
			descriptor = FileDescriptor.FromGeneratedCode((array2), (array3), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(null, null, array4)));
		}
	}
}
