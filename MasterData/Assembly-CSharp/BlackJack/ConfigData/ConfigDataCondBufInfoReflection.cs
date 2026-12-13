using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCondBufInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCondBufInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            ChtDb25maWdEYXRhQ29uZEJ1ZkluZm8ucHJvdG8SFEJsYWNrSmFjay5Db25m\n            aWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRhRGVmaW5l\n            LnByb3RvInkKFUNvbmZpZ0RhdGFDb25kQnVmSW5mbxIKCgJJRBgCIAEoBRIO\n            CgZQYXJhbTEYAyABKAUSDgoGUGFyYW0yGAQgASgFEg4KBlBhcmFtMxgFIAEo\n            BRIQCghCdWZmTGlzdBgGIAMoBRISCgpEZXNjU3RyS2V5GAcgASgJYgZwcm90\n            bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCondBufInfo), ConfigDataCondBufInfo.Parser, new string[6] { "ID", "Param1", "Param2", "Param3", "BuffList", "DescStrKey" }, null, null, null)
		}));
	}
}
