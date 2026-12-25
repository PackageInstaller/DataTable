using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataGDTribulationLeaderInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataGDTribulationLeaderInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CidDb25maWdEYXRhR0RUcmlidWxhdGlvbkxlYWRlckluZm8ucHJvdG8SFEJs\r\n            YWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNT\r\n            dWJEYXRhRGVmaW5lLnByb3RvIlEKIUNvbmZpZ0RhdGFHRFRyaWJ1bGF0aW9u\r\n            TGVhZGVySW5mbxIKCgJJRBgCIAEoBRIOCgZDaGFySWQYAyABKAUSEAoIU2tp\r\n            bGxJZHMYBCADKAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataGDTribulationLeaderInfo), ConfigDataGDTribulationLeaderInfo.Parser, new string[3] { "ID", "CharId", "SkillIds" }, null, null, null)
		}));
	}
}
