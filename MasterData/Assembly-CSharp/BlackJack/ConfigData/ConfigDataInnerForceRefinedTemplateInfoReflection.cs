using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataInnerForceRefinedTemplateInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataInnerForceRefinedTemplateInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ci1Db25maWdEYXRhSW5uZXJGb3JjZVJlZmluZWRUZW1wbGF0ZUluZm8ucHJv\n            dG8SFEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnBy\n            b3RvGhNTdWJEYXRhRGVmaW5lLnByb3RvIpUBCidDb25maWdEYXRhSW5uZXJG\n            b3JjZVJlZmluZWRUZW1wbGF0ZUluZm8SCgoCSUQYAiABKAUSQQoPVG90YWxQ\n            cm9wZXJ0aWVzGAMgAygLMiguQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQ29tbW9u\n            UHJvcGVydHlJbmZvEhsKE1Byb3BlcnRpZXNQb2ludFBvb2wYBCADKAViBnBy\n            b3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataInnerForceRefinedTemplateInfo), ConfigDataInnerForceRefinedTemplateInfo.Parser, new string[3] { "ID", "TotalProperties", "PropertiesPointPool" }, null, null, null)
		}));
	}
}
