using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBotGameResidentRewardInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBotGameResidentRewardInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CilDb25maWdEYXRhQm90R2FtZVJlc2lkZW50UmV3YXJkSW5mby5wcm90bxIU\r\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8a\r\n            E1N1YkRhdGFEZWZpbmUucHJvdG8iWwojQ29uZmlnRGF0YUJvdEdhbWVSZXNp\r\n            ZGVudFJld2FyZEluZm8SCgoCSUQYAiABKAUSFAoMUmV3YXJkSXRlbUlkGAMg\r\n            ASgFEhIKCkRlc2NTdHJLZXkYBCABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBotGameResidentRewardInfo), ConfigDataBotGameResidentRewardInfo.Parser, new string[3] { "ID", "RewardItemId", "DescStrKey" }, null, null, null)
		}));
	}
}
