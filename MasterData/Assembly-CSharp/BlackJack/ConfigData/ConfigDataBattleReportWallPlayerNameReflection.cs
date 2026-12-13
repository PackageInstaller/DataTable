using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBattleReportWallPlayerNameReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBattleReportWallPlayerNameReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CipDb25maWdEYXRhQmF0dGxlUmVwb3J0V2FsbFBsYXllck5hbWUucHJvdG8S\r\n            FEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3Rv\r\n            GhNTdWJEYXRhRGVmaW5lLnByb3RvIkYKJENvbmZpZ0RhdGFCYXR0bGVSZXBv\r\n            cnRXYWxsUGxheWVyTmFtZRIKCgJJRBgCIAEoBRISCgpOYW1lU3RyS2V5GAMg\r\n            ASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBattleReportWallPlayerName), ConfigDataBattleReportWallPlayerName.Parser, new string[2] { "ID", "NameStrKey" }, null, null, null)
		}));
	}
}
