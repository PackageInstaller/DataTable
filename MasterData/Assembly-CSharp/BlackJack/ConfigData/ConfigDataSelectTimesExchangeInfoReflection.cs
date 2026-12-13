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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CidDb25maWdEYXRhU2VsZWN0VGltZXNFeGNoYW5nZUluZm8ucHJvdG8SFEJs\n            YWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNT\n            dWJEYXRhRGVmaW5lLnByb3RvIpcBCiFDb25maWdEYXRhU2VsZWN0VGltZXNF\n            eGNoYW5nZUluZm8SCgoCSUQYAiABKAUSEgoKQ2FyZFBvb2xJZBgDIAEoBRIX\n            Cg9OZWVkU2VsZWN0VGltZXMYBCABKAUSFQoNRXhjaGFuZ2VUaW1lcxgFIAEo\n            BRIOCgZSZXdhcmQYBiABKAUSEgoKTmFtZVN0cktleRgHIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSelectTimesExchangeInfo), ConfigDataSelectTimesExchangeInfo.Parser, new string[6] { "ID", "CardPoolId", "NeedSelectTimes", "ExchangeTimes", "Reward", "NameStrKey" }, null, null, null)
		}));
	}
}
