using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataWeaponEnhanceInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataWeaponEnhanceInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiFDb25maWdEYXRhV2VhcG9uRW5oYW5jZUluZm8ucHJvdG8SFEJsYWNrSmFj\r\n            ay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRh\r\n            RGVmaW5lLnByb3RvIt8EChtDb25maWdEYXRhV2VhcG9uRW5oYW5jZUluZm8S\r\n            CgoCSUQYAiABKAUSNgoOTGlnaHROZWVkSXRlbXMYAyADKAsyHi5CbGFja0ph\r\n            Y2suQ29uZmlnRGF0YS5JdGVtSW5mbxI3Cg9TaGFkb3dOZWVkSXRlbXMYBCAD\r\n            KAsyHi5CbGFja0phY2suQ29uZmlnRGF0YS5JdGVtSW5mbxI1Cg1Ob25lTmVl\r\n            ZEl0ZW1zGAUgAygLMh4uQmxhY2tKYWNrLkNvbmZpZ0RhdGEuSXRlbUluZm8S\r\n            NQoNRmlyZU5lZWRJdGVtcxgGIAMoCzIeLkJsYWNrSmFjay5Db25maWdEYXRh\r\n            Lkl0ZW1JbmZvEjQKDEljZU5lZWRJdGVtcxgHIAMoCzIeLkJsYWNrSmFjay5D\r\n            b25maWdEYXRhLkl0ZW1JbmZvEjwKFEVsZWN0cmljaXR5TmVlZEl0ZW1zGAgg\r\n            AygLMh4uQmxhY2tKYWNrLkNvbmZpZ0RhdGEuSXRlbUluZm8SNQoNRHVza05l\r\n            ZWRJdGVtcxgJIAMoCzIeLkJsYWNrSmFjay5Db25maWdEYXRhLkl0ZW1JbmZv\r\n            EjQKDEdvZE5lZWRJdGVtcxgKIAMoCzIeLkJsYWNrSmFjay5Db25maWdEYXRh\r\n            Lkl0ZW1JbmZvEjYKDkRlbW9uTmVlZEl0ZW1zGAsgAygLMh4uQmxhY2tKYWNr\r\n            LkNvbmZpZ0RhdGEuSXRlbUluZm8SPAoKUHJvcGVydGllcxgMIAMoCzIoLkJs\r\n            YWNrSmFjay5Db25maWdEYXRhLkNvbW1vblByb3BlcnR5SW5mb2IGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataWeaponEnhanceInfo), ConfigDataWeaponEnhanceInfo.Parser, new string[11]
			{
				"ID", "LightNeedItems", "ShadowNeedItems", "NoneNeedItems", "FireNeedItems", "IceNeedItems", "ElectricityNeedItems", "DuskNeedItems", "GodNeedItems", "DemonNeedItems",
				"Properties"
			}, null, null, null)
		}));
	}
}
