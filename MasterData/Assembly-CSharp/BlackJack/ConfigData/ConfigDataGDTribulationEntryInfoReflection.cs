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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiZDb25maWdEYXRhR0RUcmlidWxhdGlvbkVudHJ5SW5mby5wcm90bxIUQmxh\n            Y2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1\n            YkRhdGFEZWZpbmUucHJvdG8iqgYKIENvbmZpZ0RhdGFHRFRyaWJ1bGF0aW9u\n            RW50cnlJbmZvEgoKAklEGAIgASgFEhIKCklzUmVzaWRlbnQYAyABKAgSFAoM\n            S2lsbEVmZmVjdElkGAQgASgFEhIKCkFjdGl2aXR5SUQYBSABKAUSDwoHTGV2\n            ZWxkcxgGIAMoBRISCgpGYUJhb1NldHVwGAcgASgFEhAKCFNQSXRlbUlEGAgg\n            ASgFEhMKC1NQQ2hhclNldHVwGAkgASgFEhMKC1RyZWFzdXJlSWRzGAogAygF\n            EhkKEUJvc3NDcmVkaXRHcm91cElkGAsgASgFEh4KFlNlYW9uUmFua1Jld2Fy\n            ZEdyb3VwSUQYDCABKAUSQQoSQm9zc0JhdHRsZVJhbmtUeXBlGA0gASgOMiUu\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEuUmFua2luZ0xpc3RUeXBlEjgKBkVTVHlw\n            ZRgOIAEoDjIoLkJsYWNrSmFjay5Db25maWdEYXRhLkVxdWlwU2VwYXJhdG9y\n            VHlwZRIaChJUaWFuRGlKb3VybmV5SWNvbjEYDyABKAkSGgoSVGlhbkRpSm91\n            cm5leUljb24yGBAgASgJEkUKE0Nsb3VkVW5sb2NrSW5mb0xpc3QYESADKAsy\n            KC5CbGFja0phY2suQ29uZmlnRGF0YS5HRFRDbG91ZFVubG9ja0luZm8SEgoK\n            TWFwUmVzUGF0aBgSIAEoCRIWCg5Cb3NzTWFwUmVzUGF0aBgTIAEoCRIMCgRU\n            eXBlGBQgASgFEhQKDE1hcEZ4R3JvdXBJZBgVIAEoBRIeChZCb3NzQ2hhbGxl\n            bmdlRnhHcm91cElkGBYgASgFEhoKElNjZW5lM0RJdGVtR3JvdXBJZBgXIAEo\n            BRIWCg5EaWFsb2dCZWZvcmVJZBgYIAEoBRJAChNMZWFkZXJCdG5VbmxvY2tD\n            b25kGBkgAygLMiMuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQ29uZGl0aW9uSW5m\n            bxIRCglMZWFkZXJJZHMYGiADKAUSFwoPRGVmYXVsdExlYWRlcklkGBsgASgF\n            EhIKCk5hbWVTdHJLZXkYHCABKAliBnByb3RvMw=="), new FileDescriptor[2]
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
