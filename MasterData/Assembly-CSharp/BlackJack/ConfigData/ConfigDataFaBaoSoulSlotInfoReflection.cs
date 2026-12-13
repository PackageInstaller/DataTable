using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataFaBaoSoulSlotInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataFaBaoSoulSlotInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiFDb25maWdEYXRhRmFCYW9Tb3VsU2xvdEluZm8ucHJvdG8SFEJsYWNrSmFj\n            ay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRh\n            RGVmaW5lLnByb3RvIpwBChtDb25maWdEYXRhRmFCYW9Tb3VsU2xvdEluZm8S\n            CgoCSUQYAiABKAUSNQoIU2xvdFR5cGUYAyABKA4yIy5CbGFja0phY2suQ29u\n            ZmlnRGF0YS5GYUJhb1NvdWxUeXBlEhQKDEV4dFNsb3RJbmZvcxgEIAMoBRIQ\n            CghTbG90SWNvbhgFIAEoCRISCgpOYW1lU3RyS2V5GAYgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataFaBaoSoulSlotInfo), ConfigDataFaBaoSoulSlotInfo.Parser, new string[5] { "ID", "SlotType", "ExtSlotInfos", "SlotIcon", "NameStrKey" }, null, null, null)
		}));
	}
}
