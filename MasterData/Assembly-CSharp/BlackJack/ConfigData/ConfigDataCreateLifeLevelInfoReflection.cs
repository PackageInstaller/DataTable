using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCreateLifeLevelInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCreateLifeLevelInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiNDb25maWdEYXRhQ3JlYXRlTGlmZUxldmVsSW5mby5wcm90bxIUQmxhY2tK\n            YWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRh\n            dGFEZWZpbmUucHJvdG8iyQMKHUNvbmZpZ0RhdGFDcmVhdGVMaWZlTGV2ZWxJ\n            bmZvEgoKAklEGAIgASgFEgwKBE5hbWUYAyABKAkSEAoIUHJlTGV2ZWwYBCAB\n            KAUSFQoNRW5lcmd5U3VjY2VzcxgFIAEoBRISCgpFbmVyZ3lGYWlsGAYgASgF\n            EhkKEVRlYW1SZXRyZWF0RW5lcmd5GAcgASgFEhQKDE1vbnN0ZXJMZXZlbBgI\n            IAEoBRIQCghIYXJkRGVzYxgJIAEoCRIVCg1CYXR0bGVTY2VuZUlkGAogASgF\n            EhkKEVRlYW1CYXR0bGVTY2VuZUlkGAsgASgFEgwKBEJ1ZmYYDCADKAUSEQoJ\n            UGxheWVyRXhwGA0gASgFEg8KB0NoYXJFeHAYDiABKAUSDAoER29sZBgPIAEo\n            BRIOCgZEcm9wSWQYECABKAUSEwoLRGFpbHlEcm9wSWQYESABKAUSGQoRRmly\n            c3RSZXdhcmREcm9wSWQYEiABKAUSFgoOVGVhbVBsdXNEcm9wSWQYEyABKAUS\n            FwoPU3dlZXBQbHVzRHJvcElkGBQgASgFEhkKEU5vdmljZVNwZWVkUmV3YXJk\n            GBUgASgFEhAKCFN0cmF0ZWd5GBYgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCreateLifeLevelInfo), ConfigDataCreateLifeLevelInfo.Parser, new string[21]
			{
				"ID", "Name", "PreLevel", "EnergySuccess", "EnergyFail", "TeamRetreatEnergy", "MonsterLevel", "HardDesc", "BattleSceneId", "TeamBattleSceneId",
				"Buff", "PlayerExp", "CharExp", "Gold", "DropId", "DailyDropId", "FirstRewardDropId", "TeamPlusDropId", "SweepPlusDropId", "NoviceSpeedReward",
				"Strategy"
			}, null, null, null)
		}));
	}
}
