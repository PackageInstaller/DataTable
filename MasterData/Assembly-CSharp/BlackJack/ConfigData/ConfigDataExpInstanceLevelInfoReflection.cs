using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataExpInstanceLevelInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataExpInstanceLevelInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiRDb25maWdEYXRhRXhwSW5zdGFuY2VMZXZlbEluZm8ucHJvdG8SFEJsYWNr\n            SmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJE\n            YXRhRGVmaW5lLnByb3RvIrEDCh5Db25maWdEYXRhRXhwSW5zdGFuY2VMZXZl\n            bEluZm8SCgoCSUQYAiABKAUSDAoETmFtZRgDIAEoCRIXCg9PcGVuUGxheWVy\n            TGV2ZWwYBCABKAUSFQoNRW5lcmd5U3VjY2VzcxgFIAEoBRISCgpFbmVyZ3lG\n            YWlsGAYgASgFEhkKEVRlYW1SZXRyZWF0RW5lcmd5GAcgASgFEhQKDE1vbnN0\n            ZXJMZXZlbBgIIAEoBRIVCg1CYXR0bGVTY2VuZUlkGAkgASgFEhkKEVRlYW1C\n            YXR0bGVTY2VuZUlkGAogASgFEgwKBEJ1ZmYYCyADKAUSEQoJUGxheWVyRXhw\n            GAwgASgFEg8KB0NoYXJFeHAYDSABKAUSDgoGRHJvcElkGA4gASgFEhMKC0Rh\n            aWx5RHJvcElkGA8gASgFEhkKEUZpcnN0UmV3YXJkRHJvcElkGBAgASgFEhYK\n            DlRlYW1QbHVzRHJvcElkGBEgASgFEhcKD1N3ZWVwUGx1c0Ryb3BJZBgSIAEo\n            BRIZChFOb3ZpY2VTcGVlZFJld2FyZBgTIAEoBRIQCghTdHJhdGVneRgUIAEo\n            CWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataExpInstanceLevelInfo), ConfigDataExpInstanceLevelInfo.Parser, new string[19]
			{
				"ID", "Name", "OpenPlayerLevel", "EnergySuccess", "EnergyFail", "TeamRetreatEnergy", "MonsterLevel", "BattleSceneId", "TeamBattleSceneId", "Buff",
				"PlayerExp", "CharExp", "DropId", "DailyDropId", "FirstRewardDropId", "TeamPlusDropId", "SweepPlusDropId", "NoviceSpeedReward", "Strategy"
			}, null, null, null)
		}));
	}
}
