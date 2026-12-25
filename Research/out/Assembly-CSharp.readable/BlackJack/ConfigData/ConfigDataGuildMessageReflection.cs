using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataGuildMessageReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataGuildMessageReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChxDb25maWdEYXRhR3VpbGRNZXNzYWdlLnByb3RvEhRCbGFja0phY2suQ29u\r\n            ZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURlZmlu\r\n            ZS5wcm90byKPAQoWQ29uZmlnRGF0YUd1aWxkTWVzc2FnZRIKCgJJRBgCIAEo\r\n            BRI8Cg5HdWlsZE1lc3NhZ2VJZBgDIAEoDjIkLkJsYWNrSmFjay5Db25maWdE\r\n            YXRhLkd1aWxkTWVzc2FnZUlkEhQKDElzUHVzaE1vbWVudBgEIAEoCBIVCg1D\r\n            b250ZW50U3RyS2V5GAUgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataGuildMessage), ConfigDataGuildMessage.Parser, new string[4] { "ID", "GuildMessageId", "IsPushMoment", "ContentStrKey" }, null, null, null)
		}));
	}
}
