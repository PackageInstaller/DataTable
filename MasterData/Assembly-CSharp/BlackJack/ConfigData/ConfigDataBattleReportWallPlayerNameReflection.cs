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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CipDb25maWdEYXRhQmF0dGxlUmVwb3J0V2FsbFBsYXllck5hbWUucHJvdG8S\n            FEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3Rv\n            GhNTdWJEYXRhRGVmaW5lLnByb3RvIkYKJENvbmZpZ0RhdGFCYXR0bGVSZXBv\n            cnRXYWxsUGxheWVyTmFtZRIKCgJJRBgCIAEoBRISCgpOYW1lU3RyS2V5GAMg\n            ASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBattleReportWallPlayerName), ConfigDataBattleReportWallPlayerName.Parser, new string[2] { "ID", "NameStrKey" }, null, null, null)
		}));
	}
}
