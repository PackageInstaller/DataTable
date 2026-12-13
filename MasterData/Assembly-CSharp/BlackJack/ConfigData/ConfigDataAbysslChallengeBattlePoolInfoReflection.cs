using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataAbysslChallengeBattlePoolInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataAbysslChallengeBattlePoolInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ci1Db25maWdEYXRhQWJ5c3NsQ2hhbGxlbmdlQmF0dGxlUG9vbEluZm8ucHJv\n            dG8SFEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnBy\n            b3RvGhNTdWJEYXRhRGVmaW5lLnByb3RvIooBCidDb25maWdEYXRhQWJ5c3Ns\n            Q2hhbGxlbmdlQmF0dGxlUG9vbEluZm8SCgoCSUQYAiABKAUSDwoHR3JvdXBJ\n            ZBgDIAEoBRIVCg1CYXR0bGVTY2VuZUlkGAQgASgFEhQKDEJhdHRsZUFjaElk\n            cxgFIAMoBRIVCg1OZXdIYXJkQWNoSWRzGAYgAygFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataAbysslChallengeBattlePoolInfo), ConfigDataAbysslChallengeBattlePoolInfo.Parser, new string[5] { "ID", "GroupId", "BattleSceneId", "BattleAchIds", "NewHardAchIds" }, null, null, null)
		}));
	}
}
