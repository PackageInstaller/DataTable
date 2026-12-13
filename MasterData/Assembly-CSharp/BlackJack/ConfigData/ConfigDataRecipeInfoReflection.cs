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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            ChpDb25maWdEYXRhUmVjaXBlSW5mby5wcm90bxIUQmxhY2tKYWNrLkNvbmZp\n            Z0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFEZWZpbmUu\n            cHJvdG8i7wEKFENvbmZpZ0RhdGFSZWNpcGVJbmZvEgoKAklEGAIgASgFEhMK\n            C0NvbXBvc2VEcm9wGAMgASgFEhIKCklzQ29tc3VtZWQYBCABKAgSMQoJTmVl\n            ZEl0ZW1zGAUgAygLMh4uQmxhY2tKYWNrLkNvbmZpZ0RhdGEuSXRlbUluZm8S\n            PAoQTmVlZEN1cnJlbmN5VHlwZRgGIAEoDjIiLkJsYWNrSmFjay5Db25maWdE\n            YXRhLkN1cnJlbmN5VHlwZRIZChFOZWVkQ3VycmVuY3lDb3VudBgHIAEoBRIW\n            Cg5JdGVtRGVzY1N0cktleRgIIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataRecipeInfo), ConfigDataRecipeInfo.Parser, new string[7] { "ID", "ComposeDrop", "IsComsumed", "NeedItems", "NeedCurrencyType", "NeedCurrencyCount", "ItemDescStrKey" }, null, null, null)
		}));
	}
}
