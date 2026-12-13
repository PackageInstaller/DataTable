using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataEightDiagramLevelInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataEightDiagramLevelInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiVDb25maWdEYXRhRWlnaHREaWFncmFtTGV2ZWxJbmZvLnByb3RvEhRCbGFj\n            a0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3Vi\n            RGF0YURlZmluZS5wcm90byKLAwofQ29uZmlnRGF0YUVpZ2h0RGlhZ3JhbUxl\n            dmVsSW5mbxIKCgJJRBgCIAEoBRIMCgRCb3NzGAMgASgIEjIKCUFjdG9yU2ln\n            bhgEIAEoDjIfLkJsYWNrSmFjay5Db25maWdEYXRhLkFjdG9yU2lnbhIVCg1O\n            b3JtYWxTY2VuZUlkGAUgASgFEhQKDE5vcm1hbERyb3BJZBgGIAEoBRITCgtI\n            YXJkU2NlbmVJZBgHIAEoBRISCgpIYXJkRHJvcElkGAggASgFEhIKCkNvc3RF\n            bmVyZ3kYCSABKAUSEQoJUGxheWVyRXhwGAogASgFEhQKDENoYXJhY3RlckV4\n            cBgLIAEoBRIQCghCb3NJbWFnZRgMIAEoCRIXCg9SZXdhcmRCb3NzSW1hZ2UY\n            DSABKAkSFAoMT3JpZ2luUHJlZmFiGA4gASgJEh4KFkNvbXBsZXRlUHJlZmFi\n            Tm9Bc3Npc3QYDyABKAkSEgoKTmFtZVN0cktleRgQIAEoCRISCgpEZXNjU3Ry\n            S2V5GBEgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataEightDiagramLevelInfo), ConfigDataEightDiagramLevelInfo.Parser, new string[16]
			{
				"ID", "Boss", "ActorSign", "NormalSceneId", "NormalDropId", "HardSceneId", "HardDropId", "CostEnergy", "PlayerExp", "CharacterExp",
				"BosImage", "RewardBossImage", "OriginPrefab", "CompletePrefabNoAssist", "NameStrKey", "DescStrKey"
			}, null, null, null)
		}));
	}
}
