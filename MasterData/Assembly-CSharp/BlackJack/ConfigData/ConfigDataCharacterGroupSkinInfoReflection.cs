using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCharacterGroupSkinInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCharacterGroupSkinInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiZDb25maWdEYXRhQ2hhcmFjdGVyR3JvdXBTa2luSW5mby5wcm90bxIUQmxh\n            Y2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1\n            YkRhdGFEZWZpbmUucHJvdG8iPwogQ29uZmlnRGF0YUNoYXJhY3Rlckdyb3Vw\n            U2tpbkluZm8SCgoCSUQYAiABKAUSDwoHU0tpbklkcxgDIAMoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCharacterGroupSkinInfo), ConfigDataCharacterGroupSkinInfo.Parser, new string[2] { "ID", "SKinIds" }, null, null, null)
		}));
	}
}
