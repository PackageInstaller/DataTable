using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBattleLoadingUIInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBattleLoadingUIInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiNDb25maWdEYXRhQmF0dGxlTG9hZGluZ1VJSW5mby5wcm90bxIUQmxhY2tK\r\n            YWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRh\r\n            dGFEZWZpbmUucHJvdG8ilAEKHUNvbmZpZ0RhdGFCYXR0bGVMb2FkaW5nVUlJ\r\n            bmZvEgoKAklEGAIgASgFEhkKEUlzU2hvd0xvYWRpbmdNYXNrGAMgASgIEhkK\r\n            EUlzU2hvd0xvYWRpbmdUZXh0GAQgASgIEhcKD0N1c3RvbUxvYWRpbmdVSRgF\r\n            IAEoCRIYChBUaXRsZUxvYWRpbmdUZXh0GAYgAygFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBattleLoadingUIInfo), ConfigDataBattleLoadingUIInfo.Parser, new string[5] { "ID", "IsShowLoadingMask", "IsShowLoadingText", "CustomLoadingUI", "TitleLoadingText" }, null, null, null)
		}));
	}
}
