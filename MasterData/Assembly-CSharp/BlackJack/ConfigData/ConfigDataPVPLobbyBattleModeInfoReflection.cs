using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataPVPLobbyBattleModeInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataPVPLobbyBattleModeInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiZDb25maWdEYXRhUFZQTG9iYnlCYXR0bGVNb2RlSW5mby5wcm90bxIUQmxh\n            Y2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1\n            YkRhdGFEZWZpbmUucHJvdG8idQogQ29uZmlnRGF0YVBWUExvYmJ5QmF0dGxl\n            TW9kZUluZm8SCgoCSUQYAiABKAUSFAoMQmF0dGxlVGVhbUlkGAMgASgFEhUK\n            DUJhbnBpY0dyb3VwSWQYBCABKAUSGAoQRm9ybWF0aW9uQ2hhck51bRgFIAEo\n            BWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataPVPLobbyBattleModeInfo), ConfigDataPVPLobbyBattleModeInfo.Parser, new string[4] { "ID", "BattleTeamId", "BanpicGroupId", "FormationCharNum" }, null, null, null)
		}));
	}
}
