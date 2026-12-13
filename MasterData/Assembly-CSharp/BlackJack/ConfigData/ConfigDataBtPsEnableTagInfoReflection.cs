using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBtPsEnableTagInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBtPsEnableTagInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiFDb25maWdEYXRhQnRQc0VuYWJsZVRhZ0luZm8ucHJvdG8SFEJsYWNrSmFj\n            ay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRh\n            RGVmaW5lLnByb3RvImkKG0NvbmZpZ0RhdGFCdFBzRW5hYmxlVGFnSW5mbxIK\n            CgJJRBgCIAEoBRIsCgZCdE5hbWUYAyABKA4yHC5CbGFja0phY2suQ29uZmln\n            RGF0YS5CdE5hbWUSEAoISXNFbmFibGUYBCABKAhiBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBtPsEnableTagInfo), ConfigDataBtPsEnableTagInfo.Parser, new string[3] { "ID", "BtName", "IsEnable" }, null, null, null)
		}));
	}
}
