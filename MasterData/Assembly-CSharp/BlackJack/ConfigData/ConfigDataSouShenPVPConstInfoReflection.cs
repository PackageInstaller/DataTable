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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiNDb25maWdEYXRhU291U2hlblBWUENvbnN0SW5mby5wcm90bxIUQmxhY2tK\n            YWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRh\n            dGFEZWZpbmUucHJvdG8iyQQKHUNvbmZpZ0RhdGFTb3VTaGVuUFZQQ29uc3RJ\n            bmZvEgoKAklEGAIgASgFEhQKDFBWUFN0YXJ0RGF0ZRgDIAEoCRISCgpQVlBF\n            bmREYXRlGAQgASgJEjcKCk1hdGNoVGltZXMYBSADKAsyIy5CbGFja0phY2su\n            Q29uZmlnRGF0YS5NYXRjaFRpbWVJbmZvEhYKDmJhdHRsZVNjZW5lSWRzGAYg\n            AygFEhwKFEFsdGVyRWZmZWN0QmVnaW5UaW1lGAcgASgJEhoKEmFsdGVyRWZm\n            ZWN0R3JvdXBJZBgIIAEoBRIXCg9tYXRjaFN0ZXBTZWNvbmQYCSABKAUSFAoM\n            bWF0Y2hXYWl0TWF4GAogASgFEhgKEFdlZWtGaXJzdFdpbkRhdGUYCyABKAkS\n            GgoSd2Vla0ZpcnN0V2luUmV3YXJkGAwgASgFEhoKEndlZWtGaXJzdFdpbk1h\n            aWxJZBgNIAEoBRIVCg1yZXBvcnRTYXZlTWF4GA4gASgFEhYKDkxvYWRpbmdU\n            aW1lb3V0GA8gASgFEhgKEEZvcm1hdGlvblRpbWVvdXQYECABKAUSGAoQVGVh\n            bUlucHV0VGltZW91dBgRIAEoBRIcChRUZWFtSW5wdXRGaXJlVGltZW91dBgS\n            IAEoBRIWCg5BdXRvQWN0aW9uVGltZRgTIAEoBRIZChFNYXhPZmZsaW5lVGlt\n            ZW91dBgUIAEoBRIZChFEZXNjcmlwdGlvblN0cktleRgVIAEoCRIXCg9NYXRj\n            aERlc2NTdHJLZXkYFiABKAliBnByb3RvMw=="), new FileDescriptor[2]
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
