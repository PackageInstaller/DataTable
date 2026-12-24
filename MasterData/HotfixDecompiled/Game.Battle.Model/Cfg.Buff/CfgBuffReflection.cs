namespace Cfg.Buff
{
	public static class CfgBuffReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgBuffReflection()
		{
			byte[] array = Convert.FromBase64String("ChNjb25mL2NmZ19idWZmLnByb3RvEghjZmcuYnVmZhoYY29uZi9jZmdfYnVm" + "Zl9lbnVtLnByb3RvGhVjb25mL2NmZ19jb21tb24ucHJvdG8iQwoJQnVmZkdy" + "YXBoEhAKCGdyYXBoX2lkGAEgASgFEiQKBGFyZ3MYAiADKAsyEi5jZmcuY29t" + "bW9uLkJQYXJhbUICEABiBnByb3RvMw==");
			FileDescriptor[] array2 = new FileDescriptor[2];
			array2[0] = CfgBuffEnumReflection.Descriptor;
			array2[1] = CfgCommonReflection.Descriptor;
			GeneratedClrTypeInfo[] array3 = new GeneratedClrTypeInfo[1];
			int num = 0;
			System.Type typeFromHandle = typeof(BuffGraph);
			MessageParser<BuffGraph> parser = Cfg.Buff.BuffGraph.Parser;
			string[] array4 = new string[2];
			array4[ExprUtility.Multiply((-1691519837), (0))] = "GraphId";
			array4[ExprUtility.Xor((-2097817526), (-2097817525))] = "Args";
			array3[num] = new GeneratedClrTypeInfo(typeFromHandle, parser, array4, null, null, null, null);
			descriptor = FileDescriptor.FromGeneratedCode((array), (array2), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(null, null, array3)));
		}
	}
}
