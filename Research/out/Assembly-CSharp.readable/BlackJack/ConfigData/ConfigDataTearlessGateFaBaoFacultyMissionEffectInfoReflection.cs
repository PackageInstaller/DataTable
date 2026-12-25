using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTearlessGateFaBaoFacultyMissionEffectInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTearlessGateFaBaoFacultyMissionEffectInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CjlDb25maWdEYXRhVGVhcmxlc3NHYXRlRmFCYW9GYWN1bHR5TWlzc2lvbkVm\r\n            ZmVjdEluZm8ucHJvdG8SFEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdU\r\n            eXBlRGVmaW5lLnByb3RvGhNTdWJEYXRhRGVmaW5lLnByb3RvIlMKM0NvbmZp\r\n            Z0RhdGFUZWFybGVzc0dhdGVGYUJhb0ZhY3VsdHlNaXNzaW9uRWZmZWN0SW5m\r\n            bxIKCgJJRBgCIAEoBRIQCghFZmZlY3RJZBgDIAEoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTearlessGateFaBaoFacultyMissionEffectInfo), ConfigDataTearlessGateFaBaoFacultyMissionEffectInfo.Parser, new string[2] { "ID", "EffectId" }, null, null, null)
		}));
	}
}
