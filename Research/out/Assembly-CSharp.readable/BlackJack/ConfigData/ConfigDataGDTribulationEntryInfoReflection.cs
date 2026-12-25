using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataGDTribulationEntryInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataGDTribulationEntryInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiZDb25maWdEYXRhR0RUcmlidWxhdGlvbkVudHJ5SW5mby5wcm90bxIUQmxh\r\n            Y2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1\r\n            YkRhdGFEZWZpbmUucHJvdG8iqgYKIENvbmZpZ0RhdGFHRFRyaWJ1bGF0aW9u\r\n            RW50cnlJbmZvEgoKAklEGAIgASgFEhIKCklzUmVzaWRlbnQYAyABKAgSFAoM\r\n            S2lsbEVmZmVjdElkGAQgASgFEhIKCkFjdGl2aXR5SUQYBSABKAUSDwoHTGV2\r\n            ZWxkcxgGIAMoBRISCgpGYUJhb1NldHVwGAcgASgFEhAKCFNQSXRlbUlEGAgg\r\n            ASgFEhMKC1NQQ2hhclNldHVwGAkgASgFEhMKC1RyZWFzdXJlSWRzGAogAygF\r\n            EhkKEUJvc3NDcmVkaXRHcm91cElkGAsgASgFEh4KFlNlYW9uUmFua1Jld2Fy\r\n            ZEdyb3VwSUQYDCABKAUSQQoSQm9zc0JhdHRsZVJhbmtUeXBlGA0gASgOMiUu\r\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEuUmFua2luZ0xpc3RUeXBlEjgKBkVTVHlw\r\n            ZRgOIAEoDjIoLkJsYWNrSmFjay5Db25maWdEYXRhLkVxdWlwU2VwYXJhdG9y\r\n            VHlwZRIaChJUaWFuRGlKb3VybmV5SWNvbjEYDyABKAkSGgoSVGlhbkRpSm91\r\n            cm5leUljb24yGBAgASgJEkUKE0Nsb3VkVW5sb2NrSW5mb0xpc3QYESADKAsy\r\n            KC5CbGFja0phY2suQ29uZmlnRGF0YS5HRFRDbG91ZFVubG9ja0luZm8SEgoK\r\n            TWFwUmVzUGF0aBgSIAEoCRIWCg5Cb3NzTWFwUmVzUGF0aBgTIAEoCRIMCgRU\r\n            eXBlGBQgASgFEhQKDE1hcEZ4R3JvdXBJZBgVIAEoBRIeChZCb3NzQ2hhbGxl\r\n            bmdlRnhHcm91cElkGBYgASgFEhoKElNjZW5lM0RJdGVtR3JvdXBJZBgXIAEo\r\n            BRIWCg5EaWFsb2dCZWZvcmVJZBgYIAEoBRJAChNMZWFkZXJCdG5VbmxvY2tD\r\n            b25kGBkgAygLMiMuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQ29uZGl0aW9uSW5m\r\n            bxIRCglMZWFkZXJJZHMYGiADKAUSFwoPRGVmYXVsdExlYWRlcklkGBsgASgF\r\n            EhIKCk5hbWVTdHJLZXkYHCABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataGDTribulationEntryInfo), ConfigDataGDTribulationEntryInfo.Parser, new string[27]
			{
				"ID", "IsResident", "KillEffectId", "ActivityID", "Levelds", "FaBaoSetup", "SPItemID", "SPCharSetup", "TreasureIds", "BossCreditGroupId",
				"SeaonRankRewardGroupID", "BossBattleRankType", "ESType", "TianDiJourneyIcon1", "TianDiJourneyIcon2", "CloudUnlockInfoList", "MapResPath", "BossMapResPath", "Type", "MapFxGroupId",
				"BossChallengeFxGroupId", "Scene3DItemGroupId", "DialogBeforeId", "LeaderBtnUnlockCond", "LeaderIds", "DefaultLeaderId", "NameStrKey"
			}, null, null, null)
		}));
	}
}
