using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataPVPLobbyRoomTagColorInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataPVPLobbyRoomTagColorInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CihDb25maWdEYXRhUFZQTG9iYnlSb29tVGFnQ29sb3JJbmZvLnByb3RvEhRC\n            bGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoT\n            U3ViRGF0YURlZmluZS5wcm90byJDCiJDb25maWdEYXRhUFZQTG9iYnlSb29t\n            VGFnQ29sb3JJbmZvEgoKAklEGAIgASgFEhEKCUNvbG9yUGF0aBgDIAEoCWIG\n            cHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataPVPLobbyRoomTagColorInfo), ConfigDataPVPLobbyRoomTagColorInfo.Parser, new string[2] { "ID", "ColorPath" }, null, null, null)
		}));
	}
}
