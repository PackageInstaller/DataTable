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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CjFDb25maWdEYXRhU2VsZkJ1aWxkU2VjdFNlYXNvblJhbmtSZXdhcmRJbmZv\r\n            LnByb3RvEhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmlu\r\n            ZS5wcm90bxoTU3ViRGF0YURlZmluZS5wcm90byJqCitDb25maWdEYXRhU2Vs\r\n            ZkJ1aWxkU2VjdFNlYXNvblJhbmtSZXdhcmRJbmZvEgoKAklEGAIgASgFEhEK\r\n            CVJhbmtSYW5nZRgDIAMoBRIcChRSZXdhcmRNYWlsVGVtcGxhdGVJZBgEIAEo\r\n            BWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSelfBuildSectSeasonRankRewardInfo), ConfigDataSelfBuildSectSeasonRankRewardInfo.Parser, new string[3] { "ID", "RankRange", "RewardMailTemplateId" }, null, null, null)
		}));
	}
}
