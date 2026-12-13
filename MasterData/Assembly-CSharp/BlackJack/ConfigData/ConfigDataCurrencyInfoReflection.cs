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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            ChxDb25maWdEYXRhQ3VycmVuY3lJbmZvLnByb3RvEhRCbGFja0phY2suQ29u\n            ZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURlZmlu\n            ZS5wcm90byKxAgoWQ29uZmlnRGF0YUN1cnJlbmN5SW5mbxIKCgJJRBgCIAEo\n            BRI4CgxDdXJyZW5jeVR5cGUYAyABKA4yIi5CbGFja0phY2suQ29uZmlnRGF0\n            YS5DdXJyZW5jeVR5cGUSEwoLR290TWF4RGFpbHkYBCABKAUSFAoMR290TWF4\n            V2Vla2x5GAUgASgFEhsKE0NhbkdtdE1vZGlmeVRvTWludXMYBiABKAgSGAoQ\n            QWNjdW11bGF0ZUdvdE1heBgHIAEoBRI2CgtHZXRQYXRoTGlzdBgIIAMoCzIh\n            LkJsYWNrSmFjay5Db25maWdEYXRhLkdldFBhdGhEYXRhEjcKD1NlbGxJbkdp\n            ZnRJbmZvcxgJIAMoCzIeLkJsYWNrSmFjay5Db25maWdEYXRhLkdpZnRJbmZv\n            YgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCurrencyInfo), ConfigDataCurrencyInfo.Parser, new string[8] { "ID", "CurrencyType", "GotMaxDaily", "GotMaxWeekly", "CanGmtModifyToMinus", "AccumulateGotMax", "GetPathList", "SellInGiftInfos" }, null, null, null)
		}));
	}
}
