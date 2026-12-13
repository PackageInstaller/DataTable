using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCameraShakeSourceTypeInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCameraShakeSourceTypeInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CilDb25maWdEYXRhQ2FtZXJhU2hha2VTb3VyY2VUeXBlSW5mby5wcm90bxIU\r\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8a\r\n            E1N1YkRhdGFEZWZpbmUucHJvdG8idwojQ29uZmlnRGF0YUNhbWVyYVNoYWtl\r\n            U291cmNlVHlwZUluZm8SCgoCSUQYAiABKAUSMgoGUGFyYW1zGAMgAygLMiIu\r\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEuQ29uZmlnUGFyYW1zEhAKCEluY2x1ZGVa\r\n            GAQgASgIYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCameraShakeSourceTypeInfo), ConfigDataCameraShakeSourceTypeInfo.Parser, new string[3] { "ID", "Params", "IncludeZ" }, null, null, null)
		}));
	}
}
