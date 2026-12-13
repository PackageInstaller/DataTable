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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CihDb25maWdEYXRhQm9zc0NoYWxsZW5nZUV4RW50cnlJbmZvLnByb3RvEhRC\n            bGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoT\n            U3ViRGF0YURlZmluZS5wcm90byLYBAoiQ29uZmlnRGF0YUJvc3NDaGFsbGVu\n            Z2VFeEVudHJ5SW5mbxIKCgJJRBgCIAEoBRIMCgREZXNjGAMgASgJEhQKDFN0\n            YXJ0VGltZVN0chgEIAEoCRISCgpFbmRUaW1lU3RyGAUgASgJEhgKEFJhbmtD\n            b3VudFRpbWVTdHIYBiABKAkSHQoVQXdhcmRBY2NlcHRFbmRUaW1lU3RyGAcg\n            ASgJEkQKEkVxdWlwU2VwYXJhdG9yVHlwZRgIIAEoDjIoLkJsYWNrSmFjay5D\n            b25maWdEYXRhLkVxdWlwU2VwYXJhdG9yVHlwZRIZChFSZXdhcmRDaGFyUmVz\n            UGF0aBgJIAEoCRIXCg9Ob3JtYWxMZXZlbExpc3QYCiADKAUSFgoORGFpbHlT\n            d2VlcFRpbWUYCyABKAUSHgoWQ2hhbGxlbmdlVW5sb2NrTGV2ZWxJRBgMIAEo\n            BRIPCgdTdG9yZUlEGA0gASgFEhEKCUxldmVsTGlzdBgOIAMoBRIyCglFbnRy\n            eVNpZ24YDyABKA4yHy5CbGFja0phY2suQ29uZmlnRGF0YS5BY3RvclNpZ24S\n            NAoLQWN0b3JTaWduSWQYECABKA4yHy5CbGFja0phY2suQ29uZmlnRGF0YS5B\n            Y3RvclNpZ24SFgoOQmdTaWduSW1hZ2VTdHIYESABKAkSEQoJU2NlbmVQYXRo\n            GBIgASgJEhMKC01pc3Npb25MaXN0GBMgAygFEhIKCk5hbWVTdHJLZXkYFCAB\n            KAkSIQoZQ2hhbGxlbmdlVW5sb2NrRGVzY1N0cktleRgVIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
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
