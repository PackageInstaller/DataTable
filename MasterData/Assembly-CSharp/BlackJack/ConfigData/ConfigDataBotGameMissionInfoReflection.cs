using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBotGameMissionInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBotGameMissionInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiJDb25maWdEYXRhQm90R2FtZU1pc3Npb25JbmZvLnByb3RvEhRCbGFja0ph\n            Y2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0\n            YURlZmluZS5wcm90byKAAgocQ29uZmlnRGF0YUJvdEdhbWVNaXNzaW9uSW5m\n            bxIKCgJJRBgCIAEoBRI6CgpUaXRsZUNvbmQxGAMgAygLMiYuQmxhY2tKYWNr\n            LkNvbmZpZ0RhdGEuQm90VGl0bGVDb25kSW5mbxITCgtUaXRsZVdlaWdodBgE\n            IAEoBRITCgtSZXdhcmRDb25kMhgFIAEoBRIUCgxSZXdhcmREcm9wSWQYBiAB\n            KAUSDAoESWNvbhgHIAEoCRITCgtNaXNzaW9uSWNvbhgIIAEoCRIZChFNaXNz\n            aW9uRGVzY1N0cktleRgJIAEoCRIaChJNaXNzaW9uVGl0bGVTdHJLZXkYCiAB\n            KAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBotGameMissionInfo), ConfigDataBotGameMissionInfo.Parser, new string[9] { "ID", "TitleCond1", "TitleWeight", "RewardCond2", "RewardDropId", "Icon", "MissionIcon", "MissionDescStrKey", "MissionTitleStrKey" }, null, null, null)
		}));
	}
}
