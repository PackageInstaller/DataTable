using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTreasureBoxAutoDecomposeInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTreasureBoxAutoDecomposeInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CixDb25maWdEYXRhVHJlYXN1cmVCb3hBdXRvRGVjb21wb3NlSW5mby5wcm90\n            bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJv\n            dG8aE1N1YkRhdGFEZWZpbmUucHJvdG8iNAomQ29uZmlnRGF0YVRyZWFzdXJl\n            Qm94QXV0b0RlY29tcG9zZUluZm8SCgoCSUQYAiABKAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTreasureBoxAutoDecomposeInfo), ConfigDataTreasureBoxAutoDecomposeInfo.Parser, new string[1] { "ID" }, null, null, null)
		}));
	}
}
