using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataHomeSeedInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataHomeSeedInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            ChxDb25maWdEYXRhSG9tZVNlZWRJbmZvLnByb3RvEhRCbGFja0phY2suQ29u\n            ZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURlZmlu\n            ZS5wcm90byLjAgoWQ29uZmlnRGF0YUhvbWVTZWVkSW5mbxIKCgJJRBgCIAEo\n            BRIUCgxDb21wbGV0ZVRpbWUYAyABKAUSLwoHUHJvZHVjZRgEIAMoCzIeLkJs\n            YWNrSmFjay5Db25maWdEYXRhLkl0ZW1JbmZvEhAKCFByb2R1Y2UyGAUgASgF\n            EhAKCFNvaWxJY29uGAYgASgJEhMKC1NlZWRpbmdJY29uGAcgASgJEhAKCFJp\n            cGVJY29uGAggASgJEhAKCFNlZWRJY29uGAkgASgJEjAKCFNlZWRUeXBlGAog\n            ASgOMh4uQmxhY2tKYWNrLkNvbmZpZ0RhdGEuU2VlZFR5cGUSEgoKUGVyY2Vu\n            dGFnZRgLIAEoBRISCgpTZWVkSXRlbUlEGAwgASgFEhIKClNlZWRFdmVudHMY\n            DSADKAUSFwoPSXNNdXRleFdpdGhBdXRvGA4gASgIEhIKCk5hbWVTdHJLZXkY\n            DyABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataHomeSeedInfo), ConfigDataHomeSeedInfo.Parser, new string[14]
			{
				"ID", "CompleteTime", "Produce", "Produce2", "SoilIcon", "SeedingIcon", "RipeIcon", "SeedIcon", "SeedType", "Percentage",
				"SeedItemID", "SeedEvents", "IsMutexWithAuto", "NameStrKey"
			}, null, null, null)
		}));
	}
}
