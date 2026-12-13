using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTearlessGateFacultyInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTearlessGateFacultyInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CidDb25maWdEYXRhVGVhcmxlc3NHYXRlRmFjdWx0eUluZm8ucHJvdG8SFEJs\n            YWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNT\n            dWJEYXRhRGVmaW5lLnByb3RvImEKIUNvbmZpZ0RhdGFUZWFybGVzc0dhdGVG\n            YWN1bHR5SW5mbxIKCgJJRBgCIAEoBRIMCgRJY29uGAMgASgJEg4KBlVJUGF0\n            aBgEIAEoCRISCgpOYW1lU3RyS2V5GAUgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTearlessGateFacultyInfo), ConfigDataTearlessGateFacultyInfo.Parser, new string[4] { "ID", "Icon", "UIPath", "NameStrKey" }, null, null, null)
		}));
	}
}
