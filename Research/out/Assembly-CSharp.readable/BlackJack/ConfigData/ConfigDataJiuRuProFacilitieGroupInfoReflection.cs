using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataJiuRuProFacilitieGroupInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataJiuRuProFacilitieGroupInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CipDb25maWdEYXRhSml1UnVQcm9GYWNpbGl0aWVHcm91cEluZm8ucHJvdG8S\r\n            FEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3Rv\r\n            GhNTdWJEYXRhRGVmaW5lLnByb3RvIk8KJENvbmZpZ0RhdGFKaXVSdVByb0Zh\r\n            Y2lsaXRpZUdyb3VwSW5mbxIKCgJJRBgCIAEoBRIbChNSYW5kb21GYWNpbGl0\r\n            aWVMaXN0GAMgAygFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataJiuRuProFacilitieGroupInfo), ConfigDataJiuRuProFacilitieGroupInfo.Parser, new string[2] { "ID", "RandomFacilitieList" }, null, null, null)
		}));
	}
}
