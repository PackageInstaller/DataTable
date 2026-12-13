using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataRandomSecondNameInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataRandomSecondNameInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiRDb25maWdEYXRhUmFuZG9tU2Vjb25kTmFtZUluZm8ucHJvdG8SFEJsYWNr\n            SmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJE\n            YXRhRGVmaW5lLnByb3RvIlAKHkNvbmZpZ0RhdGFSYW5kb21TZWNvbmROYW1l\n            SW5mbxIKCgJJRBgCIAEoBRIiChpSYW5kb21TZWNvbmROYW1lSW5mb1N0cktl\n            eRgDIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataRandomSecondNameInfo), ConfigDataRandomSecondNameInfo.Parser, new string[2] { "ID", "RandomSecondNameInfoStrKey" }, null, null, null)
		}));
	}
}
