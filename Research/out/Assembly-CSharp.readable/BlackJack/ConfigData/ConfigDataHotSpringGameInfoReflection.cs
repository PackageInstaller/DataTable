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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiFDb25maWdEYXRhSG90U3ByaW5nR2FtZUluZm8ucHJvdG8SFEJsYWNrSmFj\r\n            ay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRh\r\n            RGVmaW5lLnByb3RvIuUFChtDb25maWdEYXRhSG90U3ByaW5nR2FtZUluZm8S\r\n            CgoCSUQYAiABKAUSEQoJTGV2ZWxMaXN0GAMgAygFEhIKCk1heEZlZWxpbmcY\r\n            BCABKAUSFwoPTGV2ZWxTY29yZUxpbWl0GAUgASgFEhkKEUxldmVsRmVlbGlu\r\n            Z0xpbWl0GAYgASgFEhMKC1Nob3dMZXZlbElkGAcgASgFEhQKDFNob3dNaW5T\r\n            Y29yZRgIIAEoBRIUCgxTaG93TWF4U2NvcmUYCSABKAUSHAoUQ29tYm9EdXJh\r\n            dGlvblNlY29uZHMYCiABKAUSEwoLQ29tYm9FZmZlY3QYCyABKAUSSgoXQ29t\r\n            Ym9Qcm9ncmVzc0VmZmVjdExpc3QYDCADKAsyKS5CbGFja0phY2suQ29uZmln\r\n            RGF0YS5Db21ib1Byb2dyZXNzRWZmZWN0EhsKE1Njb3JlVG9TdGFydFNwYVRp\r\n            bWUYDSABKAUSGQoRU3BhVGltZU1pbGxTY29uZHMYDiABKAUSHgoWU3BhVGlt\r\n            ZUhlYXJ0U3Bhd25MaW1pdBgPIAEoBRIjChtTcGFUaW1lSGVhcnRTcGF3blRv\r\n            dGFsTGltaXQYECABKAUSHwoXU3BhVGltZUhlYXJ0U3B3ZW5XZWlnaHQYESAD\r\n            KAUSIwobU3BhVGltZVNtYWxsSGVhcnRMaWthYmlsaXR5GBIgASgFEiEKGVNw\r\n            YVRpbWVCaWdIZWFydExpa2FiaWxpdHkYEyABKAUSHgoWU3BhVGltZVNtYWxs\r\n            SGVhcnRTY29yZRgUIAEoBRIcChRTcGFUaW1lQmlnSGVhcnRTY29yZRgVIAEo\r\n            BRIeChZUZWFJbmZ1c2lvbk1pbGxTZWNvbmRzGBYgASgFEhUKDVRvdGFsUm9s\r\n            ZUxpc3QYFyADKAUSJQodTGlrZUJ1YmJsZVNwYXduQ2lyY2xlUG9zRGVsdGEY\r\n            GCABKAUSHQoVTGlrZUJ1YmJsZVNwYXduUmFkaXVzGBkgASgFYgZwcm90bzM="), new FileDescriptor[2]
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
