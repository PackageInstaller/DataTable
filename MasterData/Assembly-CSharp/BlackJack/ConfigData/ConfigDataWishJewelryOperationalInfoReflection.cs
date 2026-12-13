using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataWishJewelryOperationalInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataWishJewelryOperationalInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CipDb25maWdEYXRhV2lzaEpld2VscnlPcGVyYXRpb25hbEluZm8ucHJvdG8S\r\n            FEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3Rv\r\n            GhNTdWJEYXRhRGVmaW5lLnByb3RvIs8BCiRDb25maWdEYXRhV2lzaEpld2Vs\r\n            cnlPcGVyYXRpb25hbEluZm8SCgoCSUQYAiABKAUSDwoHUG9vbElkcxgDIAMo\r\n            BRIYChBFeHRTZWxlY3RUaW1lTWF4GAQgASgFEj0KFVNpbmdsZUV4dENvbnN1\r\n            bWVJdGVtcxgFIAMoCzIeLkJsYWNrSmFjay5Db25maWdEYXRhLkl0ZW1JbmZv\r\n            EjEKCUdpZnRJdGVtcxgGIAMoCzIeLkJsYWNrSmFjay5Db25maWdEYXRhLkl0\r\n            ZW1JbmZvYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataWishJewelryOperationalInfo), ConfigDataWishJewelryOperationalInfo.Parser, new string[5] { "ID", "PoolIds", "ExtSelectTimeMax", "SingleExtConsumeItems", "GiftItems" }, null, null, null)
		}));
	}
}
