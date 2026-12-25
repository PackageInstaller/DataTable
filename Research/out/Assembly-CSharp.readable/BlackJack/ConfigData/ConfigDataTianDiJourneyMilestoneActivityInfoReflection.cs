using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTianDiJourneyMilestoneActivityInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTianDiJourneyMilestoneActivityInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CjJDb25maWdEYXRhVGlhbkRpSm91cm5leU1pbGVzdG9uZUFjdGl2aXR5SW5m\r\n            by5wcm90bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZp\r\n            bmUucHJvdG8aE1N1YkRhdGFEZWZpbmUucHJvdG8imQIKLENvbmZpZ0RhdGFU\r\n            aWFuRGlKb3VybmV5TWlsZXN0b25lQWN0aXZpdHlJbmZvEgoKAklEGAIgASgF\r\n            Eg4KBlJlcGVhdBgDIAEoCBIUCgxPbmx5U2hvd09wZW4YBCABKAgSFwoPQm9z\r\n            c0NoYWxsZW5nZUlkGAUgASgFEhkKEUJvc3NDaGFsbGVuZ2VFeElkGAYgASgF\r\n            EhgKEEFjdGl2aXR5UHJvZ3Jlc3MYByABKAgSFgoOQWN0aXZpdHlQb2ludHMY\r\n            CCABKAgSFAoMQWN0aXZpdHlSYW5rGAkgASgIEhUKDUFjdGl2aXR5TW9kZWwY\r\n            CiABKAgSEgoKRGVmdWx0VGltZRgLIAEoCRIQCghJdGVtSWNvbhgMIAEoCWIG\r\n            cHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTianDiJourneyMilestoneActivityInfo), ConfigDataTianDiJourneyMilestoneActivityInfo.Parser, new string[11]
			{
				"ID", "Repeat", "OnlyShowOpen", "BossChallengeId", "BossChallengeExId", "ActivityProgress", "ActivityPoints", "ActivityRank", "ActivityModel", "DefultTime",
				"ItemIcon"
			}, null, null, null)
		}));
	}
}
