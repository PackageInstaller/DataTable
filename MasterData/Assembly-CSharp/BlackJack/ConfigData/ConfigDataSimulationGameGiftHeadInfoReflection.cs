using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSimulationGameGiftHeadInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSimulationGameGiftHeadInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CipDb25maWdEYXRhU2ltdWxhdGlvbkdhbWVHaWZ0SGVhZEluZm8ucHJvdG8S\r\n            FEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3Rv\r\n            GhNTdWJEYXRhRGVmaW5lLnByb3RvIlgKJENvbmZpZ0RhdGFTaW11bGF0aW9u\r\n            R2FtZUdpZnRIZWFkSW5mbxIKCgJJRBgCIAEoBRIQCghIZWFkSWNvbhgDIAEo\r\n            CRISCgpOYW1lU3RyS2V5GAQgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSimulationGameGiftHeadInfo), ConfigDataSimulationGameGiftHeadInfo.Parser, new string[3] { "ID", "HeadIcon", "NameStrKey" }, null, null, null)
		}));
	}
}
