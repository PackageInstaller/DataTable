using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSouShenPVPConstInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSouShenPVPConstInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiNDb25maWdEYXRhU291U2hlblBWUENvbnN0SW5mby5wcm90bxIUQmxhY2tK\r\n            YWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRh\r\n            dGFEZWZpbmUucHJvdG8iyQQKHUNvbmZpZ0RhdGFTb3VTaGVuUFZQQ29uc3RJ\r\n            bmZvEgoKAklEGAIgASgFEhQKDFBWUFN0YXJ0RGF0ZRgDIAEoCRISCgpQVlBF\r\n            bmREYXRlGAQgASgJEjcKCk1hdGNoVGltZXMYBSADKAsyIy5CbGFja0phY2su\r\n            Q29uZmlnRGF0YS5NYXRjaFRpbWVJbmZvEhYKDmJhdHRsZVNjZW5lSWRzGAYg\r\n            AygFEhwKFEFsdGVyRWZmZWN0QmVnaW5UaW1lGAcgASgJEhoKEmFsdGVyRWZm\r\n            ZWN0R3JvdXBJZBgIIAEoBRIXCg9tYXRjaFN0ZXBTZWNvbmQYCSABKAUSFAoM\r\n            bWF0Y2hXYWl0TWF4GAogASgFEhgKEFdlZWtGaXJzdFdpbkRhdGUYCyABKAkS\r\n            GgoSd2Vla0ZpcnN0V2luUmV3YXJkGAwgASgFEhoKEndlZWtGaXJzdFdpbk1h\r\n            aWxJZBgNIAEoBRIVCg1yZXBvcnRTYXZlTWF4GA4gASgFEhYKDkxvYWRpbmdU\r\n            aW1lb3V0GA8gASgFEhgKEEZvcm1hdGlvblRpbWVvdXQYECABKAUSGAoQVGVh\r\n            bUlucHV0VGltZW91dBgRIAEoBRIcChRUZWFtSW5wdXRGaXJlVGltZW91dBgS\r\n            IAEoBRIWCg5BdXRvQWN0aW9uVGltZRgTIAEoBRIZChFNYXhPZmZsaW5lVGlt\r\n            ZW91dBgUIAEoBRIZChFEZXNjcmlwdGlvblN0cktleRgVIAEoCRIXCg9NYXRj\r\n            aERlc2NTdHJLZXkYFiABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSouShenPVPConstInfo), ConfigDataSouShenPVPConstInfo.Parser, new string[21]
			{
				"ID", "PVPStartDate", "PVPEndDate", "MatchTimes", "battleSceneIds", "AlterEffectBeginTime", "alterEffectGroupId", "matchStepSecond", "matchWaitMax", "WeekFirstWinDate",
				"weekFirstWinReward", "weekFirstWinMailId", "reportSaveMax", "LoadingTimeout", "FormationTimeout", "TeamInputTimeout", "TeamInputFireTimeout", "AutoActionTime", "MaxOfflineTimeout", "DescriptionStrKey",
				"MatchDescStrKey"
			}, null, null, null)
		}));
	}
}
