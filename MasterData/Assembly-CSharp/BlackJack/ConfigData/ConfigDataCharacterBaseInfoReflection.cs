using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCharacterBaseInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCharacterBaseInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiFDb25maWdEYXRhQ2hhcmFjdGVyQmFzZUluZm8ucHJvdG8SFEJsYWNrSmFj\n            ay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRh\n            RGVmaW5lLnByb3RvIs8DChtDb25maWdEYXRhQ2hhcmFjdGVyQmFzZUluZm8S\n            CgoCSUQYAiABKAUSEgoKVmVyc2lvblRhZxgDIAEoBRIQCghJbml0U3RhchgE\n            IAEoBRIQCghFcXVpcElkcxgFIAMoBRIUCgxFcXVpcFN1aXRJZHMYBiADKAUS\n            EAoIV2VhcG9uSWQYByABKAUSEQoJRHJvcEdyb3VwGAggAygFEhAKCER1YWxE\n            cm9wGAkgASgFEgsKA1NyYxgKIAMoBRIXCg9GcmFnbWVudEl0ZW1fSUQYCyAB\n            KAUSGAoQQmF0dGxlUG93ZXJSYXRpbxgMIAEoBRINCgVTa2lucxgNIAMoBRIV\n            Cg1EZWZhdWx0U2hvd0lkGA4gASgFEhUKDVJlY29tbWVuZFNvdWwYDyADKAUS\n            SQoUQ2hhcmFjdGVyUHJvcGVydHlRdWEYECADKAsyKy5CbGFja0phY2suQ29u\n            ZmlnRGF0YS5DaGFyYWN0ZXJQcm9wZXJ0eUluZm8SFQoNQXRsYXNQcmlvcml0\n            eRgRIAEoBRIUCgxJc0NvbGxlY3Rpb24YEiABKAgSEQoJTG9jYXRpb25zGBMg\n            AygFEhcKD1NlYXJjaEtleVN0cktleRgUIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCharacterBaseInfo), ConfigDataCharacterBaseInfo.Parser, new string[19]
			{
				"ID", "VersionTag", "InitStar", "EquipIds", "EquipSuitIds", "WeaponId", "DropGroup", "DualDrop", "Src", "FragmentItem_ID",
				"BattlePowerRatio", "Skins", "DefaultShowId", "RecommendSoul", "CharacterPropertyQua", "AtlasPriority", "IsCollection", "Locations", "SearchKeyStrKey"
			}, null, null, null)
		}));
	}
}
