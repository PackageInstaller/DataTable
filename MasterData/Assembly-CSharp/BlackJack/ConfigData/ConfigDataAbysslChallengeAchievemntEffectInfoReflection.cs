using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataAbysslChallengeAchievemntEffectInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataAbysslChallengeAchievemntEffectInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CjNDb25maWdEYXRhQWJ5c3NsQ2hhbGxlbmdlQWNoaWV2ZW1udEVmZmVjdElu\n            Zm8ucHJvdG8SFEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVm\n            aW5lLnByb3RvGhNTdWJEYXRhRGVmaW5lLnByb3RvIk4KLUNvbmZpZ0RhdGFB\n            Ynlzc2xDaGFsbGVuZ2VBY2hpZXZlbW50RWZmZWN0SW5mbxIKCgJJRBgCIAEo\n            BRIRCglBc3Npc3RJZHMYAyADKAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataAbysslChallengeAchievemntEffectInfo), ConfigDataAbysslChallengeAchievemntEffectInfo.Parser, new string[2] { "ID", "AssistIds" }, null, null, null)
		}));
	}
}
