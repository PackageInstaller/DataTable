using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTearlessGateFaBaoFacultyTotalLevelEffectInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTearlessGateFaBaoFacultyTotalLevelEffectInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CjxDb25maWdEYXRhVGVhcmxlc3NHYXRlRmFCYW9GYWN1bHR5VG90YWxMZXZl\n            bEVmZmVjdEluZm8ucHJvdG8SFEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25m\n            aWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRhRGVmaW5lLnByb3RvIlcKNkNv\n            bmZpZ0RhdGFUZWFybGVzc0dhdGVGYUJhb0ZhY3VsdHlUb3RhbExldmVsRWZm\n            ZWN0SW5mbxIKCgJJRBgCIAEoBRIRCglFZmZlY3RJZHMYAyADKAViBnByb3Rv\n            Mw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTearlessGateFaBaoFacultyTotalLevelEffectInfo), ConfigDataTearlessGateFaBaoFacultyTotalLevelEffectInfo.Parser, new string[2] { "ID", "EffectIds" }, null, null, null)
		}));
	}
}
