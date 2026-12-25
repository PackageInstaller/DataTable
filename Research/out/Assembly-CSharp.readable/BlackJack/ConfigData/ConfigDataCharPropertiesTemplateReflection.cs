using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCharPropertiesTemplateReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCharPropertiesTemplateReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiZDb25maWdEYXRhQ2hhclByb3BlcnRpZXNUZW1wbGF0ZS5wcm90bxIUQmxh\r\n            Y2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1\r\n            YkRhdGFEZWZpbmUucHJvdG8ikwEKIENvbmZpZ0RhdGFDaGFyUHJvcGVydGll\r\n            c1RlbXBsYXRlEgoKAklEGAIgASgFEg0KBUdyb3VwGAMgASgFEhIKClN0YXJ0\r\n            TGV2ZWwYBCABKAUSQAoOUHJvcGVydGllc0xpc3QYBSADKAsyKC5CbGFja0ph\r\n            Y2suQ29uZmlnRGF0YS5Db21tb25Qcm9wZXJ0eUluZm9iBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCharPropertiesTemplate), ConfigDataCharPropertiesTemplate.Parser, new string[4] { "ID", "Group", "StartLevel", "PropertiesList" }, null, null, null)
		}));
	}
}
