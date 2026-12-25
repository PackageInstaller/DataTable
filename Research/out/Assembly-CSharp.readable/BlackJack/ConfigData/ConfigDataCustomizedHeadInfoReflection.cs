using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCustomizedHeadInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCustomizedHeadInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiJDb25maWdEYXRhQ3VzdG9taXplZEhlYWRJbmZvLnByb3RvEhRCbGFja0ph\r\n            Y2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0\r\n            YURlZmluZS5wcm90byK4AQocQ29uZmlnRGF0YUN1c3RvbWl6ZWRIZWFkSW5m\r\n            bxIKCgJJRBgCIAEoBRI0CghIZWFkVHlwZRgDIAEoDjIiLkJsYWNrSmFjay5D\r\n            b25maWdEYXRhLkhlYWRJY29uVHlwZRIsCgZSYXJpdHkYBCABKA4yHC5CbGFj\r\n            a0phY2suQ29uZmlnRGF0YS5SYXJpdHkSFAoMUmVzb3VyY2VQYXRoGAUgASgJ\r\n            EhIKCk5hbWVTdHJLZXkYBiABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCustomizedHeadInfo), ConfigDataCustomizedHeadInfo.Parser, new string[5] { "ID", "HeadType", "Rarity", "ResourcePath", "NameStrKey" }, null, null, null)
		}));
	}
}
