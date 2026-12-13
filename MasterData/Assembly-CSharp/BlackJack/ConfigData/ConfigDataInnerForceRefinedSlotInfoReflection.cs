using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataInnerForceRefinedSlotInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataInnerForceRefinedSlotInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CilDb25maWdEYXRhSW5uZXJGb3JjZVJlZmluZWRTbG90SW5mby5wcm90bxIU\r\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8a\r\n            E1N1YkRhdGFEZWZpbmUucHJvdG8iRAojQ29uZmlnRGF0YUlubmVyRm9yY2VS\r\n            ZWZpbmVkU2xvdEluZm8SCgoCSUQYAiABKAUSEQoJUHJlU2xvdElkGAMgAygF\r\n            YgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataInnerForceRefinedSlotInfo), ConfigDataInnerForceRefinedSlotInfo.Parser, new string[2] { "ID", "PreSlotId" }, null, null, null)
		}));
	}
}
