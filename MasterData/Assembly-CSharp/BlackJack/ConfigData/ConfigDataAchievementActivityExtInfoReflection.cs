using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataAchievementActivityExtInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataAchievementActivityExtInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CipDb25maWdEYXRhQWNoaWV2ZW1lbnRBY3Rpdml0eUV4dEluZm8ucHJvdG8S\r\n            FEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3Rv\r\n            GhNTdWJEYXRhRGVmaW5lLnByb3RvIloKJENvbmZpZ0RhdGFBY2hpZXZlbWVu\r\n            dEFjdGl2aXR5RXh0SW5mbxIKCgJJRBgCIAEoBRIWCg5BY2hpZXZlbWVudElk\r\n            cxgDIAMoBRIOCgZQYXJhbXMYBCADKAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataAchievementActivityExtInfo), ConfigDataAchievementActivityExtInfo.Parser, new string[3] { "ID", "AchievementIds", "Params" }, null, null, null)
		}));
	}
}
