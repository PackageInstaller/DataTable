using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBotGameEntryInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBotGameEntryInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiBDb25maWdEYXRhQm90R2FtZUVudHJ5SW5mby5wcm90bxIUQmxhY2tKYWNr\r\n            LkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFE\r\n            ZWZpbmUucHJvdG8i7wgKGkNvbmZpZ0RhdGFCb3RHYW1lRW50cnlJbmZvEgoK\r\n            AklEGAIgASgFEhcKD0Rpc3BsYXlTZWFzb25JZBgDIAEoBRI/CgxHYW1lTW9k\r\n            ZVR5cGUYBCABKA4yKS5CbGFja0phY2suQ29uZmlnRGF0YS5Cb3RHYW1lR2Ft\r\n            ZU1vZGVUeXBlEhEKCVN0YXJ0VGltZRgFIAEoCRIZChFTdGFydEV4Y2hhbmdl\r\n            VGltZRgGIAEoCRIPCgdFbmRUaW1lGAcgASgJEhIKCkJvdFBvaW50SWQYCCAB\r\n            KAUSFQoNSW5pdEJvdFBvaW50cxgJIAEoBRITCgtEZW1vTGV2ZWxJRBgKIAEo\r\n            BRIVCg1CYXR0bGVTY2VuZUlkGAsgASgFEhsKE1Jld2FyZEJhdHRsZVNjZW5l\r\n            SWQYDCABKAUSQgoJU2NvcmVDYWxjGA0gASgOMi8uQmxhY2tKYWNrLkNvbmZp\r\n            Z0RhdGEuQm90R2FtZUJhdHRsZVNjb3JlRnVuVHlwZRJDChBCYXR0bGVSZXdh\r\n            cmRJbmZvGA4gAygLMikuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQm90QmF0dGxl\r\n            UmV3YXJkSW5mbxIWCg5NYXRjaFN0YWdlRGF5cxgPIAEoBRI7Cg5Kb2luQ29u\r\n            ZGl0aW9ucxgQIAMoCzIjLkJsYWNrSmFjay5Db25maWdEYXRhLkNvbmRpdGlv\r\n            bkluZm8SGQoRQXR0YWNrRm9tYXRpb25OdW0YESABKAUSEQoJSm9pbk1vZGVz\r\n            GBIgAygFEhIKCk1pc3Npb25JZHMYEyADKAUSFwoPQmF0dGxlU3RhZ2VEYXlz\r\n            GBQgASgFEhgKEEJhdHRsZU1pc3Npb25JZHMYFSADKAUSHAoUQm90RGlzdHJp\r\n            YnV0ZUdyb3VwSWQYFiABKAUSGQoRUmFua1Jld2FyZEdyb3VwSWQYFyABKAUS\r\n            FgoORGlzdHJpYnV0ZVR5cGUYGCABKAUSOAoGRVNUeXBlGBkgASgOMiguQmxh\r\n            Y2tKYWNrLkNvbmZpZ0RhdGEuRXF1aXBTZXBhcmF0b3JUeXBlEg4KBkJvc3NJ\r\n            ZBgaIAEoBRIiChpUaWFuRGlKb3VybmV5WmhhbkppUmVzUGF0aBgbIAEoCRIi\r\n            ChpUaWFuRGlKb3VybmV5RmVuSmluUmVzUGF0aBgcIAEoCRIUCgxCb3NzSWNv\r\n            blBhdGgYHSABKAkSFAoMS2lsbEVmZmVjdElkGB4gASgFEhoKElJlc2lkZW50\r\n            UmV3YXJkSW5mbxgfIAMoBRIWCg5BbGxvd2VkQ2hhcklkcxggIAMoBRIWCg5C\r\n            YXR0bGVGYUJhb0lkcxghIAMoBRIZChFCYXR0bGVGYUJhb1J1bGVJZBgiIAEo\r\n            BRIaChJCYXR0bGVGYUJhb0NhcnJ5SWQYIyABKAUSFwoPT3V0QmF0dGxlQm9z\r\n            c0lkGCQgASgFEiYKHlBvcHVsYXJpdHlSZXdhcmRNYWlsVGVtcGxhdGVJZBgl\r\n            IAEoBRISCgpOYW1lU3RyS2V5GCYgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBotGameEntryInfo), ConfigDataBotGameEntryInfo.Parser, new string[37]
			{
				"ID", "DisplaySeasonId", "GameModeType", "StartTime", "StartExchangeTime", "EndTime", "BotPointId", "InitBotPoints", "DemoLevelID", "BattleSceneId",
				"RewardBattleSceneId", "ScoreCalc", "BattleRewardInfo", "MatchStageDays", "JoinConditions", "AttackFomationNum", "JoinModes", "MissionIds", "BattleStageDays", "BattleMissionIds",
				"BotDistributeGroupId", "RankRewardGroupId", "DistributeType", "ESType", "BossId", "TianDiJourneyZhanJiResPath", "TianDiJourneyFenJinResPath", "BossIconPath", "KillEffectId", "ResidentRewardInfo",
				"AllowedCharIds", "BattleFaBaoIds", "BattleFaBaoRuleId", "BattleFaBaoCarryId", "OutBattleBossId", "PopularityRewardMailTemplateId", "NameStrKey"
			}, null, null, null)
		}));
	}
}
