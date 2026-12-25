using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataClimbTowerBattleEventInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataClimbTowerBattleEventInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CilDb25maWdEYXRhQ2xpbWJUb3dlckJhdHRsZUV2ZW50SW5mby5wcm90bxIU\r\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8a\r\n            E1N1YkRhdGFEZWZpbmUucHJvdG8izgEKI0NvbmZpZ0RhdGFDbGltYlRvd2Vy\r\n            QmF0dGxlRXZlbnRJbmZvEgoKAklEGAIgASgFEhUKDUJhdHRsZVNjZW5lSWQY\r\n            AyABKAUSFwoPUGxheWVyRXhwUmV3YXJkGAQgASgFEhUKDUNoYXJFeHBSZXdh\r\n            cmQYBSABKAUSFQoNRW5lcmd5U3VjY2VzcxgGIAEoBRITCgtGaXJzdFJld2Fy\r\n            ZBgHIAEoBRIUCgxOb3JtYWxSZXdhcmQYCCABKAUSEgoKTmFtZVN0cktleRgJ\r\n            IAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataClimbTowerBattleEventInfo), ConfigDataClimbTowerBattleEventInfo.Parser, new string[8] { "ID", "BattleSceneId", "PlayerExpReward", "CharExpReward", "EnergySuccess", "FirstReward", "NormalReward", "NameStrKey" }, null, null, null)
		}));
	}
}
