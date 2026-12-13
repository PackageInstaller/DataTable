using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataAdsReplacePunctuationInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataAdsReplacePunctuationInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CilDb25maWdEYXRhQWRzUmVwbGFjZVB1bmN0dWF0aW9uSW5mby5wcm90bxIU\r\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8a\r\n            E1N1YkRhdGFEZWZpbmUucHJvdG8iTAojQ29uZmlnRGF0YUFkc1JlcGxhY2VQ\r\n            dW5jdHVhdGlvbkluZm8SCgoCSUQYAiABKAUSCwoDU3JjGAMgASgJEgwKBERl\r\n            c3QYBCABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataAdsReplacePunctuationInfo), ConfigDataAdsReplacePunctuationInfo.Parser, new string[3] { "ID", "Src", "Dest" }, null, null, null)
		}));
	}
}
