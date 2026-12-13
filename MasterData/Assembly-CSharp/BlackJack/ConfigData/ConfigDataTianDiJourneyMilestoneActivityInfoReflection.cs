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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CjJDb25maWdEYXRhVGlhbkRpSm91cm5leU1pbGVzdG9uZUFjdGl2aXR5SW5m\n            by5wcm90bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZp\n            bmUucHJvdG8aE1N1YkRhdGFEZWZpbmUucHJvdG8imQIKLENvbmZpZ0RhdGFU\n            aWFuRGlKb3VybmV5TWlsZXN0b25lQWN0aXZpdHlJbmZvEgoKAklEGAIgASgF\n            Eg4KBlJlcGVhdBgDIAEoCBIUCgxPbmx5U2hvd09wZW4YBCABKAgSFwoPQm9z\n            c0NoYWxsZW5nZUlkGAUgASgFEhkKEUJvc3NDaGFsbGVuZ2VFeElkGAYgASgF\n            EhgKEEFjdGl2aXR5UHJvZ3Jlc3MYByABKAgSFgoOQWN0aXZpdHlQb2ludHMY\n            CCABKAgSFAoMQWN0aXZpdHlSYW5rGAkgASgIEhUKDUFjdGl2aXR5TW9kZWwY\n            CiABKAgSEgoKRGVmdWx0VGltZRgLIAEoCRIQCghJdGVtSWNvbhgMIAEoCWIG\n            cHJvdG8z"), new FileDescriptor[2]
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
