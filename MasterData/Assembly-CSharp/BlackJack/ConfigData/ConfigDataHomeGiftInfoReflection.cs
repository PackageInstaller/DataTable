using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataHomeGiftInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataHomeGiftInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChxDb25maWdEYXRhSG9tZUdpZnRJbmZvLnByb3RvEhRCbGFja0phY2suQ29u\r\n            ZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURlZmlu\r\n            ZS5wcm90byJjChZDb25maWdEYXRhSG9tZUdpZnRJbmZvEgoKAklEGAIgASgF\r\n            EjAKBFR5cGUYAyABKA4yIi5CbGFja0phY2suQ29uZmlnRGF0YS5Ib21lR2lm\r\n            dFR5cGUSCwoDRXhwGAQgASgFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataHomeGiftInfo), ConfigDataHomeGiftInfo.Parser, new string[3] { "ID", "Type", "Exp" }, null, null, null)
		}));
	}
}
