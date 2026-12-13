using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataGuildBattleActorFetterInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataGuildBattleActorFetterInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CipDb25maWdEYXRhR3VpbGRCYXR0bGVBY3RvckZldHRlckluZm8ucHJvdG8S\r\n            FEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3Rv\r\n            GhNTdWJEYXRhRGVmaW5lLnByb3RvIosBCiRDb25maWdEYXRhR3VpbGRCYXR0\r\n            bGVBY3RvckZldHRlckluZm8SCgoCSUQYAiABKAUSRwoORmV0dGVyQXR0ckxp\r\n            c3QYAyADKA4yLy5CbGFja0phY2suQ29uZmlnRGF0YS5HdWlsZEJhdHRsZUZl\r\n            dHRlckF0dHJUeXBlEg4KBklzU2hvdxgEIAEoCGIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataGuildBattleActorFetterInfo), ConfigDataGuildBattleActorFetterInfo.Parser, new string[3] { "ID", "FetterAttrList", "IsShow" }, null, null, null)
		}));
	}
}
