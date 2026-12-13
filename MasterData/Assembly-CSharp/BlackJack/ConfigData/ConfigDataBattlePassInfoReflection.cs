using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBattlePassInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBattlePassInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ch5Db25maWdEYXRhQmF0dGxlUGFzc0luZm8ucHJvdG8SFEJsYWNrSmFjay5D\n            b25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRhRGVm\n            aW5lLnByb3RvIrsFChhDb25maWdEYXRhQmF0dGxlUGFzc0luZm8SCgoCSUQY\n            AiABKAUSGAoQTm9ybWFsQWN0aXZhdGlvbhgDIAEoBRIZChFBZHZhbmNlQWN0\n            aXZpdGlvbhgEIAEoBRIfChdEaWZmZW5jZVByaWNlQWN0aXZpdGlvbhgFIAEo\n            BRI/ChdBZHZhbmNlQWN0aXZpdGlvblJld2FyZBgGIAMoCzIeLkJsYWNrSmFj\n            ay5Db25maWdEYXRhLkl0ZW1JbmZvEhYKDkNhbkJ1eU1heExldmVsGAcgASgF\n            EhAKCExldmVsTWF4GAggASgFEhAKCEV4dHJhRXhwGAkgASgFEhkKEUV4dHJh\n            Tm9ybWFsUmV3YXJkGAogASgFEhoKEkV4dHJhQWR2YW5jZVJld2FyZBgLIAEo\n            BRISCgpBY3Rpdml0eUlkGAwgASgFEhQKDFdlZWtFeHBMaW1pdBgNIAEoBRIT\n            CgtNaXNzaW9uTGlzdBgOIAMoBRIUCgxSZXdhcmRNYWlsSWQYDyABKAUSGgoS\n            RnJlZUFjdGl2YXRpb25JY29uGBAgASgJEh4KFk5vcm1hbEFjdGl2YXRpb25T\n            aG93SUQYESABKAUSHwoXQWR2YW5jZUFjdGl2YXRpb25TaG93SUQYEiABKAUS\n            JQodRGlmZmVuY2VQcmljZUFjdGl2aXRpb25TaG93SUQYEyABKAUSFwoPUmV3\n            YXJkUXVhbnRTaG93GBQgASgFEhQKDFJld2FyZEl0ZW1JZBgVIAEoBRIZChFS\n            ZXdhcmRTa2luSXRlbUlkcxgWIAMoBRIXCg9SZXdhcmRTcGluZVBhdGgYFyAB\n            KAkSDQoFVm9pY2UYGCABKAkSEAoIU3BpbmVQb3MYGSADKAUSEgoKTmFtZVN0\n            cktleRgaIAEoCRIYChBSZXdhcmROYW1lU3RyS2V5GBsgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBattlePassInfo), ConfigDataBattlePassInfo.Parser, new string[26]
			{
				"ID", "NormalActivation", "AdvanceActivition", "DiffencePriceActivition", "AdvanceActivitionReward", "CanBuyMaxLevel", "LevelMax", "ExtraExp", "ExtraNormalReward", "ExtraAdvanceReward",
				"ActivityId", "WeekExpLimit", "MissionList", "RewardMailId", "FreeActivationIcon", "NormalActivationShowID", "AdvanceActivationShowID", "DiffencePriceActivitionShowID", "RewardQuantShow", "RewardItemId",
				"RewardSkinItemIds", "RewardSpinePath", "Voice", "SpinePos", "NameStrKey", "RewardNameStrKey"
			}, null, null, null)
		}));
	}
}
