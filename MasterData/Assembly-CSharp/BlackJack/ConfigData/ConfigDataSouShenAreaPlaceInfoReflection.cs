using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSouShenAreaPlaceInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSouShenAreaPlaceInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiRDb25maWdEYXRhU291U2hlbkFyZWFQbGFjZUluZm8ucHJvdG8SFEJsYWNr\r\n            SmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJE\r\n            YXRhRGVmaW5lLnByb3RvIkAKHkNvbmZpZ0RhdGFTb3VTaGVuQXJlYVBsYWNl\r\n            SW5mbxIKCgJJRBgCIAEoBRISCgpOYW1lU3RyS2V5GAMgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSouShenAreaPlaceInfo), ConfigDataSouShenAreaPlaceInfo.Parser, new string[2] { "ID", "NameStrKey" }, null, null, null)
		}));
	}
}
