using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBotGameRankRewardInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBotGameRankRewardInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiVDb25maWdEYXRhQm90R2FtZVJhbmtSZXdhcmRJbmZvLnByb3RvEhRCbGFj\n            a0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3Vi\n            RGF0YURlZmluZS5wcm90byKDAQofQ29uZmlnRGF0YUJvdEdhbWVSYW5rUmV3\n            YXJkSW5mbxIKCgJJRBgCIAEoBRIPCgdHcm91cElEGAMgASgFEhEKCVJhbmtS\n            YW5nZRgEIAMoBRIcChRSZXdhcmRNYWlsVGVtcGxhdGVJZBgFIAEoBRISCgpE\n            ZXNjU3RyS2V5GAYgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBotGameRankRewardInfo), ConfigDataBotGameRankRewardInfo.Parser, new string[5] { "ID", "GroupID", "RankRange", "RewardMailTemplateId", "DescStrKey" }, null, null, null)
		}));
	}
}
