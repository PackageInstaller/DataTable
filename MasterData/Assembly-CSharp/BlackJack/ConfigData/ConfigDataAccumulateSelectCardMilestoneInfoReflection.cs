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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CjFDb25maWdEYXRhQWNjdW11bGF0ZVNlbGVjdENhcmRNaWxlc3RvbmVJbmZv\r\n            LnByb3RvEhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmlu\r\n            ZS5wcm90bxoTU3ViRGF0YURlZmluZS5wcm90byKzAQorQ29uZmlnRGF0YUFj\r\n            Y3VtdWxhdGVTZWxlY3RDYXJkTWlsZXN0b25lSW5mbxIKCgJJRBgCIAEoBRJL\r\n            ChFTZWxlY3RDYXJkUmV3YXJkcxgDIAMoCzIwLkJsYWNrSmFjay5Db25maWdE\r\n            YXRhLkFjY3VtdWxhdGVTZWxlY3RDYXJkUmV3YXJkEhcKD01pbGVzdG9uZVJl\r\n            d2FyZBgEIAEoBRISCgpEZXNjU3RyS2V5GAUgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataAccumulateSelectCardMilestoneInfo), ConfigDataAccumulateSelectCardMilestoneInfo.Parser, new string[4] { "ID", "SelectCardRewards", "MilestoneReward", "DescStrKey" }, null, null, null)
		}));
	}
}
