namespace Cfg.Cfg
{
	public static class CfgCfgEnumReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgCfgEnumReflection()
		{
			string[] array = new string[25];
			array[0] = "Chdjb25mL2NmZ19jZmdfZW51bS5wcm90bxIHY2ZnLmNmZyqxAQoNRUxvYWRp";
			array[1] = "bmdMZXZlbBIZChVFTG9hZGluZ0xldmVsX0RlZmF1bHQQABIXChNFTG9hZGlu";
			array[2] = "Z0xldmVsX1N0b3J5EAESHAoYRUxvYWRpbmdMZXZlbF9Mb2dpY1N0b3J5EAIS";
			array[3] = "GwoXRUxvYWRpbmdMZXZlbF9TdWJTeXN0ZW0QAxIYChRFTG9hZGluZ0xldmVs";
			array[ExprUtility.Add((2018297415), (-2018297411))] = "X1N5c3RlbRAEEhcKE0VMb2FkaW5nTGV2ZWxfU2NlbmUQBSqLAQoJTmV3c1N0";
			array[5] = "eWxlEh0KGU5ld3NTdHlsZV9NYWluVGl0bGVEZXRhaWwQABIlCiFOZXdzU3R5";
			array[6] = "bGVfTWFpblRpdGxlU3ViVGl0bGVEZXRhaWwQARIfChtOZXdzU3R5bGVfTWFp";
			array[7] = "blRpdGxlU3ViVGl0bGUQAhIXChNOZXdzU3R5bGVfTWFpblRpdGxlEAMqzwQK";
			array[8] = "B0VSZWREb3QSEAoMRVJlZERvdF9Ob25lEAASEAoMRVJlZERvdF9NYWluEAES";
			array[9] = "EwoPRVJlZERvdF9BY2hpZXZlEAISHAoYRVJlZERvdF9BY2hpZXZlX092ZXJ2";
			array[10] = "aWV3EAMSGQoVRVJlZERvdF9BY2hpZXZlX1N0b3J5EAQSGAoURVJlZERvdF9B";
			array[11] = "Y2hpZXZlX1JvbGUQBRIbChdFUmVkRG90X0FjaGlldmVfQ29sbGVjdBAGEhkK";
			array[12] = "FUVSZWREb3RfQWNoaWV2ZV9FdmVudBAHEhkKFUVSZWREb3RfQWNoaWV2ZV9G";
			array[13] = "aW5hbBAIEhcKE0VSZWREb3RfTWFpbl9MZWFkZXIQCRIdChlFUmVkRG90X01h";
			array[14] = "aW5fTGVhZGVyX1NwYWNlEAoSEAoMRVJlZERvdF9NYWlsEAsSEgoORVJlZERv";
			array[ExprUtility.Xor((2145438344), (2145438343))] = "dF9Ob3RpY2UQDBIQCgxFUmVkRG90X0Rvcm0QDRIVChFFUmVkRG90X01haW5f";
			array[16] = "Q2FyZBAOEhQKEEVSZWREb3RfTWFpbl9CYWcQDxIbChdFUmVkRG90X01haW5f";
			array[17] = "QmFnX1JlY2VudBAQEhoKFkVSZWREb3RfQWNoaWV2ZV9IZWxwZXIQERIbChdF";
			array[18] = "UmVkRG90X01haW5fQmFnX0hlbHBlchASEhUKEUVSZWREb3RfRG9ybU90aGVy";
			array[ExprUtility.Add((-603827156), (603827175))] = "EBMSFwoTRVJlZERvdF9Eb3JtQ3VycmVudBAUEhcKE0VSZWREb3RfR2xvcnlN";
			array[20] = "ZW1vcnkQFRIUChBFUmVkRG90X05ld0ludGVsEBYSEwoPRVJlZERvdF9TaG9w";
			array[21] = "QnV5EBcqQAoMRVJlZERvdFN0eWxlEhgKFEVSZWREb3RTdHlsZV9EZWZhdWx0";
			array[ExprUtility.Multiply((-1705688535), (-2088206810))] = "EAASFgoSRVJlZERvdFN0eWxlX0NvdW50EAEqQAoNRVJlZERvdFN0YXR1cxIX";
			array[23] = "ChNFUmVkRG90U3RhdHVzX0Nsb3NlEAASFgoSRVJlZERvdFN0YXR1c19PcGVu";
			array[24] = "EAFiBnByb3RvMw==";
			byte[] array2 = Convert.FromBase64String(string.Concat(array));
			FileDescriptor[] array3 = new FileDescriptor[0];
			System.Type[] array4 = new System.Type[5];
			array4[0] = typeof(ELoadingLevel);
			array4[1] = typeof(NewsStyle);
			array4[2] = typeof(ERedDot);
			array4[3] = typeof(ERedDotStyle);
			array4[4] = typeof(ERedDotStatus);
			descriptor = FileDescriptor.FromGeneratedCode((array2), (array3), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(array4, null, null)));
		}
	}
}
