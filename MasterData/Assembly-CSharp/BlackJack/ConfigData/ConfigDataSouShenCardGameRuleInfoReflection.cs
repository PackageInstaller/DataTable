using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSouShenCardGameRuleInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSouShenCardGameRuleInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CidDb25maWdEYXRhU291U2hlbkNhcmRHYW1lUnVsZUluZm8ucHJvdG8SFEJs\n            YWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNT\n            dWJEYXRhRGVmaW5lLnByb3RvIqsECiFDb25maWdEYXRhU291U2hlbkNhcmRH\n            YW1lUnVsZUluZm8SCgoCSUQYAiABKAUSEQoJQ2FyZENvdW50GAMgASgFEhYK\n            DlByZXBhcmVUaW1lb3V0GAQgASgFEhMKC1R1cm5UaW1lb3V0GAUgASgFEhUK\n            DVJlbWluZFRpbWVvdXQYBiABKAUSEAoISW5pdENvc3QYByABKAUSDwoHTWF4\n            Q29zdBgIIAEoBRITCgtUdXJuQWRkQ29zdBgJIAEoBRIaChJGaXJzdEhhcmRD\n            YXJkQ291bnQYCiABKAUSGwoTU2Vjb25kSGFyZENhcmRDb3VudBgLIAEoBRIb\n            ChNTZWNvbmRIYXJkRXh0cmFDYXJkGAwgASgFEhUKDURyYXdDYXJkQ291bnQY\n            DSABKAUSFgoORHJhd0NhcmREYW1hZ2UYDiABKAUSGAoQSGFuZENhcmRNYXhD\n            b3VudBgPIAEoBRIaChJDaGFyYWN0ZXJDYXJkTGV2ZWwYECABKAUSFAoMRmF0\n            aWd1ZUJ1ZklkGBEgASgFEiAKGEF0a01vbnN0ZXJSZWZpbmVyQWN0b3JJZBgS\n            IAEoBRIgChhEZWZNb25zdGVyUmVmaW5lckFjdG9ySWQYEyABKAUSGwoTRmly\n            c3RUdXJuQWN0aW9uQ29zdBgUIAEoBRIbChNDaGFyYWN0ZXJDb3VudExpbWl0\n            GBUgASgFEhwKFEVhY2hUdXJuVXNlQ2FyZExpbWl0GBYgASgFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSouShenCardGameRuleInfo), ConfigDataSouShenCardGameRuleInfo.Parser, new string[21]
			{
				"ID", "CardCount", "PrepareTimeout", "TurnTimeout", "RemindTimeout", "InitCost", "MaxCost", "TurnAddCost", "FirstHardCardCount", "SecondHardCardCount",
				"SecondHardExtraCard", "DrawCardCount", "DrawCardDamage", "HandCardMaxCount", "CharacterCardLevel", "FatigueBufId", "AtkMonsterRefinerActorId", "DefMonsterRefinerActorId", "FirstTurnActionCost", "CharacterCountLimit",
				"EachTurnUseCardLimit"
			}, null, null, null)
		}));
	}
}
