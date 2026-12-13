using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCardPoolExchangeNewInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCardPoolExchangeNewInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CidDb25maWdEYXRhQ2FyZFBvb2xFeGNoYW5nZU5ld0luZm8ucHJvdG8SFEJs\r\n            YWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNT\r\n            dWJEYXRhRGVmaW5lLnByb3RvIosCCiFDb25maWdEYXRhQ2FyZFBvb2xFeGNo\r\n            YW5nZU5ld0luZm8SCgoCSUQYAiABKAUSEgoKQ2FyZFBvb2xJZBgDIAEoBRIX\r\n            Cg9FeGNoYW5nZUl0ZW1JZHMYBCADKAUSDwoHSXRlbU51bRgFIAEoBRISCgpJ\r\n            c1N0YXJGdWxsGAYgASgIEhUKDUV4Y2hhbmdlVGltZXMYByABKAUSOQoRT3Ro\r\n            ZXJDb25zdW1lSXRlbXMYCCADKAsyHi5CbGFja0phY2suQ29uZmlnRGF0YS5J\r\n            dGVtSW5mbxI2Cg5PdGhlckdpdmVJdGVtcxgJIAMoCzIeLkJsYWNrSmFjay5D\r\n            b25maWdEYXRhLkl0ZW1JbmZvYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCardPoolExchangeNewInfo), ConfigDataCardPoolExchangeNewInfo.Parser, new string[8] { "ID", "CardPoolId", "ExchangeItemIds", "ItemNum", "IsStarFull", "ExchangeTimes", "OtherConsumeItems", "OtherGiveItems" }, null, null, null)
		}));
	}
}
