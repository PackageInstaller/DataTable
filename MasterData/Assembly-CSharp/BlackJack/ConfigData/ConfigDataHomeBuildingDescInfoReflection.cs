using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataHomeBuildingDescInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataHomeBuildingDescInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiRDb25maWdEYXRhSG9tZUJ1aWxkaW5nRGVzY0luZm8ucHJvdG8SFEJsYWNr\n            SmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJE\n            YXRhRGVmaW5lLnByb3RvIlwKHkNvbmZpZ0RhdGFIb21lQnVpbGRpbmdEZXNj\n            SW5mbxIKCgJJRBgCIAEoBRITCgtUaXRsZVN0cktleRgDIAEoCRIZChFEZXNj\n            cmlwdGlvblN0cktleRgEIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataHomeBuildingDescInfo), ConfigDataHomeBuildingDescInfo.Parser, new string[3] { "ID", "TitleStrKey", "DescriptionStrKey" }, null, null, null)
		}));
	}
}
