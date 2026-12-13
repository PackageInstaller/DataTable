using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataMountainBattleInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataMountainBattleInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiJDb25maWdEYXRhTW91bnRhaW5CYXR0bGVJbmZvLnByb3RvEhRCbGFja0ph\n            Y2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0\n            YURlZmluZS5wcm90byKjBQocQ29uZmlnRGF0YU1vdW50YWluQmF0dGxlSW5m\n            bxIKCgJJRBgCIAEoBRINCgVHcm91cBgDIAEoBRI6CgRUeXBlGAQgASgOMiwu\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEuTW91bnRhaW5CYXR0bGVOb2RlVHlwZRIt\n            CgZCYXR0bGUYBSADKAsyHS5CbGFja0phY2suQ29uZmlnRGF0YS5JbnRQYWly\n            EjQKDUJhdHRsZUFzc2lzdHMYBiADKAsyHS5CbGFja0phY2suQ29uZmlnRGF0\n            YS5JbnRQYWlyEjMKDEJhdHRsZWxQb3dlchgHIAMoCzIdLkJsYWNrSmFjay5D\n            b25maWdEYXRhLkludFBhaXISFAoMVHJpZ2dlclJhdGlvGAggASgFEhUKDUFu\n            Z3J5QXNzaXN0SWQYCSABKAUSEwoLRGlhbG9nRXZlbnQYCiABKAUSFgoORGlh\n            bG9nQmVmb3JlSWQYCyABKAUSFQoNRGlhbG9nQWZ0ZXJJZBgMIAEoBRIXCg9Q\n            bGF5ZXJFeHBSZXdhcmQYDSABKAUSFQoNQ2hhckV4cFJld2FyZBgOIAEoBRIV\n            Cg1FbmVyZ3lTdWNjZXNzGA8gASgFEhIKCkVuZXJneUZhaWwYECABKAUSEwoL\n            Q2hhcmFjdGVySUQYESABKAUSDwoHTW9kZWxJZBgSIAEoBRI+CghHYXRlVHlw\n            ZRgTIAEoDjIsLkJsYWNrSmFjay5Db25maWdEYXRhLk1vdW50YWluQmF0dGxl\n            R2F0ZVR5cGUSGwoTRGlhbG9nRXh0b3J0U3VjY2VzcxgUIAEoBRIYChBEaWFs\n            b2dFeHRvcnRGYWlsGBUgASgFEhUKDURpYWxvZ1J1bkF3YXkYFiABKAUSEgoK\n            TmFtZVN0cktleRgXIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataMountainBattleInfo), ConfigDataMountainBattleInfo.Parser, new string[22]
			{
				"ID", "Group", "Type", "Battle", "BattleAssists", "BattlelPower", "TriggerRatio", "AngryAssistId", "DialogEvent", "DialogBeforeId",
				"DialogAfterId", "PlayerExpReward", "CharExpReward", "EnergySuccess", "EnergyFail", "CharacterID", "ModelId", "GateType", "DialogExtortSuccess", "DialogExtortFail",
				"DialogRunAway", "NameStrKey"
			}, null, null, null)
		}));
	}
}
