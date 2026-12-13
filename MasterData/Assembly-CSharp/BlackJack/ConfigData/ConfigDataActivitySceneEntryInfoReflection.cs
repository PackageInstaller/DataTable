using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataActivitySceneEntryInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataActivitySceneEntryInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiZDb25maWdEYXRhQWN0aXZpdHlTY2VuZUVudHJ5SW5mby5wcm90bxIUQmxh\n            Y2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1\n            YkRhdGFEZWZpbmUucHJvdG8iZgogQ29uZmlnRGF0YUFjdGl2aXR5U2NlbmVF\n            bnRyeUluZm8SCgoCSUQYAiABKAUSEAoIUG9zSW5mb3MYAyADKAUSEwoLRnVu\n            VHlwZUxpc3QYBCADKAUSDwoHQkdNdXNpYxgFIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataActivitySceneEntryInfo), ConfigDataActivitySceneEntryInfo.Parser, new string[4] { "ID", "PosInfos", "FunTypeList", "BGMusic" }, null, null, null)
		}));
	}
}
