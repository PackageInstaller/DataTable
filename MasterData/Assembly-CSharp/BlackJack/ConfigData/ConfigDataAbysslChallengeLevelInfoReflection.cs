using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataAbysslChallengeLevelInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataAbysslChallengeLevelInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CihDb25maWdEYXRhQWJ5c3NsQ2hhbGxlbmdlTGV2ZWxJbmZvLnByb3RvEhRC\n            bGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoT\n            U3ViRGF0YURlZmluZS5wcm90byKZBAoiQ29uZmlnRGF0YUFieXNzbENoYWxs\n            ZW5nZUxldmVsSW5mbxIKCgJJRBgCIAEoBRJACg1DaGFsbGVuZ2VUeXBlGAMg\n            ASgOMikuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQWJ5c3NsQ2hhbGxlbmdlVHlw\n            ZRI3CgpDb25kaXRpb25zGAQgAygLMiMuQmxhY2tKYWNrLkNvbmZpZ0RhdGEu\n            Q29uZGl0aW9uSW5mbxIUCgxNb25zdGVyTGV2ZWwYBSABKAUSEQoJUGxheWVy\n            RXhwGAYgASgFEg8KB0NoYXJFeHAYByABKAUSDgoGRW5lcmd5GAggASgFEhYK\n            DlN3ZWVwUGxheWVyRXhwGAkgASgFEhMKC1N3ZWVwRW5lcmd5GAogASgFEhUK\n            DUJhdHRsZVNjZW5lSWQYCyABKAUSOQoQTW9uc3RlclNpZ25BY3RvchgMIAMo\n            DjIfLkJsYWNrSmFjay5Db25maWdEYXRhLkFjdG9yU2lnbhI4CgZFU1R5cGUY\n            DSABKA4yKC5CbGFja0phY2suQ29uZmlnRGF0YS5FcXVpcFNlcGFyYXRvclR5\n            cGUSEAoISXRlbUljb24YDiABKAkSEwoLU3BpbmVDaGFySWQYDyABKAUSFwoP\n            RHJvcFNvdWxHcm91cElEGBAgASgFEhUKDURhbWFnZUdyb3VwSWQYESABKAUS\n            EgoKTmFtZVN0cktleRgSIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataAbysslChallengeLevelInfo), ConfigDataAbysslChallengeLevelInfo.Parser, new string[17]
			{
				"ID", "ChallengeType", "Conditions", "MonsterLevel", "PlayerExp", "CharExp", "Energy", "SweepPlayerExp", "SweepEnergy", "BattleSceneId",
				"MonsterSignActor", "ESType", "ItemIcon", "SpineCharId", "DropSoulGroupID", "DamageGroupId", "NameStrKey"
			}, null, null, null)
		}));
	}
}
