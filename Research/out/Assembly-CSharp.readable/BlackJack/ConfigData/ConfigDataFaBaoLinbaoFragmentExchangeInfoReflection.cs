using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataFaBaoLinbaoFragmentExchangeInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataFaBaoLinbaoFragmentExchangeInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ci9Db25maWdEYXRhRmFCYW9MaW5iYW9GcmFnbWVudEV4Y2hhbmdlSW5mby5w\r\n            cm90bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUu\r\n            cHJvdG8aE1N1YkRhdGFEZWZpbmUucHJvdG8iTAopQ29uZmlnRGF0YUZhQmFv\r\n            TGluYmFvRnJhZ21lbnRFeGNoYW5nZUluZm8SCgoCSUQYAiABKAUSEwoLRXhj\r\n            aGFuZ2VOdW0YAyABKAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataFaBaoLinbaoFragmentExchangeInfo), ConfigDataFaBaoLinbaoFragmentExchangeInfo.Parser, new string[2] { "ID", "ExchangeNum" }, null, null, null)
		}));
	}
}
