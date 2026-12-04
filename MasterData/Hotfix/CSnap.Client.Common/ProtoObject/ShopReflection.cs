using System;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class ShopReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ShopReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChFvYmplY3Qvc2hvcC5wcm90bxIMcHJvdG9fb2JqZWN0IoYBCglVc2VyU2hv" + "cHMSNQoHU2hvcE1hcBgBIAMoCzIkLnByb3RvX29iamVjdC5Vc2VyU2hvcHMu" + "U2hvcE1hcEVudHJ5GkIKDFNob3BNYXBFbnRyeRILCgNrZXkYASABKA0SIQoF" + "dmFsdWUYAiABKAsyEi5wcm90b19vYmplY3QuU2hvcDoCOAEiJgoNUHJvZHVj" + "dElkTGlzdBIVCg1wcm9kdWN0SWRMaXN0GAEgAygNIrMBCgRTaG9wEg4KBnNo" + "b3BJZBgBIAEoDRITCgtyZWZyZXNoVGltZRgDIAEoAxIUCgxyZWZyZXNoQ291" + "bnQYBCABKA0SEAoIaW5pdFRpbWUYBSABKAMSKgoLcHJvZHVjdExpc3QYBiAD" + "KAsyFS5wcm90b19vYmplY3QuUHJvZHVjdBIYChBmcmVlUmVmcmVzaFRpbWVz" + "GAcgASgFEhgKEGJvdWdodFByb2R1Y3RJZHMYCCADKA0icwoHUHJvZHVjdBIR" + "Cglwcm9kdWN0SWQYASABKA0SDQoFdGltZXMYAiABKA0SDQoFc3RhdGUYAyAB" + "KA0SDQoFaXNOZXcYBCABKAgSEwoLZGlzY291bnRJZHgYBSABKAUSEwoLcmVm" + "cmVzaFRpbWUYBiABKAMqKAoJU0hPUF9UWVBFEg0KCVNUX05PUk1BTBAAEgwK" + "CFNUX0JMQUNLEAFCF1oVcHgvcHJvdG8vcHJvdG9fb2JqZWN0YgZwcm90bzM="), new FileDescriptor[0], new GeneratedClrTypeInfo(new Type[1] { typeof(SHOP_TYPE) }, new GeneratedClrTypeInfo[4]
		{
			new GeneratedClrTypeInfo(typeof(UserShops), UserShops.Parser, new string[1] { "ShopMap" }, null, null, new GeneratedClrTypeInfo[1]),
			new GeneratedClrTypeInfo(typeof(ProductIdList), ProductIdList.Parser, new string[1] { "ProductIdList_" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(Shop), Shop.Parser, new string[7] { "ShopId", "RefreshTime", "RefreshCount", "InitTime", "ProductList", "FreeRefreshTimes", "BoughtProductIds" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(Product), Product.Parser, new string[6] { "ProductId", "Times", "State", "IsNew", "DiscountIdx", "RefreshTime" }, null, null, null)
		}));
	}
}
