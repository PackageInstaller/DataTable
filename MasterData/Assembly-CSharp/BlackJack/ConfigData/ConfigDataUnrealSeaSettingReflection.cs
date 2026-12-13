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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiBDb25maWdEYXRhVW5yZWFsU2VhU2V0dGluZy5wcm90bxIUQmxhY2tKYWNr\r\n            LkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFE\r\n            ZWZpbmUucHJvdG8ixgMKGkNvbmZpZ0RhdGFVbnJlYWxTZWFTZXR0aW5nEgoK\r\n            AklEGAIgASgFEg0KBVZpZGVvGAMgASgFEhAKCFZpZGVvRW5kGAQgASgFEhUK\r\n            DVN0YXJ0VGltZWxpbmUYBSABKAkSQwoMQWN0aXZpdHlUeXBlGAYgASgOMi0u\r\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEuT3BlcmF0aW9uYWxBY3Rpdml0eVR5cGUS\r\n            DQoFU2NlbmUYByABKAkSCwoDQkdNGAggASgJEhIKCkFjdGl2aXR5SUQYCSAB\r\n            KAUSDAoEUXVpdBgKIAEoBRIPCgdTdGFydElEGAsgASgFEg0KBUVuZElEGAwg\r\n            ASgFEhUKDVJld2FyZFN0YXJ0SUQYDSABKAUSEwoLUmV3YXJkRW5kSUQYDiAB\r\n            KAUSDwoHU3RvcmVJRBgPIAEoBRItCgJVSRgQIAEoDjIhLkJsYWNrSmFjay5D\r\n            b25maWdEYXRhLlVucmVhbFNlYVVJEhEKCVN3ZWVwSXRlbRgRIAEoBRIVCg1Q\r\n            cmVmYWJSZXNQYXRoGBIgASgJEhcKD0Jvc3NDaGFsbGVuZ2VJRBgTIAEoBRIS\r\n            CgpOYW1lU3RyS2V5GBQgASgJYgZwcm90bzM="), new FileDescriptor[2]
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
