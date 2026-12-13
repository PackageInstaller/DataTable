using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBossChallengeExLevelInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBossChallengeExLevelInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CihDb25maWdEYXRhQm9zc0NoYWxsZW5nZUV4TGV2ZWxJbmZvLnByb3RvEhRC\r\n            bGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoT\r\n            U3ViRGF0YURlZmluZS5wcm90byK5BAoiQ29uZmlnRGF0YUJvc3NDaGFsbGVu\r\n            Z2VFeExldmVsSW5mbxIKCgJJRBgCIAEoBRIZChFSZWNvbW1hbmRQcm9wZXJ0\r\n            eRgDIAMoBRIVCg1CYXR0bGVTY2VuZUlEGAQgASgFEhUKDVNob3dNb25zdGVy\r\n            SWQYBSABKAUSFgoOU2hvd01vbnN0ZXJQb3MYBiABKAkSEQoJTG9vcFN0YWdl\r\n            GAcgASgIEhUKDUVuZXJneVN1Y2Nlc3MYCCABKAUSEQoJUGxheWVyRXhwGAkg\r\n            ASgFEhMKC1N3ZWVwRHJvcElkGAogASgFEhoKElNob3dNb25zdGVyUHJvcElt\r\n            ZxgLIAEoCRIWCg5TaG93TGV2ZWxCZ0ltZxgMIAEoCRI0CgtBY3RvclNpZ25J\r\n            ZBgNIAEoDjIfLkJsYWNrSmFjay5Db25maWdEYXRhLkFjdG9yU2lnbhJBCglM\r\n            ZXZlbFR5cGUYDiABKA4yLi5CbGFja0phY2suQ29uZmlnRGF0YS5Cb3NzQ2hh\r\n            bGxlbmdlRXhMZXZlbFR5cGUSFwoPTGV2ZWxEaWZmaWN1bHR5GA8gASgFEhMK\r\n            C0FmZml4SWRMaXN0GBAgAygFEg0KBUxldmVsGBEgASgFEhYKDlJlY29tbWFu\r\n            ZFBvd2VyGBIgASgFEhkKEUZpcnN0UmV3YXJkRHJvcElkGBMgASgFEg4KBkRy\r\n            b3BJZBgUIAEoBRITCgtFbnZpcm9ubWVudBgVIAEoCRISCgpOYW1lU3RyS2V5\r\n            GBYgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBossChallengeExLevelInfo), ConfigDataBossChallengeExLevelInfo.Parser, new string[21]
			{
				"ID", "RecommandProperty", "BattleSceneID", "ShowMonsterId", "ShowMonsterPos", "LoopStage", "EnergySuccess", "PlayerExp", "SweepDropId", "ShowMonsterPropImg",
				"ShowLevelBgImg", "ActorSignId", "LevelType", "LevelDifficulty", "AffixIdList", "Level", "RecommandPower", "FirstRewardDropId", "DropId", "Environment",
				"NameStrKey"
			}, null, null, null)
		}));
	}
}
