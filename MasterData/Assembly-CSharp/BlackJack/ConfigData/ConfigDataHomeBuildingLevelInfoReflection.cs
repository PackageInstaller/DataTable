using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataHomeBuildingLevelInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataHomeBuildingLevelInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiVDb25maWdEYXRhSG9tZUJ1aWxkaW5nTGV2ZWxJbmZvLnByb3RvEhRCbGFj\n            a0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3Vi\n            RGF0YURlZmluZS5wcm90byLYAwofQ29uZmlnRGF0YUhvbWVCdWlsZGluZ0xl\n            dmVsSW5mbxIKCgJJRBgCIAEoBRISCgpCdWlsZGluZ0lkGAMgASgFEg0KBUxl\n            dmVsGAQgASgFEg0KBU1vZGVsGAUgASgJEhQKDFVwZ3JhZGVNb2RlbBgGIAEo\n            CRIxCglNYXRlcmlhbHMYByADKAsyHi5CbGFja0phY2suQ29uZmlnRGF0YS5J\n            dGVtSW5mbxIQCghOZWVkVGltZRgIIAEoBRI3CgpDb25kaXRpb25zGAkgAygL\n            MiMuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQ29uZGl0aW9uSW5mbxJBCglGdW5j\n            dGlvbnMYCiADKAsyLi5CbGFja0phY2suQ29uZmlnRGF0YS5Ib21lQnVpbGRp\n            bmdGdW5jdGlvbkluZm8SGAoQQnVpbGRpbmdJY29uUGF0aBgLIAEoCRIhChlC\n            dWlsZGluZ0Rlc2NHcm91cFBlckxldmVsGAwgAygFEiAKGE1haW5QYWdlQnVp\n            bGRpbmdJY29uUGF0aBgNIAEoCRIjChtCdWlsZGluZ0xldmVsRnVuY0Rlc2NT\n            dHJLZXkYDiABKAkSHAoUQ29uZGl0aW9TdHJpbmdTdHJLZXkYDyABKAliBnBy\n            b3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataHomeBuildingLevelInfo), ConfigDataHomeBuildingLevelInfo.Parser, new string[14]
			{
				"ID", "BuildingId", "Level", "Model", "UpgradeModel", "Materials", "NeedTime", "Conditions", "Functions", "BuildingIconPath",
				"BuildingDescGroupPerLevel", "MainPageBuildingIconPath", "BuildingLevelFuncDescStrKey", "ConditioStringStrKey"
			}, null, null, null)
		}));
	}
}
