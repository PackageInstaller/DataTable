using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataJiuruSubLevelInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataJiuruSubLevelInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiFDb25maWdEYXRhSml1cnVTdWJMZXZlbEluZm8ucHJvdG8SFEJsYWNrSmFj\n            ay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRh\n            RGVmaW5lLnByb3RvIvUBChtDb25maWdEYXRhSml1cnVTdWJMZXZlbEluZm8S\n            CgoCSUQYAiABKAUSFQoNQmF0dGxlU2NlbmVJZBgDIAEoBRItCgRUeXBlGAQg\n            ASgOMh8uQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQWN0b3JTaWduEhMKC0FmZml4\n            SWRMaXN0GAUgAygFEhsKE1JlY29tbWVuZEhlcm9JZExpc3QYBiADKAUSFAoM\n            VGVhbUNhcGFjaXR5GAcgASgFEhQKDFRlYW1NYXhDb3VudBgIIAEoBRISCgpO\n            YW1lU3RyS2V5GAkgASgJEhIKCkRlc2NTdHJLZXkYCiABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataJiuruSubLevelInfo), ConfigDataJiuruSubLevelInfo.Parser, new string[9] { "ID", "BattleSceneId", "Type", "AffixIdList", "RecommendHeroIdList", "TeamCapacity", "TeamMaxCount", "NameStrKey", "DescStrKey" }, null, null, null)
		}));
	}
}
