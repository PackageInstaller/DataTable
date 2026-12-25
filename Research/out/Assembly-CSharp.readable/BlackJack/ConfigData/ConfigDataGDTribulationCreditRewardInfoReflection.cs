using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataGDTribulationCreditRewardInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataGDTribulationCreditRewardInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ci1Db25maWdEYXRhR0RUcmlidWxhdGlvbkNyZWRpdFJld2FyZEluZm8ucHJv\r\n            dG8SFEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnBy\r\n            b3RvGhNTdWJEYXRhRGVmaW5lLnByb3RvIp0BCidDb25maWdEYXRhR0RUcmli\r\n            dWxhdGlvbkNyZWRpdFJld2FyZEluZm8SCgoCSUQYAiABKAUSDwoHR3JvdXBJ\r\n            ZBgDIAEoBRISCgpTdGFnZUluZGV4GAQgASgFEhMKC1N0YWdlQ3JlZGl0GAUg\r\n            ASgFEg4KBkRyb3BJZBgGIAEoBRIcChRSZXNpZGVudENvbXBlbnNhdGlvbhgH\r\n            IAMoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataGDTribulationCreditRewardInfo), ConfigDataGDTribulationCreditRewardInfo.Parser, new string[6] { "ID", "GroupId", "StageIndex", "StageCredit", "DropId", "ResidentCompensation" }, null, null, null)
		}));
	}
}
