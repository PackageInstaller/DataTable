using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataGuildBattleRobotDefFormationInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataGuildBattleRobotDefFormationInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CjBDb25maWdEYXRhR3VpbGRCYXR0bGVSb2JvdERlZkZvcm1hdGlvbkluZm8u\r\n            cHJvdG8SFEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5l\r\n            LnByb3RvGhNTdWJEYXRhRGVmaW5lLnByb3RvIkwKKkNvbmZpZ0RhdGFHdWls\r\n            ZEJhdHRsZVJvYm90RGVmRm9ybWF0aW9uSW5mbxIKCgJJRBgCIAEoBRISCgpO\r\n            YW1lU3RyS2V5GAMgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataGuildBattleRobotDefFormationInfo), ConfigDataGuildBattleRobotDefFormationInfo.Parser, new string[2] { "ID", "NameStrKey" }, null, null, null)
		}));
	}
}
