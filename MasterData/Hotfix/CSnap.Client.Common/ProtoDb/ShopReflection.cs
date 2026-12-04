using System;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public static class ShopReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ShopReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("Cg1kYi9zaG9wLnByb3RvEghwcm90b19kYiJGCglVc2VyU2hvcHMSIAoIU2hv" + "cExpc3QYASADKAsyDi5wcm90b19kYi5TaG9wEhcKD2Nsb3NlU2hvcElkTGlz" + "dBgCIAMoDSKvAQoEU2hvcBIOCgZzaG9wSWQYASABKA0SEwoLcmVmcmVzaFRp" + "bWUYAiABKAMSFAoMcmVmcmVzaENvdW50GAMgASgNEhAKCGluaXRUaW1lGAUg" + "ASgDEiYKC3Byb2R1Y3RMaXN0GAYgAygLMhEucHJvdG9fZGIuUHJvZHVjdBIY" + "ChBmcmVlUmVmcmVzaFRpbWVzGAcgASgFEhgKEGJvdWdodFByb2R1Y3RJZHMY" + "CCADKA0icwoHUHJvZHVjdBIRCglwcm9kdWN0SWQYASABKA0SDQoFdGltZXMY" + "AiABKA0SDQoFaXNOZXcYAyABKAgSDQoFU3RhdGUYBCABKA0SEwoLZGlzY291" + "bnRJZHgYBSABKAUSEwoLcmVmcmVzaFRpbWUYBiABKANCE1oRcHgvcHJvdG8v" + "cHJvdG9fZGJiBnByb3RvMw=="), new FileDescriptor[0], new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[3]
		{
			new GeneratedClrTypeInfo(typeof(UserShops), UserShops.Parser, new string[2] { "ShopList", "CloseShopIdList" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(Shop), Shop.Parser, new string[7] { "ShopId", "RefreshTime", "RefreshCount", "InitTime", "ProductList", "FreeRefreshTimes", "BoughtProductIds" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(Product), Product.Parser, new string[6] { "ProductId", "Times", "IsNew", "State", "DiscountIdx", "RefreshTime" }, null, null, null)
		}));
	}
}
