using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataPeakArenaPlayOffRankingRewardInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataPeakArenaPlayOffRankingRewardInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CjFDb25maWdEYXRhUGVha0FyZW5hUGxheU9mZlJhbmtpbmdSZXdhcmRJbmZv\r\n            LnByb3RvEhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmlu\r\n            ZS5wcm90bxoTU3ViRGF0YURlZmluZS5wcm90byKDAQorQ29uZmlnRGF0YVBl\r\n            YWtBcmVuYVBsYXlPZmZSYW5raW5nUmV3YXJkSW5mbxIKCgJJRBgCIAEoBRIM\r\n            CgROYW1lGAMgASgJEgwKBFJhbmsYBCABKAUSLAokUGVha0FyZW5hUmFua2lu\r\n            Z1Jld2FyZE1haWxUZW1wbGF0ZUlkGAUgASgFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataPeakArenaPlayOffRankingRewardInfo), ConfigDataPeakArenaPlayOffRankingRewardInfo.Parser, new string[4] { "ID", "Name", "Rank", "PeakArenaRankingRewardMailTemplateId" }, null, null, null)
		}));
	}
}
