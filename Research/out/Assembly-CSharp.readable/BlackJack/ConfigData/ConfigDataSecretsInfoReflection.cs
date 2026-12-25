using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSecretsInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSecretsInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChtDb25maWdEYXRhU2VjcmV0c0luZm8ucHJvdG8SFEJsYWNrSmFjay5Db25m\r\n            aWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRhRGVmaW5l\r\n            LnByb3RvIswCChVDb25maWdEYXRhU2VjcmV0c0luZm8SCgoCSUQYAiABKAUS\r\n            NQoHVG9wVHlwZRgDIAEoDjIkLkJsYWNrSmFjay5Db25maWdEYXRhLlNlY3Jl\r\n            dHNUb3BUeXBlEjcKCENvcHlUeXBlGAQgASgOMiUuQmxhY2tKYWNrLkNvbmZp\r\n            Z0RhdGEuU2VjcmV0c0NvcHlUeXBlEgwKBE5hbWUYBSABKAkSQwoMQWN0aXZp\r\n            dHlUeXBlGAYgASgOMi0uQmxhY2tKYWNrLkNvbmZpZ0RhdGEuT3BlcmF0aW9u\r\n            YWxBY3Rpdml0eVR5cGUSEgoKQWN0aXZpdHlJZBgHIAEoBRIMCgREZXNjGAgg\r\n            ASgJEhQKDE9wZW5lZEJnUGF0aBgJIAEoCRIOCgZQYXJhbXMYCiADKAUSHAoU\r\n            U2VjcmV0c1RvcE5hbWVTdHJLZXkYCyABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSecretsInfo), ConfigDataSecretsInfo.Parser, new string[10] { "ID", "TopType", "CopyType", "Name", "ActivityType", "ActivityId", "Desc", "OpenedBgPath", "Params", "SecretsTopNameStrKey" }, null, null, null)
		}));
	}
}
