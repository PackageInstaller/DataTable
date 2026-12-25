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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiNDb25maWdEYXRhQmFvUWluZ1RpYW5DYXNlSW5mby5wcm90bxIUQmxhY2tK\r\n            YWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRh\r\n            dGFEZWZpbmUucHJvdG8iwAIKHUNvbmZpZ0RhdGFCYW9RaW5nVGlhbkNhc2VJ\r\n            bmZvEgoKAklEGAIgASgFEjcKClVubG9ja0NvbmQYAyADKAsyIy5CbGFja0ph\r\n            Y2suQ29uZmlnRGF0YS5Db25kaXRpb25JbmZvEhUKDUJhdHRsZVNjZW5lSWQY\r\n            BCABKAUSFQoNQ2hhcmFjdGVyTGlzdBgFIAMoBRIXCg9QbGF5ZXJFeHBSZXdh\r\n            cmQYBiABKAUSFQoNQ2hhckV4cFJld2FyZBgHIAEoBRIVCg1FbmVyZ3lTdWNj\r\n            ZXNzGAggASgFEhQKDFJld2FyZERyb3BJZBgJIAEoBRIcChREaWFsb2dCZWZv\r\n            ckJhdHRsZWVJZBgKIAEoBRIbChNEaWFsb2dBZnRlckJhdHRsZUlkGAsgASgF\r\n            EhQKDEN1dEluVmlkZW9JRBgMIAEoBWIGcHJvdG8z"), new FileDescriptor[2]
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
