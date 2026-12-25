using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataRefineDemonOrderEntryInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataRefineDemonOrderEntryInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CilDb25maWdEYXRhUmVmaW5lRGVtb25PcmRlckVudHJ5SW5mby5wcm90bxIU\r\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8a\r\n            E1N1YkRhdGFEZWZpbmUucHJvdG8iqAEKI0NvbmZpZ0RhdGFSZWZpbmVEZW1v\r\n            bk9yZGVyRW50cnlJbmZvEgoKAklEGAIgASgFEhQKDE1hdGVyaWFsTGlzdBgD\r\n            IAMoBRIVCg1EaXNwYXRjaEluZm9zGAQgAygFEhUKDUNvbmRPcmRlckxpc3QY\r\n            BSADKAUSFwoPUmVjaXBlRmlyZUluZm9zGAYgAygFEhgKEEdhbWVUb3RhbFNl\r\n            Y29uZHMYByABKAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataRefineDemonOrderEntryInfo), ConfigDataRefineDemonOrderEntryInfo.Parser, new string[6] { "ID", "MaterialList", "DispatchInfos", "CondOrderList", "RecipeFireInfos", "GameTotalSeconds" }, null, null, null)
		}));
	}
}
