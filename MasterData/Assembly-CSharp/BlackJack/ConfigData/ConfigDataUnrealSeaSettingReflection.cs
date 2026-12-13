using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataUnrealSeaSettingReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataUnrealSeaSettingReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiBDb25maWdEYXRhVW5yZWFsU2VhU2V0dGluZy5wcm90bxIUQmxhY2tKYWNr\n            LkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFE\n            ZWZpbmUucHJvdG8ixgMKGkNvbmZpZ0RhdGFVbnJlYWxTZWFTZXR0aW5nEgoK\n            AklEGAIgASgFEg0KBVZpZGVvGAMgASgFEhAKCFZpZGVvRW5kGAQgASgFEhUK\n            DVN0YXJ0VGltZWxpbmUYBSABKAkSQwoMQWN0aXZpdHlUeXBlGAYgASgOMi0u\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEuT3BlcmF0aW9uYWxBY3Rpdml0eVR5cGUS\n            DQoFU2NlbmUYByABKAkSCwoDQkdNGAggASgJEhIKCkFjdGl2aXR5SUQYCSAB\n            KAUSDAoEUXVpdBgKIAEoBRIPCgdTdGFydElEGAsgASgFEg0KBUVuZElEGAwg\n            ASgFEhUKDVJld2FyZFN0YXJ0SUQYDSABKAUSEwoLUmV3YXJkRW5kSUQYDiAB\n            KAUSDwoHU3RvcmVJRBgPIAEoBRItCgJVSRgQIAEoDjIhLkJsYWNrSmFjay5D\n            b25maWdEYXRhLlVucmVhbFNlYVVJEhEKCVN3ZWVwSXRlbRgRIAEoBRIVCg1Q\n            cmVmYWJSZXNQYXRoGBIgASgJEhcKD0Jvc3NDaGFsbGVuZ2VJRBgTIAEoBRIS\n            CgpOYW1lU3RyS2V5GBQgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataUnrealSeaSetting), ConfigDataUnrealSeaSetting.Parser, new string[19]
			{
				"ID", "Video", "VideoEnd", "StartTimeline", "ActivityType", "Scene", "BGM", "ActivityID", "Quit", "StartID",
				"EndID", "RewardStartID", "RewardEndID", "StoreID", "UI", "SweepItem", "PrefabResPath", "BossChallengeID", "NameStrKey"
			}, null, null, null)
		}));
	}
}
