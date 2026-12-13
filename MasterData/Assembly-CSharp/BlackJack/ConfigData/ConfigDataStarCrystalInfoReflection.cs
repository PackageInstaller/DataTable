using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataStarCrystalInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataStarCrystalInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ch9Db25maWdEYXRhU3RhckNyeXN0YWxJbmZvLnByb3RvEhRCbGFja0phY2su\n            Q29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURl\n            ZmluZS5wcm90byLQAgoZQ29uZmlnRGF0YVN0YXJDcnlzdGFsSW5mbxIKCgJJ\n            RBgCIAEoBRIdChVTcGFya2xlTGV2ZWxVcEdyb3VwSUQYAyABKAUSDQoFTGV2\n            ZWwYBCABKAUSLAoGUmFyaXR5GAUgASgOMhwuQmxhY2tKYWNrLkNvbmZpZ0Rh\n            dGEuUmFyaXR5EkAKDlByb3BlcnRpZXNMaXN0GAYgAygLMiguQmxhY2tKYWNr\n            LkNvbmZpZ0RhdGEuQ29tbW9uUHJvcGVydHlJbmZvEkEKFFNwYXJrbGVSYW5k\n            b21MZXZlbFVwGAcgAygLMiMuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuTGV2ZWxV\n            cFdlaWdodBIMCgRJY29uGAggASgJEhAKCFJhcml0eUJnGAkgASgJEhIKCk5h\n            bWVTdHJLZXkYCiABKAkSEgoKRGVzY1N0cktleRgLIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataStarCrystalInfo), ConfigDataStarCrystalInfo.Parser, new string[10] { "ID", "SparkleLevelUpGroupID", "Level", "Rarity", "PropertiesList", "SparkleRandomLevelUp", "Icon", "RarityBg", "NameStrKey", "DescStrKey" }, null, null, null)
		}));
	}
}
