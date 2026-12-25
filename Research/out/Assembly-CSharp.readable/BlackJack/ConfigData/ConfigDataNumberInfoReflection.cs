using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataNumberInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataNumberInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChpDb25maWdEYXRhTnVtYmVySW5mby5wcm90bxIUQmxhY2tKYWNrLkNvbmZp\r\n            Z0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFEZWZpbmUu\r\n            cHJvdG8iUwoUQ29uZmlnRGF0YU51bWJlckluZm8SCgoCSUQYAiABKAUSFQoN\r\n            Q29tcGxleFN0cktleRgDIAEoCRIYChBTaW1wbGlmaWVkU3RyS2V5GAQgASgJ\r\n            YgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataNumberInfo), ConfigDataNumberInfo.Parser, new string[3] { "ID", "ComplexStrKey", "SimplifiedStrKey" }, null, null, null)
		}));
	}
}
