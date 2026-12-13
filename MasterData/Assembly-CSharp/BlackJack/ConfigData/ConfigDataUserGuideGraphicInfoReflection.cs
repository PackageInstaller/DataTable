using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataUserGuideGraphicInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataUserGuideGraphicInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiRDb25maWdEYXRhVXNlckd1aWRlR3JhcGhpY0luZm8ucHJvdG8SFEJsYWNr\r\n            SmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJE\r\n            YXRhRGVmaW5lLnByb3RvIj0KHkNvbmZpZ0RhdGFVc2VyR3VpZGVHcmFwaGlj\r\n            SW5mbxIKCgJJRBgCIAEoBRIPCgdSZXNQYXRoGAMgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataUserGuideGraphicInfo), ConfigDataUserGuideGraphicInfo.Parser, new string[2] { "ID", "ResPath" }, null, null, null)
		}));
	}
}
