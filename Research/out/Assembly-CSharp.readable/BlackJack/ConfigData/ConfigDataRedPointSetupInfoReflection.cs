using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataRedPointSetupInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataRedPointSetupInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiFDb25maWdEYXRhUmVkUG9pbnRTZXR1cEluZm8ucHJvdG8SFEJsYWNrSmFj\r\n            ay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRh\r\n            RGVmaW5lLnByb3RvIl4KG0NvbmZpZ0RhdGFSZWRQb2ludFNldHVwSW5mbxIK\r\n            CgJJRBgCIAEoBRIbChNBY3Rpdml0eVJld2FyZFR5cGVzGAMgAygFEhYKDkxp\r\n            Z2h0Tm90aWZ5SWRzGAQgAygFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataRedPointSetupInfo), ConfigDataRedPointSetupInfo.Parser, new string[3] { "ID", "ActivityRewardTypes", "LightNotifyIds" }, null, null, null)
		}));
	}
}
