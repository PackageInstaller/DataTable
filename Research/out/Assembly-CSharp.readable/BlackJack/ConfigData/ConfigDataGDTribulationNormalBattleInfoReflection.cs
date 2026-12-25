using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataGDTribulationNormalBattleInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataGDTribulationNormalBattleInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ci1Db25maWdEYXRhR0RUcmlidWxhdGlvbk5vcm1hbEJhdHRsZUluZm8ucHJv\r\n            dG8SFEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnBy\r\n            b3RvGhNTdWJEYXRhRGVmaW5lLnByb3RvIrEBCidDb25maWdEYXRhR0RUcmli\r\n            dWxhdGlvbk5vcm1hbEJhdHRsZUluZm8SCgoCSUQYAiABKAUSFQoNQmF0dGxl\r\n            U2NlbmVJRBgDIAEoBRIXCg9GaXJzdFBhc3NEcm9wSWQYBCABKAUSGAoQRGVm\r\n            b3JlRGlhbG9ndWVJZBgFIAEoBRIXCg9BZnRlckRpYWxvZ3VlSWQYBiABKAUS\r\n            FwoPU2NlbmVEZXNjU3RyS2V5GAcgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataGDTribulationNormalBattleInfo), ConfigDataGDTribulationNormalBattleInfo.Parser, new string[6] { "ID", "BattleSceneID", "FirstPassDropId", "DeforeDialogueId", "AfterDialogueId", "SceneDescStrKey" }, null, null, null)
		}));
	}
}
