using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSBSectHuanShouCrystalTermTypeInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSBSectHuanShouCrystalTermTypeInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CjFDb25maWdEYXRhU0JTZWN0SHVhblNob3VDcnlzdGFsVGVybVR5cGVJbmZv\r\n            LnByb3RvEhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmlu\r\n            ZS5wcm90bxoTU3ViRGF0YURlZmluZS5wcm90byLoAQorQ29uZmlnRGF0YVNC\r\n            U2VjdEh1YW5TaG91Q3J5c3RhbFRlcm1UeXBlSW5mbxIKCgJJRBgCIAEoBRJL\r\n            CglUZXJtR3JvdXAYAyABKA4yOC5CbGFja0phY2suQ29uZmlnRGF0YS5TQlNl\r\n            Y3RIdWFuU2hvdUNyeXN0YWxUZXJtR3JvdXBUeXBlEkwKE1NwZWNpZmljQ3J5\r\n            c3RhbFR5cGUYBCABKA4yLy5CbGFja0phY2suQ29uZmlnRGF0YS5TQlNlY3RI\r\n            dWFuU2hvdUNyeXN0YWxUeXBlEhIKCkRlc2NTdHJLZXkYBSABKAliBnByb3Rv\r\n            Mw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSBSectHuanShouCrystalTermTypeInfo), ConfigDataSBSectHuanShouCrystalTermTypeInfo.Parser, new string[4] { "ID", "TermGroup", "SpecificCrystalType", "DescStrKey" }, null, null, null)
		}));
	}
}
