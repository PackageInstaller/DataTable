using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSwordCompetitionBattleInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSwordCompetitionBattleInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CipDb25maWdEYXRhU3dvcmRDb21wZXRpdGlvbkJhdHRsZUluZm8ucHJvdG8S\n            FEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3Rv\n            GhNTdWJEYXRhRGVmaW5lLnByb3RvItACCiRDb25maWdEYXRhU3dvcmRDb21w\n            ZXRpdGlvbkJhdHRsZUluZm8SCgoCSUQYAiABKAUSGgoSRmlyc3RFbmVyZ3lT\n            dWNjZXNzGAMgASgFEhUKDUVuZXJneVN1Y2Nlc3MYBCABKAUSEgoKRW5lcmd5\n            RmFpbBgFIAEoBRIVCg1CYXR0bGVTY2VuZUlkGAYgASgFEhwKFEZpcnN0UGxh\n            eWVyRXhwUmV3YXJkGAcgASgFEhcKD1BsYXllckV4cFJld2FyZBgIIAEoBRIf\n            ChdGaXJzdENoYXJhY3RlckV4cFJld2FyZBgJIAEoBRIaChJDaGFyYWN0ZXJF\n            eHBSZXdhcmQYCiABKAUSEwoLRmlyc3REcm9wSWQYCyABKAUSDgoGRHJvcElk\n            GAwgASgFEg8KB1lvbmdJZHMYDSADKAUSFAoMWW9uZ0xldmVsSW5jGA4gASgF\n            YgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSwordCompetitionBattleInfo), ConfigDataSwordCompetitionBattleInfo.Parser, new string[13]
			{
				"ID", "FirstEnergySuccess", "EnergySuccess", "EnergyFail", "BattleSceneId", "FirstPlayerExpReward", "PlayerExpReward", "FirstCharacterExpReward", "CharacterExpReward", "FirstDropId",
				"DropId", "YongIds", "YongLevelInc"
			}, null, null, null)
		}));
	}
}
