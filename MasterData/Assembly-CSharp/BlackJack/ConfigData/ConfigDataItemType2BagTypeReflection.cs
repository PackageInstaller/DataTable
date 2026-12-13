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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiBDb25maWdEYXRhSXRlbVR5cGUyQmFnVHlwZS5wcm90bxIUQmxhY2tKYWNr\n            LkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFE\n            ZWZpbmUucHJvdG8iigEKGkNvbmZpZ0RhdGFJdGVtVHlwZTJCYWdUeXBlEgoK\n            AklEGAIgASgFEjAKCEl0ZW1UeXBlGAMgASgOMh4uQmxhY2tKYWNrLkNvbmZp\n            Z0RhdGEuSXRlbVR5cGUSLgoHQmFnVHlwZRgEIAEoDjIdLkJsYWNrSmFjay5D\n            b25maWdEYXRhLkJhZ1R5cGViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataItemType2BagType), ConfigDataItemType2BagType.Parser, new string[3] { "ID", "ItemType", "BagType" }, null, null, null)
		}));
	}
}
