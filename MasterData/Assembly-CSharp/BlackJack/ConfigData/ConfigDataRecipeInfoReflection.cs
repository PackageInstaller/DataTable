using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataRecipeInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataRecipeInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChpDb25maWdEYXRhUmVjaXBlSW5mby5wcm90bxIUQmxhY2tKYWNrLkNvbmZp\r\n            Z0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFEZWZpbmUu\r\n            cHJvdG8i7wEKFENvbmZpZ0RhdGFSZWNpcGVJbmZvEgoKAklEGAIgASgFEhMK\r\n            C0NvbXBvc2VEcm9wGAMgASgFEhIKCklzQ29tc3VtZWQYBCABKAgSMQoJTmVl\r\n            ZEl0ZW1zGAUgAygLMh4uQmxhY2tKYWNrLkNvbmZpZ0RhdGEuSXRlbUluZm8S\r\n            PAoQTmVlZEN1cnJlbmN5VHlwZRgGIAEoDjIiLkJsYWNrSmFjay5Db25maWdE\r\n            YXRhLkN1cnJlbmN5VHlwZRIZChFOZWVkQ3VycmVuY3lDb3VudBgHIAEoBRIW\r\n            Cg5JdGVtRGVzY1N0cktleRgIIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataRecipeInfo), ConfigDataRecipeInfo.Parser, new string[7] { "ID", "ComposeDrop", "IsComsumed", "NeedItems", "NeedCurrencyType", "NeedCurrencyCount", "ItemDescStrKey" }, null, null, null)
		}));
	}
}
