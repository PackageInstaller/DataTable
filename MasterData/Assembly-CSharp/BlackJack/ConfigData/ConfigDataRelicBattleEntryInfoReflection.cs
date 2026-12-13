using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataRelicBattleEntryInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataRelicBattleEntryInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiRDb25maWdEYXRhUmVsaWNCYXR0bGVFbnRyeUluZm8ucHJvdG8SFEJsYWNr\n            SmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJE\n            YXRhRGVmaW5lLnByb3RvIrMCCh5Db25maWdEYXRhUmVsaWNCYXR0bGVFbnRy\n            eUluZm8SCgoCSUQYAiABKAUSEgoKQWN0aXZpdHlJRBgDIAEoBRITCgtEaWZm\n            aWN1dGllcxgEIAMoBRIWCg5SYW5rRGlmZmljdWx0eRgFIAEoBRIQCghSZWxp\n            Y0lkcxgGIAMoBRIQCghMZXZlbElkcxgHIAMoBRIUCgxSZWxpY0NoYXJJZHMY\n            CCADKAUSEwoLWW9uZ0NoYXJJZHMYCSADKAUSEgoKTWlzc2lvbklkcxgKIAMo\n            BRI4CgZFU1R5cGUYCyABKA4yKC5CbGFja0phY2suQ29uZmlnRGF0YS5FcXVp\n            cFNlcGFyYXRvclR5cGUSFAoMU3RhdGljUG9vbElkGAwgASgFEhEKCUluSGlz\n            dG9yeRgNIAEoCGIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataRelicBattleEntryInfo), ConfigDataRelicBattleEntryInfo.Parser, new string[12]
			{
				"ID", "ActivityID", "Difficuties", "RankDifficulty", "RelicIds", "LevelIds", "RelicCharIds", "YongCharIds", "MissionIds", "ESType",
				"StaticPoolId", "InHistory"
			}, null, null, null)
		}));
	}
}
