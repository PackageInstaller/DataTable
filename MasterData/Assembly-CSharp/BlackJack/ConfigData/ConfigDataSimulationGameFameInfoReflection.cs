using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSimulationGameFameInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSimulationGameFameInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiZDb25maWdEYXRhU2ltdWxhdGlvbkdhbWVGYW1lSW5mby5wcm90bxIUQmxh\n            Y2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1\n            YkRhdGFEZWZpbmUucHJvdG8i5gIKIENvbmZpZ0RhdGFTaW11bGF0aW9uR2Ft\n            ZUZhbWVJbmZvEgoKAklEGAIgASgFEg8KB0dyb3VwSWQYAyABKAUSDQoFTGV2\n            ZWwYBCABKAUSEgoKRmFtZVBvaW50cxgFIAEoBRISCgpJbkNvbWVCYXNlGAYg\n            ASgFEhQKDEdpZnRSYXRlQmFzZRgHIAEoBRIQCghHaWZ0VGltZRgIIAEoBRIT\n            CgtHaWZ0SW5Db21lcxgJIAMoBRIVCg1BdWRpZW5jZUNvdW50GAogASgFEhkK\n            EUF1ZGllbmNlU3RhcnRUaW1lGAsgASgFEhcKD0F1ZGllbmNlRW5kVGltZRgM\n            IAEoBRIYChBFbW90aW9uU3RhcnRUaW1lGA0gASgFEhYKDkVtb3Rpb25FbmRU\n            aW1lGA4gASgFEhYKDkVtb3Rpb25zV2VpZ3RoGA8gAygFEhwKFEVtb3Rpb25z\n            SW5Db21lV2VpZ3RoGBAgAygFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSimulationGameFameInfo), ConfigDataSimulationGameFameInfo.Parser, new string[15]
			{
				"ID", "GroupId", "Level", "FamePoints", "InComeBase", "GiftRateBase", "GiftTime", "GiftInComes", "AudienceCount", "AudienceStartTime",
				"AudienceEndTime", "EmotionStartTime", "EmotionEndTime", "EmotionsWeigth", "EmotionsInComeWeigth"
			}, null, null, null)
		}));
	}
}
