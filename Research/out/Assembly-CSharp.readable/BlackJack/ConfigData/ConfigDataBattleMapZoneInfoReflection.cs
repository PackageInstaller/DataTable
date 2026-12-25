using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBattleMapZoneInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBattleMapZoneInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiFDb25maWdEYXRhQmF0dGxlTWFwWm9uZUluZm8ucHJvdG8SFEJsYWNrSmFj\r\n            ay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRh\r\n            RGVmaW5lLnByb3RvImAKG0NvbmZpZ0RhdGFCYXR0bGVNYXBab25lSW5mbxIK\r\n            CgJJRBgCIAEoBRI1CglMb2NhdGlvbnMYAyADKAsyIi5CbGFja0phY2suQ29u\r\n            ZmlnRGF0YS5HcmlkUG9zaXRpb25iBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBattleMapZoneInfo), ConfigDataBattleMapZoneInfo.Parser, new string[2] { "ID", "Locations" }, null, null, null)
		}));
	}
}
