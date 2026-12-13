using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataShrineAccumulateRewardReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataShrineAccumulateRewardReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiZDb25maWdEYXRhU2hyaW5lQWNjdW11bGF0ZVJld2FyZC5wcm90bxIUQmxh\r\n            Y2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1\r\n            YkRhdGFEZWZpbmUucHJvdG8iZAogQ29uZmlnRGF0YVNocmluZUFjY3VtdWxh\r\n            dGVSZXdhcmQSCgoCSUQYAiABKAUSDQoFQ291bnQYAyABKAUSEAoIUmV3YXJk\r\n            SUQYBCABKAUSEwoLV29yZHNTdHJLZXkYBSABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataShrineAccumulateReward), ConfigDataShrineAccumulateReward.Parser, new string[4] { "ID", "Count", "RewardID", "WordsStrKey" }, null, null, null)
		}));
	}
}
