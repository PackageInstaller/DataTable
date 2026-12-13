using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBagInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBagInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChdDb25maWdEYXRhQmFnSW5mby5wcm90bxIUQmxhY2tKYWNrLkNvbmZpZ0Rh\r\n            dGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFEZWZpbmUucHJv\r\n            dG8ieAoRQ29uZmlnRGF0YUJhZ0luZm8SCgoCSUQYAiABKAUSEAoIQ2FwYWNp\r\n            dHkYAyABKAUSLgoHQmFnVHlwZRgEIAEoDjIdLkJsYWNrSmFjay5Db25maWdE\r\n            YXRhLkJhZ1R5cGUSFQoNQmFnTmFtZVN0cktleRgFIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBagInfo), ConfigDataBagInfo.Parser, new string[4] { "ID", "Capacity", "BagType", "BagNameStrKey" }, null, null, null)
		}));
	}
}
