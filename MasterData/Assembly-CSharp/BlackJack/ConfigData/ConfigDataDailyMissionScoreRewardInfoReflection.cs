using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataDailyMissionScoreRewardInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataDailyMissionScoreRewardInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CitDb25maWdEYXRhRGFpbHlNaXNzaW9uU2NvcmVSZXdhcmRJbmZvLnByb3Rv\r\n            EhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90\r\n            bxoTU3ViRGF0YURlZmluZS5wcm90byJ1CiVDb25maWdEYXRhRGFpbHlNaXNz\r\n            aW9uU2NvcmVSZXdhcmRJbmZvEgoKAklEGAIgASgFEhEKCVNjb3JlTGlzdBgD\r\n            IAMoBRIQCghEcm9wTGlzdBgEIAMoBRIbChNOb3ZpY2VTcGVlZERyb3BMaXN0\r\n            GAUgAygFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataDailyMissionScoreRewardInfo), ConfigDataDailyMissionScoreRewardInfo.Parser, new string[4] { "ID", "ScoreList", "DropList", "NoviceSpeedDropList" }, null, null, null)
		}));
	}
}
