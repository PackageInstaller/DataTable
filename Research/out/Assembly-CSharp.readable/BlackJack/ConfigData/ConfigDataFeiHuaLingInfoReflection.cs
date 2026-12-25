using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataFeiHuaLingInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataFeiHuaLingInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch5Db25maWdEYXRhRmVpSHVhTGluZ0luZm8ucHJvdG8SFEJsYWNrSmFjay5D\r\n            b25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRhRGVm\r\n            aW5lLnByb3RvInwKGENvbmZpZ0RhdGFGZWlIdWFMaW5nSW5mbxIKCgJJRBgC\r\n            IAEoBRIZChFSZWxhdGVkQWN0aXZpdHlJZBgDIAEoBRIRCglNaXNzaW9uSWQY\r\n            BCABKAUSDwoHT3BlbkRheRgFIAEoBRIVCg1Db250ZW50U3RyS2V5GAYgASgJ\r\n            YgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataFeiHuaLingInfo), ConfigDataFeiHuaLingInfo.Parser, new string[5] { "ID", "RelatedActivityId", "MissionId", "OpenDay", "ContentStrKey" }, null, null, null)
		}));
	}
}
