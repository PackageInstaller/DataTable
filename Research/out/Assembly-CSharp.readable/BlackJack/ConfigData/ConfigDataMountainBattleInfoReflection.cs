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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiJDb25maWdEYXRhTW91bnRhaW5CYXR0bGVJbmZvLnByb3RvEhRCbGFja0ph\r\n            Y2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0\r\n            YURlZmluZS5wcm90byKjBQocQ29uZmlnRGF0YU1vdW50YWluQmF0dGxlSW5m\r\n            bxIKCgJJRBgCIAEoBRINCgVHcm91cBgDIAEoBRI6CgRUeXBlGAQgASgOMiwu\r\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEuTW91bnRhaW5CYXR0bGVOb2RlVHlwZRIt\r\n            CgZCYXR0bGUYBSADKAsyHS5CbGFja0phY2suQ29uZmlnRGF0YS5JbnRQYWly\r\n            EjQKDUJhdHRsZUFzc2lzdHMYBiADKAsyHS5CbGFja0phY2suQ29uZmlnRGF0\r\n            YS5JbnRQYWlyEjMKDEJhdHRsZWxQb3dlchgHIAMoCzIdLkJsYWNrSmFjay5D\r\n            b25maWdEYXRhLkludFBhaXISFAoMVHJpZ2dlclJhdGlvGAggASgFEhUKDUFu\r\n            Z3J5QXNzaXN0SWQYCSABKAUSEwoLRGlhbG9nRXZlbnQYCiABKAUSFgoORGlh\r\n            bG9nQmVmb3JlSWQYCyABKAUSFQoNRGlhbG9nQWZ0ZXJJZBgMIAEoBRIXCg9Q\r\n            bGF5ZXJFeHBSZXdhcmQYDSABKAUSFQoNQ2hhckV4cFJld2FyZBgOIAEoBRIV\r\n            Cg1FbmVyZ3lTdWNjZXNzGA8gASgFEhIKCkVuZXJneUZhaWwYECABKAUSEwoL\r\n            Q2hhcmFjdGVySUQYESABKAUSDwoHTW9kZWxJZBgSIAEoBRI+CghHYXRlVHlw\r\n            ZRgTIAEoDjIsLkJsYWNrSmFjay5Db25maWdEYXRhLk1vdW50YWluQmF0dGxl\r\n            R2F0ZVR5cGUSGwoTRGlhbG9nRXh0b3J0U3VjY2VzcxgUIAEoBRIYChBEaWFs\r\n            b2dFeHRvcnRGYWlsGBUgASgFEhUKDURpYWxvZ1J1bkF3YXkYFiABKAUSEgoK\r\n            TmFtZVN0cktleRgXIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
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
