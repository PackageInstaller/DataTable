using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCharacterStargazingLevelRewardInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCharacterStargazingLevelRewardInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CjJDb25maWdEYXRhQ2hhcmFjdGVyU3RhcmdhemluZ0xldmVsUmV3YXJkSW5m\r\n            by5wcm90bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZp\r\n            bmUucHJvdG8aE1N1YkRhdGFEZWZpbmUucHJvdG8ifwosQ29uZmlnRGF0YUNo\r\n            YXJhY3RlclN0YXJnYXppbmdMZXZlbFJld2FyZEluZm8SCgoCSUQYAiABKAUS\r\n            QwoKUmV3YXJkSW5mbxgDIAMoCzIvLkJsYWNrSmFjay5Db25maWdEYXRhLlN0\r\n            YXJnYXppbmdMZXZlbFJld2FyZEluZm9iBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCharacterStargazingLevelRewardInfo), ConfigDataCharacterStargazingLevelRewardInfo.Parser, new string[2] { "ID", "RewardInfo" }, null, null, null)
		}));
	}
}
