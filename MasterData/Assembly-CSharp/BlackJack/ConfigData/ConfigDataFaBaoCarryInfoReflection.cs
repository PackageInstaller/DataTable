using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataFaBaoCarryInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataFaBaoCarryInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch5Db25maWdEYXRhRmFCYW9DYXJyeUluZm8ucHJvdG8SFEJsYWNrSmFjay5D\r\n            b25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRhRGVm\r\n            aW5lLnByb3RvIswBChhDb25maWdEYXRhRmFCYW9DYXJyeUluZm8SCgoCSUQY\r\n            AiABKAUSDwoHQ2FycnlJZBgDIAEoBRIOCgZTbG90SWQYBCABKAUSFgoOU2xv\r\n            dENvbmRpdGlvbnMYBSABKAUSEQoJU2xvdFJhdGlvGAYgASgFEj8KElVubG9j\r\n            a0NvbmRJbmZvTGlzdBgHIAMoCzIjLkJsYWNrSmFjay5Db25maWdEYXRhLkZh\r\n            QmFvQ29uZEluZm8SFwoPVW5Mb2NrVGlwU3RyS2V5GAggASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataFaBaoCarryInfo), ConfigDataFaBaoCarryInfo.Parser, new string[7] { "ID", "CarryId", "SlotId", "SlotConditions", "SlotRatio", "UnlockCondInfoList", "UnLockTipStrKey" }, null, null, null)
		}));
	}
}
