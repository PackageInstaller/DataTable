using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataUnrealSeaDialogSectionInfoExReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataUnrealSeaDialogSectionInfoExReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CixDb25maWdEYXRhVW5yZWFsU2VhRGlhbG9nU2VjdGlvbkluZm9FeC5wcm90\r\n            bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJv\r\n            dG8aE1N1YkRhdGFEZWZpbmUucHJvdG8iXgomQ29uZmlnRGF0YVVucmVhbFNl\r\n            YURpYWxvZ1NlY3Rpb25JbmZvRXgSCgoCSUQYAiABKAUSDAoETmFtZRgDIAEo\r\n            CRIMCgREZXNjGAQgASgJEgwKBFNob3cYBSABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataUnrealSeaDialogSectionInfoEx), ConfigDataUnrealSeaDialogSectionInfoEx.Parser, new string[4] { "ID", "Name", "Desc", "Show" }, null, null, null)
		}));
	}
}
