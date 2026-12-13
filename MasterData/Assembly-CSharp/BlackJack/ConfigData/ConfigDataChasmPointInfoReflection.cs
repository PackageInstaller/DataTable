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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch5Db25maWdEYXRhQ2hhc21Qb2ludEluZm8ucHJvdG8SFEJsYWNrSmFjay5D\r\n            b25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRhRGVm\r\n            aW5lLnByb3RvIlAKGENvbmZpZ0RhdGFDaGFzbVBvaW50SW5mbxIKCgJJRBgC\r\n            IAEoBRITCgtTeXN0ZW1Qb2ludBgDIAEoBRITCgtQbGF5ZXJQb2ludBgEIAEo\r\n            CWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataChasmPointInfo), ConfigDataChasmPointInfo.Parser, new string[3] { "ID", "SystemPoint", "PlayerPoint" }, null, null, null)
		}));
	}
}
