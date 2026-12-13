using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTearlessGateEventGroupInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTearlessGateEventGroupInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CipDb25maWdEYXRhVGVhcmxlc3NHYXRlRXZlbnRHcm91cEluZm8ucHJvdG8S\r\n            FEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3Rv\r\n            GhNTdWJEYXRhRGVmaW5lLnByb3RvIpoBCiRDb25maWdEYXRhVGVhcmxlc3NH\r\n            YXRlRXZlbnRHcm91cEluZm8SCgoCSUQYAiABKAUSQgoTRXZlbnRSYW5kb21J\r\n            bmZvTGlzdBgDIAMoCzIlLkJsYWNrSmFjay5Db25maWdEYXRhLkV2ZW50UmFu\r\n            ZG9tSW5mbxIQCghNaW5Db3VudBgEIAEoBRIQCghNYXhDb3VudBgFIAEoBWIG\r\n            cHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTearlessGateEventGroupInfo), ConfigDataTearlessGateEventGroupInfo.Parser, new string[4] { "ID", "EventRandomInfoList", "MinCount", "MaxCount" }, null, null, null)
		}));
	}
}
