using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataJiuRuProRankRewardInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataJiuRuProRankRewardInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiZDb25maWdEYXRhSml1UnVQcm9SYW5rUmV3YXJkSW5mby5wcm90bxIUQmxh\n            Y2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1\n            YkRhdGFEZWZpbmUucHJvdG8imwEKIENvbmZpZ0RhdGFKaXVSdVByb1JhbmtS\n            ZXdhcmRJbmZvEgoKAklEGAIgASgFEg8KB0dyb3VwSUQYAyABKAUSEQoJUmFu\n            a1JhbmdlGAQgAygFEjMKC1Jld2FyZEluZm9zGAUgAygLMh4uQmxhY2tKYWNr\n            LkNvbmZpZ0RhdGEuSXRlbUluZm8SEgoKRGVzY1N0cktleRgGIAEoCWIGcHJv\n            dG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataJiuRuProRankRewardInfo), ConfigDataJiuRuProRankRewardInfo.Parser, new string[5] { "ID", "GroupID", "RankRange", "RewardInfos", "DescStrKey" }, null, null, null)
		}));
	}
}
