using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataMountainChapterInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataMountainChapterInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiNDb25maWdEYXRhTW91bnRhaW5DaGFwdGVySW5mby5wcm90bxIUQmxhY2tK\r\n            YWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRh\r\n            dGFEZWZpbmUucHJvdG8iuAEKHUNvbmZpZ0RhdGFNb3VudGFpbkNoYXB0ZXJJ\r\n            bmZvEgoKAklEGAIgASgFEgwKBE5leHQYAyABKAUSDgoGUmV3YXJkGAQgASgF\r\n            EjsKBU5vZGVzGAUgAygLMiwuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQ29uZmln\r\n            TW91bnRhaW5Ob2RlSW5mbxILCgNCR00YBiABKAkSDwoHUHJldmlldxgHIAEo\r\n            BRISCgpOYW1lU3RyS2V5GAggASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataMountainChapterInfo), ConfigDataMountainChapterInfo.Parser, new string[7] { "ID", "Next", "Reward", "Nodes", "BGM", "Preview", "NameStrKey" }, null, null, null)
		}));
	}
}
