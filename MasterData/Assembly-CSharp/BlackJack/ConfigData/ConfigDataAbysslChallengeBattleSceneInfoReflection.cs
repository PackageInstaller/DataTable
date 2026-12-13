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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ci5Db25maWdEYXRhQWJ5c3NsQ2hhbGxlbmdlQmF0dGxlU2NlbmVJbmZvLnBy\r\n            b3RvEhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5w\r\n            cm90bxoTU3ViRGF0YURlZmluZS5wcm90byLPAQooQ29uZmlnRGF0YUFieXNz\r\n            bENoYWxsZW5nZUJhdHRsZVNjZW5lSW5mbxIKCgJJRBgCIAEoBRIMCgREZXNj\r\n            GAMgASgJEjkKEE1vbnN0ZXJTaWduQWN0b3IYBCADKA4yHy5CbGFja0phY2su\r\n            Q29uZmlnRGF0YS5BY3RvclNpZ24SDgoGQ2hhcklkGAUgASgFEhIKCk1vbnN0\r\n            ZXJQb3MYBiABKAkSFgoORW50cnlJbWFnZVBhdGgYByABKAkSEgoKTmFtZVN0\r\n            cktleRgIIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataAbysslChallengeBattleSceneInfo), ConfigDataAbysslChallengeBattleSceneInfo.Parser, new string[7] { "ID", "Desc", "MonsterSignActor", "CharId", "MonsterPos", "EntryImagePath", "NameStrKey" }, null, null, null)
		}));
	}
}
