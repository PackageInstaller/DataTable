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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChtDb25maWdEYXRhTW96aUNvbnRlbnQucHJvdG8SFEJsYWNrSmFjay5Db25m\r\n            aWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRhRGVmaW5l\r\n            LnByb3RvIr8DChVDb25maWdEYXRhTW96aUNvbnRlbnQSCgoCSUQYAiABKAUS\r\n            LAoEVHlwZRgDIAEoDjIeLkJsYWNrSmFjay5Db25maWdEYXRhLk1vemlUeXBl\r\n            EhIKCkFjdGl2aXR5SWQYBCABKAUSFAoMTGV2ZWxTdGFydElkGAUgASgFEhIK\r\n            CkRhaWx5VGltZXMYBiABKAUSEgoKQm9zc1VubG9jaxgHIAEoBRIcChREaWFs\r\n            b2dCZWZvcmVBY3Rpdml0eRgIIAEoBRIdChVEaWFsb2dCZWZvcmVBY3Rpdml0\r\n            eTIYCSABKAUSDQoFVmlkZW8YCiABKAUSDQoFU3BpbmUYCyABKAUSCwoDQkdN\r\n            GAwgASgJEhIKCk5hbWVTdHJLZXkYDSABKAkSKQohTW96aUJhdHRsZVNlY3Rp\r\n            b25VbmxvY2tEZXNjU3RyS2V5GA4gASgJEiAKGE1vemlCb3NzVW5sb2NrRGVz\r\n            Y1N0cktleRgPIAEoCRIXCg9Db3JlVGl0bGVTdHJLZXkYECABKAkSGAoQU2tp\r\n            bGxUaXRsZVN0cktleRgRIAEoCRIeChZNaXNzaW9uUmV3YXJkVGlwU3RyS2V5\r\n            GBIgASgJYgZwcm90bzM="), new FileDescriptor[2]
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
