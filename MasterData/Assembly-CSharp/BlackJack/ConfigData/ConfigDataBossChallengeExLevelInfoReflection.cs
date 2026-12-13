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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CihDb25maWdEYXRhQm9zc0NoYWxsZW5nZUV4TGV2ZWxJbmZvLnByb3RvEhRC\n            bGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoT\n            U3ViRGF0YURlZmluZS5wcm90byK5BAoiQ29uZmlnRGF0YUJvc3NDaGFsbGVu\n            Z2VFeExldmVsSW5mbxIKCgJJRBgCIAEoBRIZChFSZWNvbW1hbmRQcm9wZXJ0\n            eRgDIAMoBRIVCg1CYXR0bGVTY2VuZUlEGAQgASgFEhUKDVNob3dNb25zdGVy\n            SWQYBSABKAUSFgoOU2hvd01vbnN0ZXJQb3MYBiABKAkSEQoJTG9vcFN0YWdl\n            GAcgASgIEhUKDUVuZXJneVN1Y2Nlc3MYCCABKAUSEQoJUGxheWVyRXhwGAkg\n            ASgFEhMKC1N3ZWVwRHJvcElkGAogASgFEhoKElNob3dNb25zdGVyUHJvcElt\n            ZxgLIAEoCRIWCg5TaG93TGV2ZWxCZ0ltZxgMIAEoCRI0CgtBY3RvclNpZ25J\n            ZBgNIAEoDjIfLkJsYWNrSmFjay5Db25maWdEYXRhLkFjdG9yU2lnbhJBCglM\n            ZXZlbFR5cGUYDiABKA4yLi5CbGFja0phY2suQ29uZmlnRGF0YS5Cb3NzQ2hh\n            bGxlbmdlRXhMZXZlbFR5cGUSFwoPTGV2ZWxEaWZmaWN1bHR5GA8gASgFEhMK\n            C0FmZml4SWRMaXN0GBAgAygFEg0KBUxldmVsGBEgASgFEhYKDlJlY29tbWFu\n            ZFBvd2VyGBIgASgFEhkKEUZpcnN0UmV3YXJkRHJvcElkGBMgASgFEg4KBkRy\n            b3BJZBgUIAEoBRITCgtFbnZpcm9ubWVudBgVIAEoCRISCgpOYW1lU3RyS2V5\n            GBYgASgJYgZwcm90bzM="), new FileDescriptor[2]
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
