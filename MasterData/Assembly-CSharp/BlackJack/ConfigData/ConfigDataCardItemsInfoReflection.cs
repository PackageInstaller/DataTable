using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCardItemsInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCardItemsInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ch1Db25maWdEYXRhQ2FyZEl0ZW1zSW5mby5wcm90bxIUQmxhY2tKYWNrLkNv\n            bmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFEZWZp\n            bmUucHJvdG8iWAoXQ29uZmlnRGF0YUNhcmRJdGVtc0luZm8SCgoCSUQYAiAB\n            KAUSMQoJQ2FyZEl0ZW1zGAMgAygLMh4uQmxhY2tKYWNrLkNvbmZpZ0RhdGEu\n            SXRlbUluZm9iBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCardItemsInfo), ConfigDataCardItemsInfo.Parser, new string[2] { "ID", "CardItems" }, null, null, null)
		}));
	}
}
