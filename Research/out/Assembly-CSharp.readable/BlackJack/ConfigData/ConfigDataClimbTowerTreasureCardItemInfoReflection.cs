using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataClimbTowerTreasureCardItemInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataClimbTowerTreasureCardItemInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ci5Db25maWdEYXRhQ2xpbWJUb3dlclRyZWFzdXJlQ2FyZEl0ZW1JbmZvLnBy\r\n            b3RvEhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5w\r\n            cm90bxoTU3ViRGF0YURlZmluZS5wcm90byLMAQooQ29uZmlnRGF0YUNsaW1i\r\n            VG93ZXJUcmVhc3VyZUNhcmRJdGVtSW5mbxIKCgJJRBgCIAEoBRIWCg5UcmVh\r\n            c3VyZUNhcmRJZBgDIAEoBRI4CgxDdXJyZW5jeVR5cGUYBCABKA4yIi5CbGFj\r\n            a0phY2suQ29uZmlnRGF0YS5DdXJyZW5jeVR5cGUSEwoLTm9ybWFsUHJpY2UY\r\n            BSABKAUSEgoKTmFtZVN0cktleRgGIAEoCRIZChFEZXNjcmlwdGlvblN0cktl\r\n            eRgHIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataClimbTowerTreasureCardItemInfo), ConfigDataClimbTowerTreasureCardItemInfo.Parser, new string[6] { "ID", "TreasureCardId", "CurrencyType", "NormalPrice", "NameStrKey", "DescriptionStrKey" }, null, null, null)
		}));
	}
}
