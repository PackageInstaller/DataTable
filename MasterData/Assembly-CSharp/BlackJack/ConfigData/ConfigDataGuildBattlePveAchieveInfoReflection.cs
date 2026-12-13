using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataGuildBattlePveAchieveInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataGuildBattlePveAchieveInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CilDb25maWdEYXRhR3VpbGRCYXR0bGVQdmVBY2hpZXZlSW5mby5wcm90bxIU\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8a\n            E1N1YkRhdGFEZWZpbmUucHJvdG8iQAojQ29uZmlnRGF0YUd1aWxkQmF0dGxl\n            UHZlQWNoaWV2ZUluZm8SCgoCSUQYAiABKAUSDQoFU2NvcmUYAyABKAViBnBy\n            b3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataGuildBattlePveAchieveInfo), ConfigDataGuildBattlePveAchieveInfo.Parser, new string[2] { "ID", "Score" }, null, null, null)
		}));
	}
}
