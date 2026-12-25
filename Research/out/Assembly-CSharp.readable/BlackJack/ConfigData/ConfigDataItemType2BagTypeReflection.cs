using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataItemType2BagTypeReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataItemType2BagTypeReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiBDb25maWdEYXRhSXRlbVR5cGUyQmFnVHlwZS5wcm90bxIUQmxhY2tKYWNr\r\n            LkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFE\r\n            ZWZpbmUucHJvdG8iigEKGkNvbmZpZ0RhdGFJdGVtVHlwZTJCYWdUeXBlEgoK\r\n            AklEGAIgASgFEjAKCEl0ZW1UeXBlGAMgASgOMh4uQmxhY2tKYWNrLkNvbmZp\r\n            Z0RhdGEuSXRlbVR5cGUSLgoHQmFnVHlwZRgEIAEoDjIdLkJsYWNrSmFjay5D\r\n            b25maWdEYXRhLkJhZ1R5cGViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataItemType2BagType), ConfigDataItemType2BagType.Parser, new string[3] { "ID", "ItemType", "BagType" }, null, null, null)
		}));
	}
}
