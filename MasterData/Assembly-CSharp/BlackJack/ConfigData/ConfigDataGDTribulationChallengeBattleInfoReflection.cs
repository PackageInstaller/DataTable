using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataGDTribulationChallengeBattleInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataGDTribulationChallengeBattleInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CjBDb25maWdEYXRhR0RUcmlidWxhdGlvbkNoYWxsZW5nZUJhdHRsZUluZm8u\n            cHJvdG8SFEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5l\n            LnByb3RvGhNTdWJEYXRhRGVmaW5lLnByb3RvItQCCipDb25maWdEYXRhR0RU\n            cmlidWxhdGlvbkNoYWxsZW5nZUJhdHRsZUluZm8SCgoCSUQYAiABKAUSQgoO\n            QmF0dGxlU2NlbmVJRFMYAyADKAsyKi5CbGFja0phY2suQ29uZmlnRGF0YS5H\n            RENoYWxsZW5nZUxldmVsSW5mbxJCChFMaW1pdFRyZWFzdXJlSW5mbxgEIAMo\n            CzInLkJsYWNrSmFjay5Db25maWdEYXRhLkxpbWl0VHJlYXN1cmVJbmZvEhYK\n            Dk1hcERlc2NSZXNQYXRoGAUgASgJEhUKDUNyaWNsZVJlc1BhdGgYBiABKAkS\n            FwoPQmF0dGxlUmVjb3JkTnVtGAcgASgFEhgKEERlZm9yZURpYWxvZ3VlSWQY\n            CCABKAUSFwoPQWZ0ZXJEaWFsb2d1ZUlkGAkgASgFEhcKD1NjZW5lRGVzY1N0\n            cktleRgKIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataGDTribulationChallengeBattleInfo), ConfigDataGDTribulationChallengeBattleInfo.Parser, new string[9] { "ID", "BattleSceneIDS", "LimitTreasureInfo", "MapDescResPath", "CricleResPath", "BattleRecordNum", "DeforeDialogueId", "AfterDialogueId", "SceneDescStrKey" }, null, null, null)
		}));
	}
}
