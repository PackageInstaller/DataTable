using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataShrineRewardReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataShrineRewardReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChxDb25maWdEYXRhU2hyaW5lUmV3YXJkLnByb3RvEhRCbGFja0phY2suQ29u\r\n            ZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURlZmlu\r\n            ZS5wcm90byKXAQoWQ29uZmlnRGF0YVNocmluZVJld2FyZBIKCgJJRBgCIAEo\r\n            BRITCgtSZXdhcmRMZXZlbBgDIAMoBRIQCghSZXdhcmRJRBgEIAMoBRIZChFC\r\n            b251c1Jld2FyZFdlaWdodBgFIAEoBRISCgpPbmxpbmVUaW1lGAYgASgFEgwK\r\n            BENvc3QYByABKAUSDQoFV29yZHMYCCADKAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataShrineReward), ConfigDataShrineReward.Parser, new string[7] { "ID", "RewardLevel", "RewardID", "BonusRewardWeight", "OnlineTime", "Cost", "Words" }, null, null, null)
		}));
	}
}
