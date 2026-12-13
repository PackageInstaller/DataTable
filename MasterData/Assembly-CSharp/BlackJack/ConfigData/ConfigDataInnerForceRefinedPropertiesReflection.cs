using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataInnerForceRefinedPropertiesReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataInnerForceRefinedPropertiesReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CitDb25maWdEYXRhSW5uZXJGb3JjZVJlZmluZWRQcm9wZXJ0aWVzLnByb3Rv\r\n            EhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90\r\n            bxoTU3ViRGF0YURlZmluZS5wcm90byJnCiVDb25maWdEYXRhSW5uZXJGb3Jj\r\n            ZVJlZmluZWRQcm9wZXJ0aWVzEgoKAklEGAIgASgFEgwKBEljb24YAyABKAkS\r\n            EAoISWNvbkdyZXkYBCABKAkSEgoKTmFtZVN0cktleRgFIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataInnerForceRefinedProperties), ConfigDataInnerForceRefinedProperties.Parser, new string[4] { "ID", "Icon", "IconGrey", "NameStrKey" }, null, null, null)
		}));
	}
}
