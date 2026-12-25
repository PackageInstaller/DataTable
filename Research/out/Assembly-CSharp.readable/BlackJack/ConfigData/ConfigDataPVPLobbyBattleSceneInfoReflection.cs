using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataPVPLobbyBattleSceneInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataPVPLobbyBattleSceneInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CidDb25maWdEYXRhUFZQTG9iYnlCYXR0bGVTY2VuZUluZm8ucHJvdG8SFEJs\r\n            YWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNT\r\n            dWJEYXRhRGVmaW5lLnByb3RvIlgKIUNvbmZpZ0RhdGFQVlBMb2JieUJhdHRs\r\n            ZVNjZW5lSW5mbxIKCgJJRBgCIAEoBRIQCghNYXBJbWFnZRgDIAEoCRIVCg1N\r\n            YXBOYW1lU3RyS2V5GAQgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataPVPLobbyBattleSceneInfo), ConfigDataPVPLobbyBattleSceneInfo.Parser, new string[3] { "ID", "MapImage", "MapNameStrKey" }, null, null, null)
		}));
	}
}
