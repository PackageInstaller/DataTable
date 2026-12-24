namespace Cfg.Accountinitial
{
	public static class CfgAccountinitialEnumReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgAccountinitialEnumReflection()
		{
			byte[] array = Convert.FromBase64String("CiJjb25mL2NmZ19hY2NvdW50aW5pdGlhbF9lbnVtLnByb3RvEhJjZmcuYWNj" + "b3VudGluaXRpYWwqRwoORUluaXRpYWxSZWFzb24SFwoTRUluaXRpYWxSZWFz" + "b25fTm9uZRAAEhwKGEVJbml0aWFsUmVhc29uX0J1eVZ0dWJlchABYgZwcm90" + "bzM=");
			FileDescriptor[] array2 = new FileDescriptor[0];
			System.Type[] array3 = new System.Type[1];
			array3[0] = typeof(EInitialReason);
			descriptor = FileDescriptor.FromGeneratedCode((array), (array2), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(array3, null, null)));
		}
	}
}
