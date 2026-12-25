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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch1Db25maWdEYXRhUmlmdExldmVsSW5mby5wcm90bxIUQmxhY2tKYWNrLkNv\r\n            bmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFEZWZp\r\n            bmUucHJvdG8i1gIKF0NvbmZpZ0RhdGFSaWZ0TGV2ZWxJbmZvEgoKAklEGAIg\r\n            ASgFEhUKDUNoYWxsZW5nZU51bXMYAyABKAUSGgoSRmlyc3RFbmVyZ3lTdWNj\r\n            ZXNzGAQgASgFEhUKDUVuZXJneVN1Y2Nlc3MYBSABKAUSEgoKRW5lcmd5RmFp\r\n            bBgGIAEoBRIVCg1CYXR0bGVTY2VuZUlkGAcgASgFEhcKD0RlZmF1bHROcGNM\r\n            ZXZlbBgIIAEoBRIfChdGaXJzdENoYXJhY3RlckV4cFJld2FyZBgJIAEoBRIa\r\n            ChJDaGFyYWN0ZXJFeHBSZXdhcmQYCiABKAUSEgoKUmFpZFJld2FyZBgLIAEo\r\n            BRIOCgZEcm9wSWQYDCABKAUSGQoRTm92aWNlU3BlZWRSZXdhcmQYDSABKAUS\r\n            DwoHWW9uZ0lkcxgOIAMoBRIUCgxZb25nTGV2ZWxJbmMYDyABKAViBnByb3Rv\r\n            Mw=="), new FileDescriptor[2]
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
