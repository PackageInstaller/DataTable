using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataRandomFirstNameInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataRandomFirstNameInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiNDb25maWdEYXRhUmFuZG9tRmlyc3ROYW1lSW5mby5wcm90bxIUQmxhY2tK\r\n            YWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRh\r\n            dGFEZWZpbmUucHJvdG8iTgodQ29uZmlnRGF0YVJhbmRvbUZpcnN0TmFtZUlu\r\n            Zm8SCgoCSUQYAiABKAUSIQoZUmFuZG9tRmlyc3ROYW1lSW5mb1N0cktleRgD\r\n            IAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataRandomFirstNameInfo), ConfigDataRandomFirstNameInfo.Parser, new string[2] { "ID", "RandomFirstNameInfoStrKey" }, null, null, null)
		}));
	}
}
