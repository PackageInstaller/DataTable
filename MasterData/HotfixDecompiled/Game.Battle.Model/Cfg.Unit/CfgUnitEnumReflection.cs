namespace Cfg.Unit
{
	public static class CfgUnitEnumReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgUnitEnumReflection()
		{
			byte[] array = Convert.FromBase64String("Chhjb25mL2NmZ191bml0X2VudW0ucHJvdG8SCGNmZy51bml0KmwKCUVVbml0" + "VHlwZRIfChtFVW5pdFR5cGVfRU1QVFlfUExBQ0VIT0xERVIQABIUChBFVW5p" + "dFR5cGVfUGxheWVyEAESFQoRRVVuaXRUeXBlX01vbnN0ZXIQAhIRCg1FVW5p" + "dFR5cGVfTlBDEANiBnByb3RvMw==");
			FileDescriptor[] array2 = new FileDescriptor[ExprUtility.Multiply((-1691519837), (0))];
			System.Type[] array3 = new System.Type[1];
			array3[ExprUtility.Multiply((-1691519837), (0))] = typeof(EUnitType);
			descriptor = FileDescriptor.FromGeneratedCode((array), (array2), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(array3, null, null)));
		}
	}
}
