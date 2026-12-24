namespace Cfg.Banner
{
	public static class CfgBannerReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgBannerReflection()
		{
			string[] array = new string[13];
			array[0] = "ChVjb25mL2NmZ19iYW5uZXIucHJvdG8SCmNmZy5iYW5uZXIaGmNvbmYvY2Zn";
			array[1] = "X2Jhbm5lcl9lbnVtLnByb3RvIs8CCg1DQmFubmVyQ29uZmlnEgoKAmlkGAEg";
			array[2] = "ASgFEiwKC2Jhbm5lcl90eXBlGAIgASgOMhcuY2ZnLmJhbm5lci5FQmFubmVy";
			array[3] = "VHlwZRIQCghwcmlvcml0eRgDIAEoBRIOCgZpbWdfaWQYBCABKAUSDwoHanVt";
			array[4] = "cF9pZBgFIAEoBRIPCgdpc19vcGVuGAYgASgFEhIKCmJlZ2luX3RpbWUYByAB";
			array[5] = "KAMSEAoIZW5kX3RpbWUYCCABKAMSFAoIb3B0X3dkYXkYCSADKAVCAhABEhgK";
			array[6] = "EHJvbGVfbG9naW5fYmVnaW4YCiABKAUSFgoOcm9sZV9sb2dpbl9lbmQYCyAB";
			array[7] = "KAUSGQoRc2VydmVyX29wZW5fYmVnaW4YDCABKAUSFwoPc2VydmVyX29wZW5f";
			array[8] = "ZW5kGA0gASgFEg4KBnJlbWFyaxgOIAEoCRIOCgZhY3RfaWQYDyABKAUiJgoM";
			array[9] = "Q0Jhbm5lckNPTlNUEhYKDm1heF9zaG93X2NvdW50GAEgASgFIkIKDlRiQmFu";
			array[ExprUtility.Add((-201418147), (201418157))] = "bmVyQ29uZmlnEjAKCWRhdGFfbGlzdBgBIAMoCzIZLmNmZy5iYW5uZXIuQ0Jh";
			array[11] = "bm5lckNvbmZpZ0ICEAAiQAoNVGJCYW5uZXJDT05TVBIvCglkYXRhX2xpc3QY";
			array[ExprUtility.Xor((-2121671537), (-2121671549))] = "ASADKAsyGC5jZmcuYmFubmVyLkNCYW5uZXJDT05TVEICEABiBnByb3RvMw==";
			byte[] array2 = Convert.FromBase64String(string.Concat(array));
			FileDescriptor[] array3 = new FileDescriptor[ExprUtility.Xor((-2097817526), (-2097817525))];
			array3[0] = CfgBannerEnumReflection.Descriptor;
			GeneratedClrTypeInfo[] array4 = new GeneratedClrTypeInfo[4];
			int num = ExprUtility.Multiply((-1691519837), (0));
			System.Type typeFromHandle = typeof(CBannerConfig);
			MessageParser<CBannerConfig> parser = CBannerConfig.Parser;
			string[] array5 = new string[0x7FE0CA88 ^ 2145438343];
			array5[ExprUtility.Multiply((-1691519837), (0))] = "Id";
			array5[1] = "BannerType";
			array5[2] = "Priority";
			array5[3] = "ImgId";
			array5[4] = "JumpId";
			array5[5] = "IsOpen";
			array5[6] = "BeginTime";
			array5[7] = "EndTime";
			array5[8] = "OptWday";
			array5[9] = "RoleLoginBegin";
			array5[ExprUtility.Add((-201418147), (201418157))] = "RoleLoginEnd";
			array5[11] = "ServerOpenBegin";
			array5[12] = "ServerOpenEnd";
			array5[13] = "Remark";
			array5[ExprUtility.Add((1343776737), (-1343776723))] = "ActId";
			array4[num] = new GeneratedClrTypeInfo(typeFromHandle, parser, array5, null, null, null, null);
			int num2 = ExprUtility.Xor((-2097817526), (-2097817525));
			System.Type typeFromHandle2 = typeof(CBannerCONST);
			MessageParser<CBannerCONST> parser2 = Cfg.Banner.CBannerCONST.Parser;
			string[] array6 = new string[ExprUtility.Xor((-2097817526), (-2097817525))];
			array6[0] = "MaxShowCount";
			array4[num2] = new GeneratedClrTypeInfo(typeFromHandle2, parser2, array6, null, null, null, null);
			int num3 = 2;
			System.Type typeFromHandle3 = typeof(TbBannerConfig);
			MessageParser<TbBannerConfig> parser3 = TbBannerConfig.Parser;
			string[] array7 = new string[1];
			array7[0] = "DataList";
			array4[num3] = new GeneratedClrTypeInfo(typeFromHandle3, parser3, array7, null, null, null, null);
			int num4 = 3;
			System.Type typeFromHandle4 = typeof(TbBannerCONST);
			MessageParser<TbBannerCONST> parser4 = Cfg.Banner.TbBannerCONST.Parser;
			string[] array8 = new string[1];
			array8[0] = "DataList";
			array4[num4] = new GeneratedClrTypeInfo(typeFromHandle4, parser4, array8, null, null, null, null);
			descriptor = FileDescriptor.FromGeneratedCode((array2), (array3), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(null, null, array4)));
		}
	}
}
