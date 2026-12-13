using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataGuildBattlePveHeroPoolInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataGuildBattlePveHeroPoolInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CipDb25maWdEYXRhR3VpbGRCYXR0bGVQdmVIZXJvUG9vbEluZm8ucHJvdG8S\n            FEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3Rv\n            GhNTdWJEYXRhRGVmaW5lLnByb3RvIuUBCiRDb25maWdEYXRhR3VpbGRCYXR0\n            bGVQdmVIZXJvUG9vbEluZm8SCgoCSUQYAiABKAUSGAoQSW5jbHVzaXZlTWlu\n            UmFuaxgDIAEoBRIYChBFeGNsdXNpdmVNYXhSYW5rGAQgASgFEhkKEUluY2x1\n            c2l2ZU1pblJhbmdlGAUgASgFEhkKEUV4Y2x1c2l2ZU1heFJhbmdlGAYgASgF\n            EhkKEUluY2x1c2l2ZU1pblBvd2VyGAcgASgFEhQKDE1pblNvdWxMZXZlbBgI\n            IAEoBRIWCg5NaW5XZWFwb25MZXZlbBgJIAEoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataGuildBattlePveHeroPoolInfo), ConfigDataGuildBattlePveHeroPoolInfo.Parser, new string[8] { "ID", "InclusiveMinRank", "ExclusiveMaxRank", "InclusiveMinRange", "ExclusiveMaxRange", "InclusiveMinPower", "MinSoulLevel", "MinWeaponLevel" }, null, null, null)
		}));
	}
}
