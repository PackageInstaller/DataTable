using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBossChallengeExEntryInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBossChallengeExEntryInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CihDb25maWdEYXRhQm9zc0NoYWxsZW5nZUV4RW50cnlJbmZvLnByb3RvEhRC\r\n            bGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoT\r\n            U3ViRGF0YURlZmluZS5wcm90byLYBAoiQ29uZmlnRGF0YUJvc3NDaGFsbGVu\r\n            Z2VFeEVudHJ5SW5mbxIKCgJJRBgCIAEoBRIMCgREZXNjGAMgASgJEhQKDFN0\r\n            YXJ0VGltZVN0chgEIAEoCRISCgpFbmRUaW1lU3RyGAUgASgJEhgKEFJhbmtD\r\n            b3VudFRpbWVTdHIYBiABKAkSHQoVQXdhcmRBY2NlcHRFbmRUaW1lU3RyGAcg\r\n            ASgJEkQKEkVxdWlwU2VwYXJhdG9yVHlwZRgIIAEoDjIoLkJsYWNrSmFjay5D\r\n            b25maWdEYXRhLkVxdWlwU2VwYXJhdG9yVHlwZRIZChFSZXdhcmRDaGFyUmVz\r\n            UGF0aBgJIAEoCRIXCg9Ob3JtYWxMZXZlbExpc3QYCiADKAUSFgoORGFpbHlT\r\n            d2VlcFRpbWUYCyABKAUSHgoWQ2hhbGxlbmdlVW5sb2NrTGV2ZWxJRBgMIAEo\r\n            BRIPCgdTdG9yZUlEGA0gASgFEhEKCUxldmVsTGlzdBgOIAMoBRIyCglFbnRy\r\n            eVNpZ24YDyABKA4yHy5CbGFja0phY2suQ29uZmlnRGF0YS5BY3RvclNpZ24S\r\n            NAoLQWN0b3JTaWduSWQYECABKA4yHy5CbGFja0phY2suQ29uZmlnRGF0YS5B\r\n            Y3RvclNpZ24SFgoOQmdTaWduSW1hZ2VTdHIYESABKAkSEQoJU2NlbmVQYXRo\r\n            GBIgASgJEhMKC01pc3Npb25MaXN0GBMgAygFEhIKCk5hbWVTdHJLZXkYFCAB\r\n            KAkSIQoZQ2hhbGxlbmdlVW5sb2NrRGVzY1N0cktleRgVIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBossChallengeExEntryInfo), ConfigDataBossChallengeExEntryInfo.Parser, new string[20]
			{
				"ID", "Desc", "StartTimeStr", "EndTimeStr", "RankCountTimeStr", "AwardAcceptEndTimeStr", "EquipSeparatorType", "RewardCharResPath", "NormalLevelList", "DailySweepTime",
				"ChallengeUnlockLevelID", "StoreID", "LevelList", "EntrySign", "ActorSignId", "BgSignImageStr", "ScenePath", "MissionList", "NameStrKey", "ChallengeUnlockDescStrKey"
			}, null, null, null)
		}));
	}
}
