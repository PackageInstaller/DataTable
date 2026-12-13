using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataJiuruTowerInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataJiuruTowerInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ch5Db25maWdEYXRhSml1cnVUb3dlckluZm8ucHJvdG8SFEJsYWNrSmFjay5D\n            b25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRhRGVm\n            aW5lLnByb3RvIusBChhDb25maWdEYXRhSml1cnVUb3dlckluZm8SCgoCSUQY\n            AiABKAUSNwoJVG93ZXJUeXBlGAMgASgOMiQuQmxhY2tKYWNrLkNvbmZpZ0Rh\n            dGEuSml1cnVUb3dlclR5cGUSEQoJTGV2ZWxMaXN0GAQgAygFEhUKDVN0YXJ0\n            VGltZUxpc3QYBSADKAUSIAoYU3dlZXBJdGVtVW5sb2NrU29ydE9yZGVyGAYg\n            AygFEhIKCk5hbWVTdHJLZXkYByABKAkSEgoKRGVzY1N0cktleRgIIAEoCRIW\n            Cg5CdWZmTmFtZVN0cktleRgJIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataJiuruTowerInfo), ConfigDataJiuruTowerInfo.Parser, new string[8] { "ID", "TowerType", "LevelList", "StartTimeList", "SweepItemUnlockSortOrder", "NameStrKey", "DescStrKey", "BuffNameStrKey" }, null, null, null)
		}));
	}
}
