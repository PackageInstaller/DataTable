using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataChasmPointInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataChasmPointInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ch5Db25maWdEYXRhQ2hhc21Qb2ludEluZm8ucHJvdG8SFEJsYWNrSmFjay5D\n            b25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRhRGVm\n            aW5lLnByb3RvIlAKGENvbmZpZ0RhdGFDaGFzbVBvaW50SW5mbxIKCgJJRBgC\n            IAEoBRITCgtTeXN0ZW1Qb2ludBgDIAEoBRITCgtQbGF5ZXJQb2ludBgEIAEo\n            CWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataChasmPointInfo), ConfigDataChasmPointInfo.Parser, new string[3] { "ID", "SystemPoint", "PlayerPoint" }, null, null, null)
		}));
	}
}
