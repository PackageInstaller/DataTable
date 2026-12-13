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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiNDb25maWdEYXRhTW91bnRhaW5DaGFwdGVySW5mby5wcm90bxIUQmxhY2tK\n            YWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRh\n            dGFEZWZpbmUucHJvdG8iuAEKHUNvbmZpZ0RhdGFNb3VudGFpbkNoYXB0ZXJJ\n            bmZvEgoKAklEGAIgASgFEgwKBE5leHQYAyABKAUSDgoGUmV3YXJkGAQgASgF\n            EjsKBU5vZGVzGAUgAygLMiwuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQ29uZmln\n            TW91bnRhaW5Ob2RlSW5mbxILCgNCR00YBiABKAkSDwoHUHJldmlldxgHIAEo\n            BRISCgpOYW1lU3RyS2V5GAggASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataMountainChapterInfo), ConfigDataMountainChapterInfo.Parser, new string[7] { "ID", "Next", "Reward", "Nodes", "BGM", "Preview", "NameStrKey" }, null, null, null)
		}));
	}
}
