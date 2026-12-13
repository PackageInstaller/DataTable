using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataAccumulateSelectCardMilestoneInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataAccumulateSelectCardMilestoneInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CjFDb25maWdEYXRhQWNjdW11bGF0ZVNlbGVjdENhcmRNaWxlc3RvbmVJbmZv\n            LnByb3RvEhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmlu\n            ZS5wcm90bxoTU3ViRGF0YURlZmluZS5wcm90byKzAQorQ29uZmlnRGF0YUFj\n            Y3VtdWxhdGVTZWxlY3RDYXJkTWlsZXN0b25lSW5mbxIKCgJJRBgCIAEoBRJL\n            ChFTZWxlY3RDYXJkUmV3YXJkcxgDIAMoCzIwLkJsYWNrSmFjay5Db25maWdE\n            YXRhLkFjY3VtdWxhdGVTZWxlY3RDYXJkUmV3YXJkEhcKD01pbGVzdG9uZVJl\n            d2FyZBgEIAEoBRISCgpEZXNjU3RyS2V5GAUgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataAccumulateSelectCardMilestoneInfo), ConfigDataAccumulateSelectCardMilestoneInfo.Parser, new string[4] { "ID", "SelectCardRewards", "MilestoneReward", "DescStrKey" }, null, null, null)
		}));
	}
}
