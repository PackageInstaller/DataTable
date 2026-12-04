using System;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public static class ShopReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ShopReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChJtZXNzYWdlL3Nob3AucHJvdG8SC3Byb3RvX2NzbXNnGhFvYmplY3Qvc2hv" + "cC5wcm90byJVCg1DU19CdXlQcm9kdWN0Eg4KBnNob3BJZBgBIAEoDRIRCglw" + "cm9kdWN0SWQYAiABKA0SEgoKcHJvZHVjdE51bRgDIAEoDRINCgVpbmRleBgE" + "IAEoBSJOCg1TQ19CdXlQcm9kdWN0EhEKCWVycm9yQ29kZRgBIAEoBRIqCgtw" + "cm9kdWN0SW5mbxgCIAEoCzIVLnByb3RvX29iamVjdC5Qcm9kdWN0IjYKEUNT" + "X1JlZnJlc2hQcm9kdWN0Eg4KBnNob3BJZBgBIAEoDRIRCglwcm9kdWN0SWQY" + "AiABKA0iUgoRU0NfUmVmcmVzaFByb2R1Y3QSEQoJZXJyb3JDb2RlGAEgASgF" + "EioKC3Byb2R1Y3RJbmZvGAIgASgLMhUucHJvdG9fb2JqZWN0LlByb2R1Y3Qi" + "IAoOQ1NfUmVmcmVzaFNob3ASDgoGc2hvcElkGAEgASgNIkkKDlNDX1JlZnJl" + "c2hTaG9wEhEKCWVycm9yQ29kZRgBIAEoBRIkCghzaG9wSW5mbxgCIAEoCzIS" + "LnByb3RvX29iamVjdC5TaG9wIiQKEkNTX1JlcXVlc3RTaG9wSW5mbxIOCgZz" + "aG9wSWQYASABKA0iTQoSU0NfUmVxdWVzdFNob3BJbmZvEhEKCWVycm9yQ29k" + "ZRgBIAEoBRIkCghzaG9wSW5mbxgCIAEoCzISLnByb3RvX29iamVjdC5TaG9w" + "IigKElNDX05vdGlmeUFsbFNob3BJZBISCgpzaG9wSWRMaXN0GAEgAygNIhgK" + "FkNTX0xvZ2luTm90aWZ5U2hvcEluZm8i4wEKFlNDX0xvZ2luTm90aWZ5U2hv" + "cEluZm8SEgoKc2hvcElkTGlzdBgBIAMoDRJbChRuZXdTaG9wUHJvZHVjdElk" + "TGlzdBgCIAMoCzI9LnByb3RvX2NzbXNnLlNDX0xvZ2luTm90aWZ5U2hvcElu" + "Zm8uTmV3U2hvcFByb2R1Y3RJZExpc3RFbnRyeRpYChlOZXdTaG9wUHJvZHVj" + "dElkTGlzdEVudHJ5EgsKA2tleRgBIAEoDRIqCgV2YWx1ZRgCIAEoCzIbLnBy" + "b3RvX29iamVjdC5Qcm9kdWN0SWRMaXN0OgI4ASLRAQoXU0NfTm90aWZ5TmV3" + "U2hvcFByb2R1Y3QSXAoUbmV3U2hvcFByb2R1Y3RJZExpc3QYASADKAsyPi5w" + "cm90b19jc21zZy5TQ19Ob3RpZnlOZXdTaG9wUHJvZHVjdC5OZXdTaG9wUHJv" + "ZHVjdElkTGlzdEVudHJ5GlgKGU5ld1Nob3BQcm9kdWN0SWRMaXN0RW50cnkS" + "CwoDa2V5GAEgASgNEioKBXZhbHVlGAIgASgLMhsucHJvdG9fb2JqZWN0LlBy" + "b2R1Y3RJZExpc3Q6AjgBIiQKElNDX05vdGlmeUFkZFNob3BJZBIOCgZzaG9w" + "SWQYASABKA0iJAoSU0NfTm90aWZ5RGVsU2hvcElkEg4KBnNob3BJZBgBIAEo" + "DSI7ChZDU19Mb29rU2hvcFByb2R1Y3RJbmZvEg4KBnNob3BJZBgBIAEoDRIR" + "Cglwcm9kdWN0SWQYAiABKA0ikwEKEFNDX05vdGlmeUFMTFNob3ASOwoHc2hv" + "cE1hcBgCIAMoCzIqLnByb3RvX2NzbXNnLlNDX05vdGlmeUFMTFNob3AuU2hv" + "cE1hcEVudHJ5GkIKDFNob3BNYXBFbnRyeRILCgNrZXkYASABKA0SIQoFdmFs" + "dWUYAiABKAsyEi5wcm90b19vYmplY3QuU2hvcDoCOAEijQEKDVNDX05vdGlm" + "eVNob3ASOAoHc2hvcE1hcBgCIAMoCzInLnByb3RvX2NzbXNnLlNDX05vdGlm" + "eVNob3AuU2hvcE1hcEVudHJ5GkIKDFNob3BNYXBFbnRyeRILCgNrZXkYASAB" + "KA0SIQoFdmFsdWUYAiABKAsyEi5wcm90b19vYmplY3QuU2hvcDoCOAEiPgoU" + "U0NfTm90aWZ5U2hvcFByb2R1Y3QSJgoHcHJvZHVjdBgBIAEoCzIVLnByb3Rv" + "X29iamVjdC5Qcm9kdWN0QhZaFHB4L3Byb3RvL3Byb3RvX2NzbXNnYgZwcm90" + "bzM="), new FileDescriptor[1] { ProtoObject.ShopReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[18]
		{
			new GeneratedClrTypeInfo(typeof(CS_BuyProduct), CS_BuyProduct.Parser, new string[4] { "ShopId", "ProductId", "ProductNum", "Index" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_BuyProduct), SC_BuyProduct.Parser, new string[2] { "ErrorCode", "ProductInfo" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_RefreshProduct), CS_RefreshProduct.Parser, new string[2] { "ShopId", "ProductId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_RefreshProduct), SC_RefreshProduct.Parser, new string[2] { "ErrorCode", "ProductInfo" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_RefreshShop), CS_RefreshShop.Parser, new string[1] { "ShopId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_RefreshShop), SC_RefreshShop.Parser, new string[2] { "ErrorCode", "ShopInfo" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_RequestShopInfo), CS_RequestShopInfo.Parser, new string[1] { "ShopId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_RequestShopInfo), SC_RequestShopInfo.Parser, new string[2] { "ErrorCode", "ShopInfo" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_NotifyAllShopId), SC_NotifyAllShopId.Parser, new string[1] { "ShopIdList" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_LoginNotifyShopInfo), CS_LoginNotifyShopInfo.Parser, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_LoginNotifyShopInfo), SC_LoginNotifyShopInfo.Parser, new string[2] { "ShopIdList", "NewShopProductIdList" }, null, null, new GeneratedClrTypeInfo[1]),
			new GeneratedClrTypeInfo(typeof(SC_NotifyNewShopProduct), SC_NotifyNewShopProduct.Parser, new string[1] { "NewShopProductIdList" }, null, null, new GeneratedClrTypeInfo[1]),
			new GeneratedClrTypeInfo(typeof(SC_NotifyAddShopId), SC_NotifyAddShopId.Parser, new string[1] { "ShopId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_NotifyDelShopId), SC_NotifyDelShopId.Parser, new string[1] { "ShopId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_LookShopProductInfo), CS_LookShopProductInfo.Parser, new string[2] { "ShopId", "ProductId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_NotifyALLShop), SC_NotifyALLShop.Parser, new string[1] { "ShopMap" }, null, null, new GeneratedClrTypeInfo[1]),
			new GeneratedClrTypeInfo(typeof(SC_NotifyShop), SC_NotifyShop.Parser, new string[1] { "ShopMap" }, null, null, new GeneratedClrTypeInfo[1]),
			new GeneratedClrTypeInfo(typeof(SC_NotifyShopProduct), SC_NotifyShopProduct.Parser, new string[1] { "Product" }, null, null, null)
		}));
	}
}
