using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCurrencyInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCurrencyInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChxDb25maWdEYXRhQ3VycmVuY3lJbmZvLnByb3RvEhRCbGFja0phY2suQ29u\r\n            ZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURlZmlu\r\n            ZS5wcm90byKxAgoWQ29uZmlnRGF0YUN1cnJlbmN5SW5mbxIKCgJJRBgCIAEo\r\n            BRI4CgxDdXJyZW5jeVR5cGUYAyABKA4yIi5CbGFja0phY2suQ29uZmlnRGF0\r\n            YS5DdXJyZW5jeVR5cGUSEwoLR290TWF4RGFpbHkYBCABKAUSFAoMR290TWF4\r\n            V2Vla2x5GAUgASgFEhsKE0NhbkdtdE1vZGlmeVRvTWludXMYBiABKAgSGAoQ\r\n            QWNjdW11bGF0ZUdvdE1heBgHIAEoBRI2CgtHZXRQYXRoTGlzdBgIIAMoCzIh\r\n            LkJsYWNrSmFjay5Db25maWdEYXRhLkdldFBhdGhEYXRhEjcKD1NlbGxJbkdp\r\n            ZnRJbmZvcxgJIAMoCzIeLkJsYWNrSmFjay5Db25maWdEYXRhLkdpZnRJbmZv\r\n            YgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCurrencyInfo), ConfigDataCurrencyInfo.Parser, new string[8] { "ID", "CurrencyType", "GotMaxDaily", "GotMaxWeekly", "CanGmtModifyToMinus", "AccumulateGotMax", "GetPathList", "SellInGiftInfos" }, null, null, null)
		}));
	}
}
