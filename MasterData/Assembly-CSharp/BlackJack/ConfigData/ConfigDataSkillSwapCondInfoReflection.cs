using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSkillSwapCondInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSkillSwapCondInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiFDb25maWdEYXRhU2tpbGxTd2FwQ29uZEluZm8ucHJvdG8SFEJsYWNrSmFj\r\n            ay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRh\r\n            RGVmaW5lLnByb3RvInQKG0NvbmZpZ0RhdGFTa2lsbFN3YXBDb25kSW5mbxIK\r\n            CgJJRBgCIAEoBRI5CghDb25kVHlwZRgDIAEoDjInLkJsYWNrSmFjay5Db25m\r\n            aWdEYXRhLlNraWxsU3dhcENvbmRUeXBlEg4KBlBhcmFtMRgEIAEoBWIGcHJv\r\n            dG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSkillSwapCondInfo), ConfigDataSkillSwapCondInfo.Parser, new string[3] { "ID", "CondType", "Param1" }, null, null, null)
		}));
	}
}
