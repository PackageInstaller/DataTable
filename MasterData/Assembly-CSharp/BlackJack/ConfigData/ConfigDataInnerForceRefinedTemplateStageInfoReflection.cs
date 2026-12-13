using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataInnerForceRefinedTemplateStageInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataInnerForceRefinedTemplateStageInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CjJDb25maWdEYXRhSW5uZXJGb3JjZVJlZmluZWRUZW1wbGF0ZVN0YWdlSW5m\n            by5wcm90bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZp\n            bmUucHJvdG8aE1N1YkRhdGFEZWZpbmUucHJvdG8itgIKLENvbmZpZ0RhdGFJ\n            bm5lckZvcmNlUmVmaW5lZFRlbXBsYXRlU3RhZ2VJbmZvEgoKAklEGAIgASgF\n            EhkKEVJlZmluZWRUZW1wbGF0ZUlkGAMgASgFEhsKE05lZWRJbm5lckZvcmNl\n            UG9pbnQYBCABKAUSHwoXVG90YWxQcm9wZXJ0aWVzUHJvZ3Jlc3MYBSABKAUS\n            MQoJTWF0ZXJpYWxzGAYgAygLMh4uQmxhY2tKYWNrLkNvbmZpZ0RhdGEuSXRl\n            bUluZm8SFQoNRW1wdHlTbG90TGlzdBgHIAMoBRJXChNGaXhQcm9wZXJ0aWVz\n            UG9pbnRzGAggAygLMjouQmxhY2tKYWNrLkNvbmZpZ0RhdGEuSW5uZXJGb3Jj\n            ZVNsb3RGaXhQcm9wZXJ0aWVzUG9pbnRJbmZvYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataInnerForceRefinedTemplateStageInfo), ConfigDataInnerForceRefinedTemplateStageInfo.Parser, new string[7] { "ID", "RefinedTemplateId", "NeedInnerForcePoint", "TotalPropertiesProgress", "Materials", "EmptySlotList", "FixPropertiesPoints" }, null, null, null)
		}));
	}
}
