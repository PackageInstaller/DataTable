using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataMajorBattleFieldAnecdoteInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataMajorBattleFieldAnecdoteInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CixDb25maWdEYXRhTWFqb3JCYXR0bGVGaWVsZEFuZWNkb3RlSW5mby5wcm90\r\n            bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJv\r\n            dG8aE1N1YkRhdGFEZWZpbmUucHJvdG8i9gEKJkNvbmZpZ0RhdGFNYWpvckJh\r\n            dHRsZUZpZWxkQW5lY2RvdGVJbmZvEgoKAklEGAIgASgFEg8KB0VudHJ5SWQY\r\n            AyABKAUSDwoHR3JvdXBJZBgEIAEoBRIWCg5BY2hpZXZlbWVudElkcxgFIAMo\r\n            BRIUCgxSZXdhcmREcm9wSWQYBiABKAUSEgoKRGlhbG9ndWVJZBgHIAEoBRIV\r\n            Cg1QZXJmb3JtYW5jZUlkGAggASgFEhUKDUNvbnRlbnRTdHJLZXkYCSABKAkS\r\n            GQoRTG9ja0NvbnRlbnRTdHJLZXkYCiABKAkSEwoLVGl0bGVTdHJLZXkYCyAB\r\n            KAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataMajorBattleFieldAnecdoteInfo), ConfigDataMajorBattleFieldAnecdoteInfo.Parser, new string[10] { "ID", "EntryId", "GroupId", "AchievementIds", "RewardDropId", "DialogueId", "PerformanceId", "ContentStrKey", "LockContentStrKey", "TitleStrKey" }, null, null, null)
		}));
	}
}
