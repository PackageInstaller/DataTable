using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSystemMessageReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSystemMessageReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch1Db25maWdEYXRhU3lzdGVtTWVzc2FnZS5wcm90bxIUQmxhY2tKYWNrLkNv\r\n            bmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFEZWZp\r\n            bmUucHJvdG8ifAoXQ29uZmlnRGF0YVN5c3RlbU1lc3NhZ2USCgoCSUQYAiAB\r\n            KAUSPgoPU3lzdGVtTWVzc2FnZUlkGAMgASgOMiUuQmxhY2tKYWNrLkNvbmZp\r\n            Z0RhdGEuU3lzdGVtTWVzc2FnZUlkEhUKDUNvbnRlbnRTdHJLZXkYBCABKAli\r\n            BnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSystemMessage), ConfigDataSystemMessage.Parser, new string[3] { "ID", "SystemMessageId", "ContentStrKey" }, null, null, null)
		}));
	}
}
