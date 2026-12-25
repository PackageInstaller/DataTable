using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataJiuruTowerLevelInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataJiuruTowerLevelInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiNDb25maWdEYXRhSml1cnVUb3dlckxldmVsSW5mby5wcm90bxIUQmxhY2tK\r\n            YWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRh\r\n            dGFEZWZpbmUucHJvdG8iwQQKHUNvbmZpZ0RhdGFKaXVydVRvd2VyTGV2ZWxJ\r\n            bmZvEgoKAklEGAIgASgFEg0KBUxldmVsGAMgASgFEjcKCVRvd2VyVHlwZRgE\r\n            IAEoDjIkLkJsYWNrSmFjay5Db25maWdEYXRhLkppdXJ1VG93ZXJUeXBlEj4K\r\n            ClVubG9ja1R5cGUYBSABKA4yKi5CbGFja0phY2suQ29uZmlnRGF0YS5KaXVy\r\n            dVRvd2VyVW5sb2NrVHlwZRITCgtVbmxvY2tQYXJhbRgGIAEoBRIUCgxTdWJM\r\n            ZXZlbExpc3QYByADKAUSDgoGSXNOb2RlGAggASgIEhIKCkVuZXJneUNvc3QY\r\n            CSABKAUSEQoJUGxheWVyRXhwGAogASgFEg8KB0NoYXJFeHAYCyABKAUSDgoG\r\n            RHJvcElkGAwgASgFEhUKDVN3ZWVwRHJvcExpc3QYDSADKAUSGAoQU3dlZXBF\r\n            eHRyYURyb3BJZBgOIAEoBRITCgtBZmZpeElkTGlzdBgPIAMoBRIVCg1CYXR0\r\n            bGVTY2VuZUlkGBAgASgFEj4KDUNvbmRCdWZGaWx0ZXIYESABKA4yJy5CbGFj\r\n            a0phY2suQ29uZmlnRGF0YS5Db25kQnVmRmlsdGVyVHlwZRITCgtDb25kQnVm\r\n            TGlzdBgSIAMoBRIYChBJc1Nob3dXZWFrZW5CdWZmGBMgASgIEhUKDVdlYWtl\r\n            bkFmZml4SWQYFCABKAUSEgoKTmFtZVN0cktleRgVIAEoCRISCgpEZXNjU3Ry\r\n            S2V5GBYgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataJiuruTowerLevelInfo), ConfigDataJiuruTowerLevelInfo.Parser, new string[21]
			{
				"ID", "Level", "TowerType", "UnlockType", "UnlockParam", "SubLevelList", "IsNode", "EnergyCost", "PlayerExp", "CharExp",
				"DropId", "SweepDropList", "SweepExtraDropId", "AffixIdList", "BattleSceneId", "CondBufFilter", "CondBufList", "IsShowWeakenBuff", "WeakenAffixId", "NameStrKey",
				"DescStrKey"
			}, null, null, null)
		}));
	}
}
