using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataJiuruCompanionEnterInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataJiuruCompanionEnterInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CidDb25maWdEYXRhSml1cnVDb21wYW5pb25FbnRlckluZm8ucHJvdG8SFEJs\r\n            YWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNT\r\n            dWJEYXRhRGVmaW5lLnByb3RvIkMKIUNvbmZpZ0RhdGFKaXVydUNvbXBhbmlv\r\n            bkVudGVySW5mbxIKCgJJRBgCIAEoBRISCgpOYW1lU3RyS2V5GAMgASgJYgZw\r\n            cm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataJiuruCompanionEnterInfo), ConfigDataJiuruCompanionEnterInfo.Parser, new string[2] { "ID", "NameStrKey" }, null, null, null)
		}));
	}
}
