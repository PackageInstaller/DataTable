using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCardPoolExchangeInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCardPoolExchangeInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiRDb25maWdEYXRhQ2FyZFBvb2xFeGNoYW5nZUluZm8ucHJvdG8SFEJsYWNr\r\n            SmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJE\r\n            YXRhRGVmaW5lLnByb3RvIqgCCh5Db25maWdEYXRhQ2FyZFBvb2xFeGNoYW5n\r\n            ZUluZm8SCgoCSUQYAiABKAUSEgoKQ2FyZFBvb2xJZBgDIAEoBRI7ChNCZWZv\r\n            cmVFeGNoYW5nZUl0ZW1zGAQgAygLMh4uQmxhY2tKYWNrLkNvbmZpZ0RhdGEu\r\n            SXRlbUluZm8SOgoSQWZ0ZXJFeGNoYW5nZUl0ZW1zGAUgAygLMh4uQmxhY2tK\r\n            YWNrLkNvbmZpZ0RhdGEuSXRlbUluZm8SFQoNRXhjaGFuZ2VUaW1lcxgGIAEo\r\n            BRI9ChBFeGNoYW5nZUNvbmRMaXN0GAcgAygLMiMuQmxhY2tKYWNrLkNvbmZp\r\n            Z0RhdGEuQ29uZGl0aW9uSW5mbxIXCg9VbmxvY2tUaXBTdHJLZXkYCCABKAli\r\n            BnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCardPoolExchangeInfo), ConfigDataCardPoolExchangeInfo.Parser, new string[7] { "ID", "CardPoolId", "BeforeExchangeItems", "AfterExchangeItems", "ExchangeTimes", "ExchangeCondList", "UnlockTipStrKey" }, null, null, null)
		}));
	}
}
