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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiJDb25maWdEYXRhQm90R2FtZU1pc3Npb25JbmZvLnByb3RvEhRCbGFja0ph\r\n            Y2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0\r\n            YURlZmluZS5wcm90byKAAgocQ29uZmlnRGF0YUJvdEdhbWVNaXNzaW9uSW5m\r\n            bxIKCgJJRBgCIAEoBRI6CgpUaXRsZUNvbmQxGAMgAygLMiYuQmxhY2tKYWNr\r\n            LkNvbmZpZ0RhdGEuQm90VGl0bGVDb25kSW5mbxITCgtUaXRsZVdlaWdodBgE\r\n            IAEoBRITCgtSZXdhcmRDb25kMhgFIAEoBRIUCgxSZXdhcmREcm9wSWQYBiAB\r\n            KAUSDAoESWNvbhgHIAEoCRITCgtNaXNzaW9uSWNvbhgIIAEoCRIZChFNaXNz\r\n            aW9uRGVzY1N0cktleRgJIAEoCRIaChJNaXNzaW9uVGl0bGVTdHJLZXkYCiAB\r\n            KAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBotGameMissionInfo), ConfigDataBotGameMissionInfo.Parser, new string[9] { "ID", "TitleCond1", "TitleWeight", "RewardCond2", "RewardDropId", "Icon", "MissionIcon", "MissionDescStrKey", "MissionTitleStrKey" }, null, null, null)
		}));
	}
}
