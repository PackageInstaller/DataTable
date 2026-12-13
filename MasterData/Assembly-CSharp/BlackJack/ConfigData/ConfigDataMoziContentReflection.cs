using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataMoziContentReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataMoziContentReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            ChtDb25maWdEYXRhTW96aUNvbnRlbnQucHJvdG8SFEJsYWNrSmFjay5Db25m\n            aWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRhRGVmaW5l\n            LnByb3RvIr8DChVDb25maWdEYXRhTW96aUNvbnRlbnQSCgoCSUQYAiABKAUS\n            LAoEVHlwZRgDIAEoDjIeLkJsYWNrSmFjay5Db25maWdEYXRhLk1vemlUeXBl\n            EhIKCkFjdGl2aXR5SWQYBCABKAUSFAoMTGV2ZWxTdGFydElkGAUgASgFEhIK\n            CkRhaWx5VGltZXMYBiABKAUSEgoKQm9zc1VubG9jaxgHIAEoBRIcChREaWFs\n            b2dCZWZvcmVBY3Rpdml0eRgIIAEoBRIdChVEaWFsb2dCZWZvcmVBY3Rpdml0\n            eTIYCSABKAUSDQoFVmlkZW8YCiABKAUSDQoFU3BpbmUYCyABKAUSCwoDQkdN\n            GAwgASgJEhIKCk5hbWVTdHJLZXkYDSABKAkSKQohTW96aUJhdHRsZVNlY3Rp\n            b25VbmxvY2tEZXNjU3RyS2V5GA4gASgJEiAKGE1vemlCb3NzVW5sb2NrRGVz\n            Y1N0cktleRgPIAEoCRIXCg9Db3JlVGl0bGVTdHJLZXkYECABKAkSGAoQU2tp\n            bGxUaXRsZVN0cktleRgRIAEoCRIeChZNaXNzaW9uUmV3YXJkVGlwU3RyS2V5\n            GBIgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataMoziContent), ConfigDataMoziContent.Parser, new string[17]
			{
				"ID", "Type", "ActivityId", "LevelStartId", "DailyTimes", "BossUnlock", "DialogBeforeActivity", "DialogBeforeActivity2", "Video", "Spine",
				"BGM", "NameStrKey", "MoziBattleSectionUnlockDescStrKey", "MoziBossUnlockDescStrKey", "CoreTitleStrKey", "SkillTitleStrKey", "MissionRewardTipStrKey"
			}, null, null, null)
		}));
	}
}
