using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataGDTribulationSeasonRankRewardInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataGDTribulationSeasonRankRewardInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CjFDb25maWdEYXRhR0RUcmlidWxhdGlvblNlYXNvblJhbmtSZXdhcmRJbmZv\r\n            LnByb3RvEhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmlu\r\n            ZS5wcm90bxoTU3ViRGF0YURlZmluZS5wcm90byJ7CitDb25maWdEYXRhR0RU\r\n            cmlidWxhdGlvblNlYXNvblJhbmtSZXdhcmRJbmZvEgoKAklEGAIgASgFEg8K\r\n            B0dyb3VwSUQYAyABKAUSEQoJUmFua1JhbmdlGAQgAygFEhwKFFJld2FyZE1h\r\n            aWxUZW1wbGF0ZUlkGAUgASgFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataGDTribulationSeasonRankRewardInfo), ConfigDataGDTribulationSeasonRankRewardInfo.Parser, new string[4] { "ID", "GroupID", "RankRange", "RewardMailTemplateId" }, null, null, null)
		}));
	}
}
