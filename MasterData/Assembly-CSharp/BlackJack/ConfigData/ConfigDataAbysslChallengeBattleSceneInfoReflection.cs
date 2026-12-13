using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataAbysslChallengeBattleSceneInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataAbysslChallengeBattleSceneInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ci5Db25maWdEYXRhQWJ5c3NsQ2hhbGxlbmdlQmF0dGxlU2NlbmVJbmZvLnBy\n            b3RvEhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5w\n            cm90bxoTU3ViRGF0YURlZmluZS5wcm90byLPAQooQ29uZmlnRGF0YUFieXNz\n            bENoYWxsZW5nZUJhdHRsZVNjZW5lSW5mbxIKCgJJRBgCIAEoBRIMCgREZXNj\n            GAMgASgJEjkKEE1vbnN0ZXJTaWduQWN0b3IYBCADKA4yHy5CbGFja0phY2su\n            Q29uZmlnRGF0YS5BY3RvclNpZ24SDgoGQ2hhcklkGAUgASgFEhIKCk1vbnN0\n            ZXJQb3MYBiABKAkSFgoORW50cnlJbWFnZVBhdGgYByABKAkSEgoKTmFtZVN0\n            cktleRgIIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataAbysslChallengeBattleSceneInfo), ConfigDataAbysslChallengeBattleSceneInfo.Parser, new string[7] { "ID", "Desc", "MonsterSignActor", "CharId", "MonsterPos", "EntryImagePath", "NameStrKey" }, null, null, null)
		}));
	}
}
