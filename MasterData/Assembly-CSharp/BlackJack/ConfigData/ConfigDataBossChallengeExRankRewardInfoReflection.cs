using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBossChallengeExRankRewardInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBossChallengeExRankRewardInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ci1Db25maWdEYXRhQm9zc0NoYWxsZW5nZUV4UmFua1Jld2FyZEluZm8ucHJv\n            dG8SFEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnBy\n            b3RvGhNTdWJEYXRhRGVmaW5lLnByb3RvInoKJ0NvbmZpZ0RhdGFCb3NzQ2hh\n            bGxlbmdlRXhSYW5rUmV3YXJkSW5mbxIKCgJJRBgCIAEoBRIRCglTdGFydFJh\n            bmsYAyABKAUSDwoHRW5kUmFuaxgEIAEoBRIOCgZNYWlsSWQYBSABKAUSDwoH\n            RW50cnlJZBgGIAEoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBossChallengeExRankRewardInfo), ConfigDataBossChallengeExRankRewardInfo.Parser, new string[5] { "ID", "StartRank", "EndRank", "MailId", "EntryId" }, null, null, null)
		}));
	}
}
