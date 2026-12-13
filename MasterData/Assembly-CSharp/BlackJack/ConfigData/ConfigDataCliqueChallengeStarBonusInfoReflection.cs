using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCliqueChallengeStarBonusInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCliqueChallengeStarBonusInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CixDb25maWdEYXRhQ2xpcXVlQ2hhbGxlbmdlU3RhckJvbnVzSW5mby5wcm90\r\n            bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJv\r\n            dG8aE1N1YkRhdGFEZWZpbmUucHJvdG8ihAEKJkNvbmZpZ0RhdGFDbGlxdWVD\r\n            aGFsbGVuZ2VTdGFyQm9udXNJbmZvEgoKAklEGAIgASgFEhEKCVN0YXJDb3Vu\r\n            dBgDIAEoBRIPCgdHcm91cElkGAQgASgFEhYKDkJhdHRsZUFzc2lzdElkGAUg\r\n            ASgFEhIKCkRlc2NTdHJLZXkYBiABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCliqueChallengeStarBonusInfo), ConfigDataCliqueChallengeStarBonusInfo.Parser, new string[5] { "ID", "StarCount", "GroupId", "BattleAssistId", "DescStrKey" }, null, null, null)
		}));
	}
}
