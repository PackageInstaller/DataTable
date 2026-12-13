using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataDiceTableSettingReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataDiceTableSettingReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiBDb25maWdEYXRhRGljZVRhYmxlU2V0dGluZy5wcm90bxIUQmxhY2tKYWNr\n            LkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFE\n            ZWZpbmUucHJvdG8izAEKGkNvbmZpZ0RhdGFEaWNlVGFibGVTZXR0aW5nEgoK\n            AklEGAIgASgFEhIKCkFjdGl2aXR5SUQYAyABKAUSNQoGVUlUeXBlGAQgASgO\n            MiUuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuRGljZVRhYmxlVUlUeXBlEhkKEU9s\n            ZENhdENoZWNrSXRlbUlkGAUgASgFEjwKFERpY2VDb25zdW1lSXRlbUluZm9z\n            GAYgAygLMh4uQmxhY2tKYWNrLkNvbmZpZ0RhdGEuSXRlbUluZm9iBnByb3Rv\n            Mw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataDiceTableSetting), ConfigDataDiceTableSetting.Parser, new string[5] { "ID", "ActivityID", "UIType", "OldCatCheckItemId", "DiceConsumeItemInfos" }, null, null, null)
		}));
	}
}
