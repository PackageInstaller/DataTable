using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCollectionBadgeInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCollectionBadgeInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiNDb25maWdEYXRhQ29sbGVjdGlvbkJhZGdlSW5mby5wcm90bxIUQmxhY2tK\r\n            YWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRh\r\n            dGFEZWZpbmUucHJvdG8icgodQ29uZmlnRGF0YUNvbGxlY3Rpb25CYWRnZUlu\r\n            Zm8SCgoCSUQYAiABKAUSMQoMRGlzcGxheUNvbmRzGAMgAygLMhsuQmxhY2tK\r\n            YWNrLkNvbmZpZ0RhdGEuQ29uZHMSEgoKTmFtZVN0cktleRgEIAEoCWIGcHJv\r\n            dG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCollectionBadgeInfo), ConfigDataCollectionBadgeInfo.Parser, new string[3] { "ID", "DisplayConds", "NameStrKey" }, null, null, null)
		}));
	}
}
