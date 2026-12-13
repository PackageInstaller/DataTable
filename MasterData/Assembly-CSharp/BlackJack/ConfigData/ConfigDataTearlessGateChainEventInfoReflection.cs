using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTearlessGateChainEventInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTearlessGateChainEventInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CipDb25maWdEYXRhVGVhcmxlc3NHYXRlQ2hhaW5FdmVudEluZm8ucHJvdG8S\r\n            FEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3Rv\r\n            GhNTdWJEYXRhRGVmaW5lLnByb3RvIjIKJENvbmZpZ0RhdGFUZWFybGVzc0dh\r\n            dGVDaGFpbkV2ZW50SW5mbxIKCgJJRBgCIAEoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTearlessGateChainEventInfo), ConfigDataTearlessGateChainEventInfo.Parser, new string[1] { "ID" }, null, null, null)
		}));
	}
}
