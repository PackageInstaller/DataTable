using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSouShenCharCardPropertiesTemplateReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSouShenCharCardPropertiesTemplateReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CjFDb25maWdEYXRhU291U2hlbkNoYXJDYXJkUHJvcGVydGllc1RlbXBsYXRl\r\n            LnByb3RvEhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmlu\r\n            ZS5wcm90bxoTU3ViRGF0YURlZmluZS5wcm90byJ7CitDb25maWdEYXRhU291\r\n            U2hlbkNoYXJDYXJkUHJvcGVydGllc1RlbXBsYXRlEgoKAklEGAIgASgFEkAK\r\n            DlByb3BlcnRpZXNMaXN0GAMgAygLMiguQmxhY2tKYWNrLkNvbmZpZ0RhdGEu\r\n            Q29tbW9uUHJvcGVydHlJbmZvYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSouShenCharCardPropertiesTemplate), ConfigDataSouShenCharCardPropertiesTemplate.Parser, new string[2] { "ID", "PropertiesList" }, null, null, null)
		}));
	}
}
