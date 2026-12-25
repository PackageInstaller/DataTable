using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBattleStatCondInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBattleStatCondInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiJDb25maWdEYXRhQmF0dGxlU3RhdENvbmRJbmZvLnByb3RvEhRCbGFja0ph\r\n            Y2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0\r\n            YURlZmluZS5wcm90byLFAQocQ29uZmlnRGF0YUJhdHRsZVN0YXRDb25kSW5m\r\n            bxIKCgJJRBgCIAEoBRI+CgxDb25kaXRvblR5cGUYAyABKA4yKC5CbGFja0ph\r\n            Y2suQ29uZmlnRGF0YS5CYXR0bGVTdGF0Q29uZFR5cGUSCgoCUDEYBCADKAUS\r\n            CgoCUDIYBSADKAUSLgoCUDMYBiADKAsyIi5CbGFja0phY2suQ29uZmlnRGF0\r\n            YS5HcmlkUG9zaXRpb24SEQoJQ2FuUmVwZWF0GAcgASgIYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBattleStatCondInfo), ConfigDataBattleStatCondInfo.Parser, new string[6] { "ID", "ConditonType", "P1", "P2", "P3", "CanRepeat" }, null, null, null)
		}));
	}
}
