using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBotGameBattleMissionInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBotGameBattleMissionInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CihDb25maWdEYXRhQm90R2FtZUJhdHRsZU1pc3Npb25JbmZvLnByb3RvEhRC\r\n            bGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoT\r\n            U3ViRGF0YURlZmluZS5wcm90byKwAQoiQ29uZmlnRGF0YUJvdEdhbWVCYXR0\r\n            bGVNaXNzaW9uSW5mbxIKCgJJRBgCIAEoBRIMCgRJY29uGAMgASgJEhAKCEFj\r\n            aENvbmQxGAQgAygFEhEKCUFyY2hDb25kMhgFIAEoBRIUCgxSZXdhcmREcm9w\r\n            SWQYBiABKAUSGQoRTWlzc2lvbkRlc2NTdHJLZXkYByABKAkSGgoSTWlzc2lv\r\n            blRpdGxlU3RyS2V5GAggASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBotGameBattleMissionInfo), ConfigDataBotGameBattleMissionInfo.Parser, new string[7] { "ID", "Icon", "AchCond1", "ArchCond2", "RewardDropId", "MissionDescStrKey", "MissionTitleStrKey" }, null, null, null)
		}));
	}
}
