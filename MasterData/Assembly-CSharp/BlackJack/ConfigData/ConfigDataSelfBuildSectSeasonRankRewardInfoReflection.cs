using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSelfBuildSectSeasonRankRewardInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSelfBuildSectSeasonRankRewardInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CjFDb25maWdEYXRhU2VsZkJ1aWxkU2VjdFNlYXNvblJhbmtSZXdhcmRJbmZv\n            LnByb3RvEhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmlu\n            ZS5wcm90bxoTU3ViRGF0YURlZmluZS5wcm90byJqCitDb25maWdEYXRhU2Vs\n            ZkJ1aWxkU2VjdFNlYXNvblJhbmtSZXdhcmRJbmZvEgoKAklEGAIgASgFEhEK\n            CVJhbmtSYW5nZRgDIAMoBRIcChRSZXdhcmRNYWlsVGVtcGxhdGVJZBgEIAEo\n            BWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSelfBuildSectSeasonRankRewardInfo), ConfigDataSelfBuildSectSeasonRankRewardInfo.Parser, new string[3] { "ID", "RankRange", "RewardMailTemplateId" }, null, null, null)
		}));
	}
}
