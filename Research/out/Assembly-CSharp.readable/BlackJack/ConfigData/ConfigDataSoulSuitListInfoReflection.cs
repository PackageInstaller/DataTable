using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSoulSuitListInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSoulSuitListInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiBDb25maWdEYXRhU291bFN1aXRMaXN0SW5mby5wcm90bxIUQmxhY2tKYWNr\r\n            LkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFE\r\n            ZWZpbmUucHJvdG8iUQoaQ29uZmlnRGF0YVNvdWxTdWl0TGlzdEluZm8SCgoC\r\n            SUQYAiABKAUSEwoLU291bFN1aXRJZHMYAyADKAUSEgoKRGVzY1N0cktleRgE\r\n            IAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSoulSuitListInfo), ConfigDataSoulSuitListInfo.Parser, new string[3] { "ID", "SoulSuitIds", "DescStrKey" }, null, null, null)
		}));
	}
}
