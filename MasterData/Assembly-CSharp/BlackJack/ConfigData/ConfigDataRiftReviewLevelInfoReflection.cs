using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataRiftReviewLevelInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataRiftReviewLevelInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiNDb25maWdEYXRhUmlmdFJldmlld0xldmVsSW5mby5wcm90bxIUQmxhY2tK\n            YWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRh\n            dGFEZWZpbmUucHJvdG8i8gIKHUNvbmZpZ0RhdGFSaWZ0UmV2aWV3TGV2ZWxJ\n            bmZvEgoKAklEGAIgASgFEhoKEkZpcnN0RW5lcmd5U3VjY2VzcxgDIAEoBRIV\n            Cg1FbmVyZ3lTdWNjZXNzGAQgASgFEhIKCkVuZXJneUZhaWwYBSABKAUSFQoN\n            QmF0dGxlU2NlbmVJZBgGIAEoBRIfChdGaXJzdENoYXJhY3RlckV4cFJld2Fy\n            ZBgHIAEoBRIaChJDaGFyYWN0ZXJFeHBSZXdhcmQYCCABKAUSHAoURmlyc3RQ\n            bGF5ZXJFeHBSZXdhcmQYCSABKAUSFwoPUGxheWVyRXhwUmV3YXJkGAogASgF\n            EhkKEUZpcnN0UmV3YXJkRHJvcElkGAsgASgFEj8KEkF0dGFja1RlYW1CdWZH\n            cmlkcxgMIAMoCzIjLkJsYWNrSmFjay5Db25maWdEYXRhLkNvbmZBY3RvclBv\n            c2USFwoPQXR0YWNrVGVhbUJ1ZklkGA0gASgFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataRiftReviewLevelInfo), ConfigDataRiftReviewLevelInfo.Parser, new string[12]
			{
				"ID", "FirstEnergySuccess", "EnergySuccess", "EnergyFail", "BattleSceneId", "FirstCharacterExpReward", "CharacterExpReward", "FirstPlayerExpReward", "PlayerExpReward", "FirstRewardDropId",
				"AttackTeamBufGrids", "AttackTeamBufId"
			}, null, null, null)
		}));
	}
}
