using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCliqueSecretReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCliqueSecretReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChxDb25maWdEYXRhQ2xpcXVlU2VjcmV0LnByb3RvEhRCbGFja0phY2suQ29u\r\n            ZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURlZmlu\r\n            ZS5wcm90byKCAQoWQ29uZmlnRGF0YUNsaXF1ZVNlY3JldBIKCgJJRBgCIAEo\r\n            BRIQCghFdmVudElEcxgDIAMoBRIOCgZSZXdhcmQYBCABKAUSEgoKTmFtZVN0\r\n            cktleRgFIAEoCRIRCglUYWdTdHJLZXkYBiABKAkSEwoLV29yZHNTdHJLZXkY\r\n            ByABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCliqueSecret), ConfigDataCliqueSecret.Parser, new string[6] { "ID", "EventIDs", "Reward", "NameStrKey", "TagStrKey", "WordsStrKey" }, null, null, null)
		}));
	}
}
