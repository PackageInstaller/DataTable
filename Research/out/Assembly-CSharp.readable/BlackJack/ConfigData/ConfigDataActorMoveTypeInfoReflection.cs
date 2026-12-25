using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataActorMoveTypeInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataActorMoveTypeInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiFDb25maWdEYXRhQWN0b3JNb3ZlVHlwZUluZm8ucHJvdG8SFEJsYWNrSmFj\r\n            ay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRh\r\n            RGVmaW5lLnByb3RvIk8KG0NvbmZpZ0RhdGFBY3Rvck1vdmVUeXBlSW5mbxIK\r\n            CgJJRBgCIAEoBRIQCghJY29uUGF0aBgDIAEoCRISCgpOYW1lU3RyS2V5GAQg\r\n            ASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataActorMoveTypeInfo), ConfigDataActorMoveTypeInfo.Parser, new string[3] { "ID", "IconPath", "NameStrKey" }, null, null, null)
		}));
	}
}
