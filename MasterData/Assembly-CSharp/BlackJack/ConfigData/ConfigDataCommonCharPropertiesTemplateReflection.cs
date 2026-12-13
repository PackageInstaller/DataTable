using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCommonCharPropertiesTemplateReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCommonCharPropertiesTemplateReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CixDb25maWdEYXRhQ29tbW9uQ2hhclByb3BlcnRpZXNUZW1wbGF0ZS5wcm90\r\n            bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJv\r\n            dG8aE1N1YkRhdGFEZWZpbmUucHJvdG8idgomQ29uZmlnRGF0YUNvbW1vbkNo\r\n            YXJQcm9wZXJ0aWVzVGVtcGxhdGUSCgoCSUQYAiABKAUSQAoOUHJvcGVydGll\r\n            c0xpc3QYAyADKAsyKC5CbGFja0phY2suQ29uZmlnRGF0YS5Db21tb25Qcm9w\r\n            ZXJ0eUluZm9iBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCommonCharPropertiesTemplate), ConfigDataCommonCharPropertiesTemplate.Parser, new string[2] { "ID", "PropertiesList" }, null, null, null)
		}));
	}
}
