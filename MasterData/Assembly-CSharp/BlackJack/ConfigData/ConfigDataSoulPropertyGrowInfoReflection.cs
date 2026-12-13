using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSoulPropertyGrowInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSoulPropertyGrowInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiRDb25maWdEYXRhU291bFByb3BlcnR5R3Jvd0luZm8ucHJvdG8SFEJsYWNr\r\n            SmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJE\r\n            YXRhRGVmaW5lLnByb3RvImUKHkNvbmZpZ0RhdGFTb3VsUHJvcGVydHlHcm93\r\n            SW5mbxIKCgJJRBgCIAEoBRIPCgdHcm91cElkGAMgASgFEg0KBUxldmVsGAQg\r\n            ASgFEhcKD0dyb3dDb2VmZmljaWVudBgFIAEoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSoulPropertyGrowInfo), ConfigDataSoulPropertyGrowInfo.Parser, new string[4] { "ID", "GroupId", "Level", "GrowCoefficient" }, null, null, null)
		}));
	}
}
