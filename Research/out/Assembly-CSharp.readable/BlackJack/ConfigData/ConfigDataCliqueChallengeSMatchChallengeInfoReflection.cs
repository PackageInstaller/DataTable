using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCliqueChallengeSMatchChallengeInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCliqueChallengeSMatchChallengeInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CjJDb25maWdEYXRhQ2xpcXVlQ2hhbGxlbmdlU01hdGNoQ2hhbGxlbmdlSW5m\r\n            by5wcm90bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZp\r\n            bmUucHJvdG8aE1N1YkRhdGFEZWZpbmUucHJvdG8imAIKLENvbmZpZ0RhdGFD\r\n            bGlxdWVDaGFsbGVuZ2VTTWF0Y2hDaGFsbGVuZ2VJbmZvEgoKAklEGAIgASgF\r\n            EhIKCkFjdGl2aXR5SWQYAyABKAUSTAoTQ2hhbGxlbmdlQ2xpcXVlVHlwZRgE\r\n            IAEoDjIvLkJsYWNrSmFjay5Db25maWdEYXRhLkNsaXF1ZUNoYWxsZW5nZUNs\r\n            aXF1ZVR5cGUSQwoQQ2hhbGxlbmdlUmV3YXJkcxgFIAMoCzIpLkJsYWNrSmFj\r\n            ay5Db25maWdEYXRhLkNoYWxsZW5nZVJld2FyZEl0ZW0SEgoKU3RhcnRIb3Vy\r\n            cxgGIAEoBRIQCghFbmRIb3VycxgHIAEoBRIPCgdCZ0ltYWdlGAggASgJYgZw\r\n            cm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCliqueChallengeSMatchChallengeInfo), ConfigDataCliqueChallengeSMatchChallengeInfo.Parser, new string[7] { "ID", "ActivityId", "ChallengeCliqueType", "ChallengeRewards", "StartHours", "EndHours", "BgImage" }, null, null, null)
		}));
	}
}
