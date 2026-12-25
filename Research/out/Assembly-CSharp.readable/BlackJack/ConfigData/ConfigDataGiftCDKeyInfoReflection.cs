using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataGiftCDKeyInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataGiftCDKeyInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch1Db25maWdEYXRhR2lmdENES2V5SW5mby5wcm90bxIUQmxhY2tKYWNrLkNv\r\n            bmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFEZWZp\r\n            bmUucHJvdG8iVQoXQ29uZmlnRGF0YUdpZnRDREtleUluZm8SCgoCSUQYAiAB\r\n            KAUSDAoETmFtZRgDIAEoCRIgChhSYW5rUmV3YXJkTWFpbFRlbXBsYXRlSWQY\r\n            BCABKAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataGiftCDKeyInfo), ConfigDataGiftCDKeyInfo.Parser, new string[3] { "ID", "Name", "RankRewardMailTemplateId" }, null, null, null)
		}));
	}
}
