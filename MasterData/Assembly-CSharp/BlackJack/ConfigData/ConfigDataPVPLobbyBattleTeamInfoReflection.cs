using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataPVPLobbyBattleTeamInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataPVPLobbyBattleTeamInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiZDb25maWdEYXRhUFZQTG9iYnlCYXR0bGVUZWFtSW5mby5wcm90bxIUQmxh\n            Y2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1\n            YkRhdGFEZWZpbmUucHJvdG8iRQogQ29uZmlnRGF0YVBWUExvYmJ5QmF0dGxl\n            VGVhbUluZm8SCgoCSUQYAiABKAUSFQoNTWF4VGVhbU1lbWJlchgDIAEoBWIG\n            cHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataPVPLobbyBattleTeamInfo), ConfigDataPVPLobbyBattleTeamInfo.Parser, new string[2] { "ID", "MaxTeamMember" }, null, null, null)
		}));
	}
}
