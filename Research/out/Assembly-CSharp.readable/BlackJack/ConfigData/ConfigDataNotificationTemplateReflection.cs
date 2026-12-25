using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataNotificationTemplateReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataNotificationTemplateReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiRDb25maWdEYXRhTm90aWZpY2F0aW9uVGVtcGxhdGUucHJvdG8SFEJsYWNr\r\n            SmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJE\r\n            YXRhRGVmaW5lLnByb3RvIkgKHkNvbmZpZ0RhdGFOb3RpZmljYXRpb25UZW1w\r\n            bGF0ZRIKCgJJRBgCIAEoBRIaChJUZW1wbGF0ZURlc2NTdHJLZXkYAyABKAli\r\n            BnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataNotificationTemplate), ConfigDataNotificationTemplate.Parser, new string[2] { "ID", "TemplateDescStrKey" }, null, null, null)
		}));
	}
}
