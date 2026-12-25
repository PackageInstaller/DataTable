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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChxDb25maWdEYXRhSG9tZVNlZWRJbmZvLnByb3RvEhRCbGFja0phY2suQ29u\r\n            ZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURlZmlu\r\n            ZS5wcm90byLjAgoWQ29uZmlnRGF0YUhvbWVTZWVkSW5mbxIKCgJJRBgCIAEo\r\n            BRIUCgxDb21wbGV0ZVRpbWUYAyABKAUSLwoHUHJvZHVjZRgEIAMoCzIeLkJs\r\n            YWNrSmFjay5Db25maWdEYXRhLkl0ZW1JbmZvEhAKCFByb2R1Y2UyGAUgASgF\r\n            EhAKCFNvaWxJY29uGAYgASgJEhMKC1NlZWRpbmdJY29uGAcgASgJEhAKCFJp\r\n            cGVJY29uGAggASgJEhAKCFNlZWRJY29uGAkgASgJEjAKCFNlZWRUeXBlGAog\r\n            ASgOMh4uQmxhY2tKYWNrLkNvbmZpZ0RhdGEuU2VlZFR5cGUSEgoKUGVyY2Vu\r\n            dGFnZRgLIAEoBRISCgpTZWVkSXRlbUlEGAwgASgFEhIKClNlZWRFdmVudHMY\r\n            DSADKAUSFwoPSXNNdXRleFdpdGhBdXRvGA4gASgIEhIKCk5hbWVTdHJLZXkY\r\n            DyABKAliBnByb3RvMw=="), new FileDescriptor[2]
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
