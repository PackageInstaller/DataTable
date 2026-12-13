using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataJiuRuProLevelInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataJiuRuProLevelInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiFDb25maWdEYXRhSml1UnVQcm9MZXZlbEluZm8ucHJvdG8SFEJsYWNrSmFj\n            ay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRh\n            RGVmaW5lLnByb3RvIoMBChtDb25maWdEYXRhSml1UnVQcm9MZXZlbEluZm8S\n            CgoCSUQYAiABKAUSEAoITGV2ZWxOdW0YAyABKAUSDwoHR3JvdXBJZBgEIAEo\n            BRITCgtMZXZlbFJ1bGVJZBgFIAEoBRIQCghBZmZpeE51bRgGIAEoBRIOCgZJ\n            c05vZGUYByABKAhiBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataJiuRuProLevelInfo), ConfigDataJiuRuProLevelInfo.Parser, new string[6] { "ID", "LevelNum", "GroupId", "LevelRuleId", "AffixNum", "IsNode" }, null, null, null)
		}));
	}
}
