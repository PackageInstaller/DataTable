using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCliqueChallengeSMatchInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCliqueChallengeSMatchInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CilDb25maWdEYXRhQ2xpcXVlQ2hhbGxlbmdlU01hdGNoSW5mby5wcm90bxIU\r\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8a\r\n            E1N1YkRhdGFEZWZpbmUucHJvdG8i6AIKI0NvbmZpZ0RhdGFDbGlxdWVDaGFs\r\n            bGVuZ2VTTWF0Y2hJbmZvEgoKAklEGAIgASgFEhIKCkFjdGl2aXR5SWQYAyAB\r\n            KAUSSQoQUmFjaW5nQ2xpcXVlVHlwZRgEIAEoDjIvLkJsYWNrSmFjay5Db25m\r\n            aWdEYXRhLkNsaXF1ZUNoYWxsZW5nZUNsaXF1ZVR5cGUSFQoNUmFjaW5nVGFz\r\n            a0lkcxgFIAMoBRISCgpUYXNrTWFpbElkGAYgASgFEj0KDVJhY2luZ1Jld2Fy\r\n            ZHMYByADKAsyJi5CbGFja0phY2suQ29uZmlnRGF0YS5SYWNpbmdSZXdhcmRJ\r\n            dGVtEkYKF0Zhc3RQYXNzUmFua2luZ0xpc3RUeXBlGAggASgOMiUuQmxhY2tK\r\n            YWNrLkNvbmZpZ0RhdGEuUmFua2luZ0xpc3RUeXBlEhMKC1JhbmtMaXN0TnVt\r\n            GAkgASgFEg8KB0JnSW1hZ2UYCiABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCliqueChallengeSMatchInfo), ConfigDataCliqueChallengeSMatchInfo.Parser, new string[9] { "ID", "ActivityId", "RacingCliqueType", "RacingTaskIds", "TaskMailId", "RacingRewards", "FastPassRankingListType", "RankListNum", "BgImage" }, null, null, null)
		}));
	}
}
