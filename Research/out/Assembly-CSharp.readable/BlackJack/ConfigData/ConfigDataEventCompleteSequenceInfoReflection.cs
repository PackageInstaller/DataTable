using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataEventCompleteSequenceInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataEventCompleteSequenceInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CilDb25maWdEYXRhRXZlbnRDb21wbGV0ZVNlcXVlbmNlSW5mby5wcm90bxIU\r\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8a\r\n            E1N1YkRhdGFEZWZpbmUucHJvdG8iZwojQ29uZmlnRGF0YUV2ZW50Q29tcGxl\r\n            dGVTZXF1ZW5jZUluZm8SCgoCSUQYAiABKAUSDAoETmFtZRgDIAEoCRIUCgxX\r\n            b3JsZEdyb3VwSWQYBCABKAUSEAoIU2VxdWVuY2UYBSADKAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataEventCompleteSequenceInfo), ConfigDataEventCompleteSequenceInfo.Parser, new string[4] { "ID", "Name", "WorldGroupId", "Sequence" }, null, null, null)
		}));
	}
}
