using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSelfBuildSectDailyForceRewardInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSelfBuildSectDailyForceRewardInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CjFDb25maWdEYXRhU2VsZkJ1aWxkU2VjdERhaWx5Rm9yY2VSZXdhcmRJbmZv\r\n            LnByb3RvEhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmlu\r\n            ZS5wcm90bxoTU3ViRGF0YURlZmluZS5wcm90byJrCitDb25maWdEYXRhU2Vs\r\n            ZkJ1aWxkU2VjdERhaWx5Rm9yY2VSZXdhcmRJbmZvEgoKAklEGAIgASgFEhIK\r\n            CkZvcmNlUmFuZ2UYAyADKAUSHAoUUmV3YXJkTWFpbFRlbXBsYXRlSWQYBCAB\r\n            KAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSelfBuildSectDailyForceRewardInfo), ConfigDataSelfBuildSectDailyForceRewardInfo.Parser, new string[3] { "ID", "ForceRange", "RewardMailTemplateId" }, null, null, null)
		}));
	}
}
