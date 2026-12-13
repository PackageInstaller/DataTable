using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCrosswordMapInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCrosswordMapInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiBDb25maWdEYXRhQ3Jvc3N3b3JkTWFwSW5mby5wcm90bxIUQmxhY2tKYWNr\n            LkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFE\n            ZWZpbmUucHJvdG8iZQoaQ29uZmlnRGF0YUNyb3Nzd29yZE1hcEluZm8SCgoC\n            SUQYAiABKAUSDQoFU2l6ZVgYAyABKAUSDQoFU2l6ZVkYBCABKAUSHQoVRGVm\n            YXVsdFVubG9ja1dvcmRMaXN0GAUgAygFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCrosswordMapInfo), ConfigDataCrosswordMapInfo.Parser, new string[4] { "ID", "SizeX", "SizeY", "DefaultUnlockWordList" }, null, null, null)
		}));
	}
}
