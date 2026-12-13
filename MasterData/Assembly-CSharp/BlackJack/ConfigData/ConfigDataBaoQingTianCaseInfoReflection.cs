using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBaoQingTianCaseInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBaoQingTianCaseInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiNDb25maWdEYXRhQmFvUWluZ1RpYW5DYXNlSW5mby5wcm90bxIUQmxhY2tK\n            YWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRh\n            dGFEZWZpbmUucHJvdG8iwAIKHUNvbmZpZ0RhdGFCYW9RaW5nVGlhbkNhc2VJ\n            bmZvEgoKAklEGAIgASgFEjcKClVubG9ja0NvbmQYAyADKAsyIy5CbGFja0ph\n            Y2suQ29uZmlnRGF0YS5Db25kaXRpb25JbmZvEhUKDUJhdHRsZVNjZW5lSWQY\n            BCABKAUSFQoNQ2hhcmFjdGVyTGlzdBgFIAMoBRIXCg9QbGF5ZXJFeHBSZXdh\n            cmQYBiABKAUSFQoNQ2hhckV4cFJld2FyZBgHIAEoBRIVCg1FbmVyZ3lTdWNj\n            ZXNzGAggASgFEhQKDFJld2FyZERyb3BJZBgJIAEoBRIcChREaWFsb2dCZWZv\n            ckJhdHRsZWVJZBgKIAEoBRIbChNEaWFsb2dBZnRlckJhdHRsZUlkGAsgASgF\n            EhQKDEN1dEluVmlkZW9JRBgMIAEoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBaoQingTianCaseInfo), ConfigDataBaoQingTianCaseInfo.Parser, new string[11]
			{
				"ID", "UnlockCond", "BattleSceneId", "CharacterList", "PlayerExpReward", "CharExpReward", "EnergySuccess", "RewardDropId", "DialogBeforBattleeId", "DialogAfterBattleId",
				"CutInVideoID"
			}, null, null, null)
		}));
	}
}
