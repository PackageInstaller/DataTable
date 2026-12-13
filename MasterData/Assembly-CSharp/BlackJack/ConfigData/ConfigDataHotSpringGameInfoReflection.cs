using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataHotSpringGameInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataHotSpringGameInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiFDb25maWdEYXRhSG90U3ByaW5nR2FtZUluZm8ucHJvdG8SFEJsYWNrSmFj\n            ay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRh\n            RGVmaW5lLnByb3RvIuUFChtDb25maWdEYXRhSG90U3ByaW5nR2FtZUluZm8S\n            CgoCSUQYAiABKAUSEQoJTGV2ZWxMaXN0GAMgAygFEhIKCk1heEZlZWxpbmcY\n            BCABKAUSFwoPTGV2ZWxTY29yZUxpbWl0GAUgASgFEhkKEUxldmVsRmVlbGlu\n            Z0xpbWl0GAYgASgFEhMKC1Nob3dMZXZlbElkGAcgASgFEhQKDFNob3dNaW5T\n            Y29yZRgIIAEoBRIUCgxTaG93TWF4U2NvcmUYCSABKAUSHAoUQ29tYm9EdXJh\n            dGlvblNlY29uZHMYCiABKAUSEwoLQ29tYm9FZmZlY3QYCyABKAUSSgoXQ29t\n            Ym9Qcm9ncmVzc0VmZmVjdExpc3QYDCADKAsyKS5CbGFja0phY2suQ29uZmln\n            RGF0YS5Db21ib1Byb2dyZXNzRWZmZWN0EhsKE1Njb3JlVG9TdGFydFNwYVRp\n            bWUYDSABKAUSGQoRU3BhVGltZU1pbGxTY29uZHMYDiABKAUSHgoWU3BhVGlt\n            ZUhlYXJ0U3Bhd25MaW1pdBgPIAEoBRIjChtTcGFUaW1lSGVhcnRTcGF3blRv\n            dGFsTGltaXQYECABKAUSHwoXU3BhVGltZUhlYXJ0U3B3ZW5XZWlnaHQYESAD\n            KAUSIwobU3BhVGltZVNtYWxsSGVhcnRMaWthYmlsaXR5GBIgASgFEiEKGVNw\n            YVRpbWVCaWdIZWFydExpa2FiaWxpdHkYEyABKAUSHgoWU3BhVGltZVNtYWxs\n            SGVhcnRTY29yZRgUIAEoBRIcChRTcGFUaW1lQmlnSGVhcnRTY29yZRgVIAEo\n            BRIeChZUZWFJbmZ1c2lvbk1pbGxTZWNvbmRzGBYgASgFEhUKDVRvdGFsUm9s\n            ZUxpc3QYFyADKAUSJQodTGlrZUJ1YmJsZVNwYXduQ2lyY2xlUG9zRGVsdGEY\n            GCABKAUSHQoVTGlrZUJ1YmJsZVNwYXduUmFkaXVzGBkgASgFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataHotSpringGameInfo), ConfigDataHotSpringGameInfo.Parser, new string[24]
			{
				"ID", "LevelList", "MaxFeeling", "LevelScoreLimit", "LevelFeelingLimit", "ShowLevelId", "ShowMinScore", "ShowMaxScore", "ComboDurationSeconds", "ComboEffect",
				"ComboProgressEffectList", "ScoreToStartSpaTime", "SpaTimeMillSconds", "SpaTimeHeartSpawnLimit", "SpaTimeHeartSpawnTotalLimit", "SpaTimeHeartSpwenWeight", "SpaTimeSmallHeartLikability", "SpaTimeBigHeartLikability", "SpaTimeSmallHeartScore", "SpaTimeBigHeartScore",
				"TeaInfusionMillSeconds", "TotalRoleList", "LikeBubbleSpawnCirclePosDelta", "LikeBubbleSpawnRadius"
			}, null, null, null)
		}));
	}
}
