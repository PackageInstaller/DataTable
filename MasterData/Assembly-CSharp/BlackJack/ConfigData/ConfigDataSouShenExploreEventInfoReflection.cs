using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSouShenExploreEventInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSouShenExploreEventInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CidDb25maWdEYXRhU291U2hlbkV4cGxvcmVFdmVudEluZm8ucHJvdG8SFEJs\r\n            YWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNT\r\n            dWJEYXRhRGVmaW5lLnByb3RvIsMECiFDb25maWdEYXRhU291U2hlbkV4cGxv\r\n            cmVFdmVudEluZm8SCgoCSUQYAiABKAUSEgoKVmVyc2lvblRhZxgDIAEoBRJS\r\n            ChBVbmxvY2tDb25kaXRpb25zGAQgAygLMjguQmxhY2tKYWNrLkNvbmZpZ0Rh\r\n            dGEuU291U2hlbkV4cGxvcmVFdmVudFVubG9ja0NvbmRpdGlvbhIdChVBY3Rp\r\n            dmVGaXhlZFRpbWVFdmVudHMYBSADKAUSHgoWSXNGaW5pc2hBZnRlckZpeGVk\r\n            VGltZRgGIAEoCBIYChBEaXNhcHBlckV2ZW50SWRzGAcgAygFEgwKBEFyZWEY\r\n            CCABKAUSSQoLVHJpZ2dlclR5cGUYCSABKA4yNC5CbGFja0phY2suQ29uZmln\r\n            RGF0YS5Tb3VTaGVuRXhwbG9yZUV2ZW50VHJpZ2dlclR5cGUSDgoGUGFyYW0x\r\n            GAogASgFEg4KBlBhcmFtMhgLIAEoBRIOCgZQYXJhbTMYDCABKAUSDgoGUGFy\r\n            YW00GA0gASgFEhAKCElzTWFzdGVyGA4gASgIEg4KBlJld2FyZBgPIAEoBRIW\r\n            Cg5Db3N0RGF5UGVyaW9kcxgQIAEoBRIWCg5EaWFsb2dCZWZvcmVJZBgRIAEo\r\n            BRIVCg1EaWFsb2dBZnRlcklkGBIgASgFEhUKDUJ1YmJsZVJlc1BhdGgYEyAB\r\n            KAkSFAoMQWN0b3JSZXNQYXRoGBQgASgJEg4KBlNvcnRJZBgVIAEoBRISCgpO\r\n            YW1lU3RyS2V5GBYgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSouShenExploreEventInfo), ConfigDataSouShenExploreEventInfo.Parser, new string[21]
			{
				"ID", "VersionTag", "UnlockConditions", "ActiveFixedTimeEvents", "IsFinishAfterFixedTime", "DisapperEventIds", "Area", "TriggerType", "Param1", "Param2",
				"Param3", "Param4", "IsMaster", "Reward", "CostDayPeriods", "DialogBeforeId", "DialogAfterId", "BubbleResPath", "ActorResPath", "SortId",
				"NameStrKey"
			}, null, null, null)
		}));
	}
}
