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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiBDb25maWdEYXRhRGljZVRhYmxlU2V0dGluZy5wcm90bxIUQmxhY2tKYWNr\r\n            LkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFE\r\n            ZWZpbmUucHJvdG8izAEKGkNvbmZpZ0RhdGFEaWNlVGFibGVTZXR0aW5nEgoK\r\n            AklEGAIgASgFEhIKCkFjdGl2aXR5SUQYAyABKAUSNQoGVUlUeXBlGAQgASgO\r\n            MiUuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuRGljZVRhYmxlVUlUeXBlEhkKEU9s\r\n            ZENhdENoZWNrSXRlbUlkGAUgASgFEjwKFERpY2VDb25zdW1lSXRlbUluZm9z\r\n            GAYgAygLMh4uQmxhY2tKYWNrLkNvbmZpZ0RhdGEuSXRlbUluZm9iBnByb3Rv\r\n            Mw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataDiceTableSetting), ConfigDataDiceTableSetting.Parser, new string[5] { "ID", "ActivityID", "UIType", "OldCatCheckItemId", "DiceConsumeItemInfos" }, null, null, null)
		}));
	}
}
