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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiNDb25maWdEYXRhSml1cnVUb3dlckxldmVsSW5mby5wcm90bxIUQmxhY2tK\n            YWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRh\n            dGFEZWZpbmUucHJvdG8iwQQKHUNvbmZpZ0RhdGFKaXVydVRvd2VyTGV2ZWxJ\n            bmZvEgoKAklEGAIgASgFEg0KBUxldmVsGAMgASgFEjcKCVRvd2VyVHlwZRgE\n            IAEoDjIkLkJsYWNrSmFjay5Db25maWdEYXRhLkppdXJ1VG93ZXJUeXBlEj4K\n            ClVubG9ja1R5cGUYBSABKA4yKi5CbGFja0phY2suQ29uZmlnRGF0YS5KaXVy\n            dVRvd2VyVW5sb2NrVHlwZRITCgtVbmxvY2tQYXJhbRgGIAEoBRIUCgxTdWJM\n            ZXZlbExpc3QYByADKAUSDgoGSXNOb2RlGAggASgIEhIKCkVuZXJneUNvc3QY\n            CSABKAUSEQoJUGxheWVyRXhwGAogASgFEg8KB0NoYXJFeHAYCyABKAUSDgoG\n            RHJvcElkGAwgASgFEhUKDVN3ZWVwRHJvcExpc3QYDSADKAUSGAoQU3dlZXBF\n            eHRyYURyb3BJZBgOIAEoBRITCgtBZmZpeElkTGlzdBgPIAMoBRIVCg1CYXR0\n            bGVTY2VuZUlkGBAgASgFEj4KDUNvbmRCdWZGaWx0ZXIYESABKA4yJy5CbGFj\n            a0phY2suQ29uZmlnRGF0YS5Db25kQnVmRmlsdGVyVHlwZRITCgtDb25kQnVm\n            TGlzdBgSIAMoBRIYChBJc1Nob3dXZWFrZW5CdWZmGBMgASgIEhUKDVdlYWtl\n            bkFmZml4SWQYFCABKAUSEgoKTmFtZVN0cktleRgVIAEoCRISCgpEZXNjU3Ry\n            S2V5GBYgASgJYgZwcm90bzM="), new FileDescriptor[2]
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
