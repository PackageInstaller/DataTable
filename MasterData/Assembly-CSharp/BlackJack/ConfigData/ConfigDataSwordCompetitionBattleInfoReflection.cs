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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CipDb25maWdEYXRhU3dvcmRDb21wZXRpdGlvbkJhdHRsZUluZm8ucHJvdG8S\r\n            FEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3Rv\r\n            GhNTdWJEYXRhRGVmaW5lLnByb3RvItACCiRDb25maWdEYXRhU3dvcmRDb21w\r\n            ZXRpdGlvbkJhdHRsZUluZm8SCgoCSUQYAiABKAUSGgoSRmlyc3RFbmVyZ3lT\r\n            dWNjZXNzGAMgASgFEhUKDUVuZXJneVN1Y2Nlc3MYBCABKAUSEgoKRW5lcmd5\r\n            RmFpbBgFIAEoBRIVCg1CYXR0bGVTY2VuZUlkGAYgASgFEhwKFEZpcnN0UGxh\r\n            eWVyRXhwUmV3YXJkGAcgASgFEhcKD1BsYXllckV4cFJld2FyZBgIIAEoBRIf\r\n            ChdGaXJzdENoYXJhY3RlckV4cFJld2FyZBgJIAEoBRIaChJDaGFyYWN0ZXJF\r\n            eHBSZXdhcmQYCiABKAUSEwoLRmlyc3REcm9wSWQYCyABKAUSDgoGRHJvcElk\r\n            GAwgASgFEg8KB1lvbmdJZHMYDSADKAUSFAoMWW9uZ0xldmVsSW5jGA4gASgF\r\n            YgZwcm90bzM="), new FileDescriptor[2]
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
