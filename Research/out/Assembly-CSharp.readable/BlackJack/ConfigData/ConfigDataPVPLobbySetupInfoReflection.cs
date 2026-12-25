using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataPVPLobbySetupInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataPVPLobbySetupInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiFDb25maWdEYXRhUFZQTG9iYnlTZXR1cEluZm8ucHJvdG8SFEJsYWNrSmFj\r\n            ay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRh\r\n            RGVmaW5lLnByb3RvIosEChtDb25maWdEYXRhUFZQTG9iYnlTZXR1cEluZm8S\r\n            CgoCSUQYAiABKAUSOAoGRVNUeXBlGAMgASgOMiguQmxhY2tKYWNrLkNvbmZp\r\n            Z0RhdGEuRXF1aXBTZXBhcmF0b3JUeXBlEkEKC0JhdHRsZU1vZGVzGAQgAygO\r\n            MiwuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuUFZQTG9iYnlCYXR0bGVNb2RlVHlw\r\n            ZRITCgtSb3VuZFRvdGFscxgFIAMoBRISCgpSb3VuZFRpbWVzGAYgAygFEhMK\r\n            C0JhY2t1cFRpbWVzGAcgAygFEhYKDkZvcm1hdGlvbkNoYXJzGAggAygFEhUK\r\n            DUlnbm9yZUNoYXJNYXgYCSABKAUSFgoOQmF0dGxlU2NlbmVJZHMYCiADKAUS\r\n            EwoLUm9vbU5hbWVNYXgYCyABKAUSEgoKUm9vbVB3ZE1heBgMIAEoBRITCgtS\r\n            b29tVXNlck51bRgNIAEoBRIUCgxRdWVyeVJvb21OdW0YDiABKAUSFQoNU3Rh\r\n            cnRCYXR0bGVPVBgPIAEoBRIYChBMb2JieVJlZnJlc2hUaW1lGBAgASgFEiAK\r\n            GExvYmJ5Um9vbUF1dG9SZWZyZXNoVGltZRgRIAEoBRI3Cg9EZWZhdWx0U2V0\r\n            dGluZ3MYEiADKAsyHi5CbGFja0phY2suQ29uZmlnRGF0YS5TZXR0aW5nc2IG\r\n            cHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataPVPLobbySetupInfo), ConfigDataPVPLobbySetupInfo.Parser, new string[17]
			{
				"ID", "ESType", "BattleModes", "RoundTotals", "RoundTimes", "BackupTimes", "FormationChars", "IgnoreCharMax", "BattleSceneIds", "RoomNameMax",
				"RoomPwdMax", "RoomUserNum", "QueryRoomNum", "StartBattleOT", "LobbyRefreshTime", "LobbyRoomAutoRefreshTime", "DefaultSettings"
			}, null, null, null)
		}));
	}
}
