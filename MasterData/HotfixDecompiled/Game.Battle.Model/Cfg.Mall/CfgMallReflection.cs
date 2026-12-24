namespace Cfg.Mall
{
	public static class CfgMallReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgMallReflection()
		{
			string[] array = new string[7];
			array[ExprUtility.Multiply((-1691519837), (0))] = "ChNjb25mL2NmZ19tYWxsLnByb3RvEghjZmcubWFsbBoYY29uZi9jZmdfbWFs";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = "bF9lbnVtLnByb3RvIsQBCgVDTWFsbBITCgtDb21tb2RpdHlJRBgBIAEoBRIO";
			array[2] = "CgZJdGVtSUQYAiABKAUSDwoHSXRlbU51bRgDIAEoBRIbCgNUYWIYBCABKA4y";
			array[3] = "Di5jZmcubWFsbC5FVGFiEhUKDUNvbW1vZGl0eU5hbWUYBSABKAkSFQoNQ29t";
			array[4] = "bW9kaXR5RGVzYxgGIAEoCRIVCg1QdXJjaGFzZUxpbWl0GAcgASgFEhQKDEN1";
			array[5] = "cnJlbmN5VHlwZRgIIAEoBRINCgVQcmljZRgJIAEoBSIwCgZUYk1hbGwSJgoJ";
			array[6] = "ZGF0YV9saXN0GAEgAygLMg8uY2ZnLm1hbGwuQ01hbGxCAhAAYgZwcm90bzM=";
			byte[] array2 = Convert.FromBase64String(string.Concat(array));
			FileDescriptor[] array3 = new FileDescriptor[1];
			array3[ExprUtility.Multiply((-1691519837), (0))] = CfgMallEnumReflection.Descriptor;
			GeneratedClrTypeInfo[] array4 = new GeneratedClrTypeInfo[2];
			int num = 0;
			System.Type typeFromHandle = typeof(CMall);
			MessageParser<CMall> parser = CMall.Parser;
			string[] array5 = new string[9];
			array5[0] = "CommodityID";
			array5[1] = "ItemID";
			array5[2] = "ItemNum";
			array5[3] = "Tab";
			array5[ExprUtility.Add((2018297415), (-2018297411))] = "CommodityName";
			array5[5] = "CommodityDesc";
			array5[6] = "PurchaseLimit";
			array5[7] = "CurrencyType";
			array5[8] = "Price";
			array4[num] = new GeneratedClrTypeInfo(typeFromHandle, parser, array5, null, null, null, null);
			int num2 = 1;
			System.Type typeFromHandle2 = typeof(TbMall);
			MessageParser<TbMall> parser2 = TbMall.Parser;
			string[] array6 = new string[1];
			array6[0] = "DataList";
			array4[num2] = new GeneratedClrTypeInfo(typeFromHandle2, parser2, array6, null, null, null, null);
			descriptor = FileDescriptor.FromGeneratedCode((array2), (array3), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(null, null, array4)));
		}
	}
}
