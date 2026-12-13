using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataRarityInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataRarityInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChpDb25maWdEYXRhUmFyaXR5SW5mby5wcm90bxIUQmxhY2tKYWNrLkNvbmZp\r\n            Z0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFEZWZpbmUu\r\n            cHJvdG8iYAoUQ29uZmlnRGF0YVJhcml0eUluZm8SCgoCSUQYAiABKAUSEgoK\r\n            Q2lyY2xlUGF0aBgDIAEoCRIUCgxIZXJvQ2lyY2xlQmcYBCABKAkSEgoKTmFt\r\n            ZVN0cktleRgFIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataRarityInfo), ConfigDataRarityInfo.Parser, new string[4] { "ID", "CirclePath", "HeroCircleBg", "NameStrKey" }, null, null, null)
		}));
	}
}
