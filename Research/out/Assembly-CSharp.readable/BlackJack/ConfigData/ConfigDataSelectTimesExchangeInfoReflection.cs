using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSelectTimesExchangeInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSelectTimesExchangeInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CidDb25maWdEYXRhU2VsZWN0VGltZXNFeGNoYW5nZUluZm8ucHJvdG8SFEJs\r\n            YWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNT\r\n            dWJEYXRhRGVmaW5lLnByb3RvIpcBCiFDb25maWdEYXRhU2VsZWN0VGltZXNF\r\n            eGNoYW5nZUluZm8SCgoCSUQYAiABKAUSEgoKQ2FyZFBvb2xJZBgDIAEoBRIX\r\n            Cg9OZWVkU2VsZWN0VGltZXMYBCABKAUSFQoNRXhjaGFuZ2VUaW1lcxgFIAEo\r\n            BRIOCgZSZXdhcmQYBiABKAUSEgoKTmFtZVN0cktleRgHIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSelectTimesExchangeInfo), ConfigDataSelectTimesExchangeInfo.Parser, new string[6] { "ID", "CardPoolId", "NeedSelectTimes", "ExchangeTimes", "Reward", "NameStrKey" }, null, null, null)
		}));
	}
}
