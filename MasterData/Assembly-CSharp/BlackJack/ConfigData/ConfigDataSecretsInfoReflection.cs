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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            ChtDb25maWdEYXRhU2VjcmV0c0luZm8ucHJvdG8SFEJsYWNrSmFjay5Db25m\n            aWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRhRGVmaW5l\n            LnByb3RvIswCChVDb25maWdEYXRhU2VjcmV0c0luZm8SCgoCSUQYAiABKAUS\n            NQoHVG9wVHlwZRgDIAEoDjIkLkJsYWNrSmFjay5Db25maWdEYXRhLlNlY3Jl\n            dHNUb3BUeXBlEjcKCENvcHlUeXBlGAQgASgOMiUuQmxhY2tKYWNrLkNvbmZp\n            Z0RhdGEuU2VjcmV0c0NvcHlUeXBlEgwKBE5hbWUYBSABKAkSQwoMQWN0aXZp\n            dHlUeXBlGAYgASgOMi0uQmxhY2tKYWNrLkNvbmZpZ0RhdGEuT3BlcmF0aW9u\n            YWxBY3Rpdml0eVR5cGUSEgoKQWN0aXZpdHlJZBgHIAEoBRIMCgREZXNjGAgg\n            ASgJEhQKDE9wZW5lZEJnUGF0aBgJIAEoCRIOCgZQYXJhbXMYCiADKAUSHAoU\n            U2VjcmV0c1RvcE5hbWVTdHJLZXkYCyABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSecretsInfo), ConfigDataSecretsInfo.Parser, new string[10] { "ID", "TopType", "CopyType", "Name", "ActivityType", "ActivityId", "Desc", "OpenedBgPath", "Params", "SecretsTopNameStrKey" }, null, null, null)
		}));
	}
}
