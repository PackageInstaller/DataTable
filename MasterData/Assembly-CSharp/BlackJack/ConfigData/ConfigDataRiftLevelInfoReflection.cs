using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataRiftLevelInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataRiftLevelInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ch1Db25maWdEYXRhUmlmdExldmVsSW5mby5wcm90bxIUQmxhY2tKYWNrLkNv\n            bmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFEZWZp\n            bmUucHJvdG8i1gIKF0NvbmZpZ0RhdGFSaWZ0TGV2ZWxJbmZvEgoKAklEGAIg\n            ASgFEhUKDUNoYWxsZW5nZU51bXMYAyABKAUSGgoSRmlyc3RFbmVyZ3lTdWNj\n            ZXNzGAQgASgFEhUKDUVuZXJneVN1Y2Nlc3MYBSABKAUSEgoKRW5lcmd5RmFp\n            bBgGIAEoBRIVCg1CYXR0bGVTY2VuZUlkGAcgASgFEhcKD0RlZmF1bHROcGNM\n            ZXZlbBgIIAEoBRIfChdGaXJzdENoYXJhY3RlckV4cFJld2FyZBgJIAEoBRIa\n            ChJDaGFyYWN0ZXJFeHBSZXdhcmQYCiABKAUSEgoKUmFpZFJld2FyZBgLIAEo\n            BRIOCgZEcm9wSWQYDCABKAUSGQoRTm92aWNlU3BlZWRSZXdhcmQYDSABKAUS\n            DwoHWW9uZ0lkcxgOIAMoBRIUCgxZb25nTGV2ZWxJbmMYDyABKAViBnByb3Rv\n            Mw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataRiftLevelInfo), ConfigDataRiftLevelInfo.Parser, new string[14]
			{
				"ID", "ChallengeNums", "FirstEnergySuccess", "EnergySuccess", "EnergyFail", "BattleSceneId", "DefaultNpcLevel", "FirstCharacterExpReward", "CharacterExpReward", "RaidReward",
				"DropId", "NoviceSpeedReward", "YongIds", "YongLevelInc"
			}, null, null, null)
		}));
	}
}
