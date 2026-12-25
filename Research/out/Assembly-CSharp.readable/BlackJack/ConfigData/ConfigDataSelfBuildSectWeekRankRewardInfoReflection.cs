using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSelfBuildSectWeekRankRewardInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSelfBuildSectWeekRankRewardInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ci9Db25maWdEYXRhU2VsZkJ1aWxkU2VjdFdlZWtSYW5rUmV3YXJkSW5mby5w\r\n            cm90bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUu\r\n            cHJvdG8aE1N1YkRhdGFEZWZpbmUucHJvdG8ioAEKKUNvbmZpZ0RhdGFTZWxm\r\n            QnVpbGRTZWN0V2Vla1JhbmtSZXdhcmRJbmZvEgoKAklEGAIgASgFEhIKCkZv\r\n            cmNlUmFuZ2UYAyABKAUSHAoUUmV3YXJkTWFpbFRlbXBsYXRlSWQYBCABKAUS\r\n            HAoURGVjcmVhc2VGb3JjZVBlcldlZWsYBSABKAUSFwoPRm9yY2VTaG93U3Ry\r\n            S2V5GAYgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSelfBuildSectWeekRankRewardInfo), ConfigDataSelfBuildSectWeekRankRewardInfo.Parser, new string[5] { "ID", "ForceRange", "RewardMailTemplateId", "DecreaseForcePerWeek", "ForceShowStrKey" }, null, null, null)
		}));
	}
}
