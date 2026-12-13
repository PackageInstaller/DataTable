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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiFDb25maWdEYXRhRmFCYW9Tb3VsU2xvdEluZm8ucHJvdG8SFEJsYWNrSmFj\r\n            ay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRh\r\n            RGVmaW5lLnByb3RvIpwBChtDb25maWdEYXRhRmFCYW9Tb3VsU2xvdEluZm8S\r\n            CgoCSUQYAiABKAUSNQoIU2xvdFR5cGUYAyABKA4yIy5CbGFja0phY2suQ29u\r\n            ZmlnRGF0YS5GYUJhb1NvdWxUeXBlEhQKDEV4dFNsb3RJbmZvcxgEIAMoBRIQ\r\n            CghTbG90SWNvbhgFIAEoCRISCgpOYW1lU3RyS2V5GAYgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataFaBaoSoulSlotInfo), ConfigDataFaBaoSoulSlotInfo.Parser, new string[5] { "ID", "SlotType", "ExtSlotInfos", "SlotIcon", "NameStrKey" }, null, null, null)
		}));
	}
}
