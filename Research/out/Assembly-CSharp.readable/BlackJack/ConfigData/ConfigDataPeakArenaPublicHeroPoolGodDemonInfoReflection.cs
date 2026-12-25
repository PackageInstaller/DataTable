using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataPeakArenaPublicHeroPoolGodDemonInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataPeakArenaPublicHeroPoolGodDemonInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CjNDb25maWdEYXRhUGVha0FyZW5hUHVibGljSGVyb1Bvb2xHb2REZW1vbklu\r\n            Zm8ucHJvdG8SFEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVm\r\n            aW5lLnByb3RvGhNTdWJEYXRhRGVmaW5lLnByb3RvIsMBCi1Db25maWdEYXRh\r\n            UGVha0FyZW5hUHVibGljSGVyb1Bvb2xHb2REZW1vbkluZm8SCgoCSUQYAiAB\r\n            KAUSQgoSQXR0YWNrTGlua1Nsb3RMaXN0GAMgAygLMiYuQmxhY2tKYWNrLkNv\r\n            bmZpZ0RhdGEuTGlua1Nsb3RDaGFySW5mbxJCChJEZWZlbmRMaW5rU2xvdExp\r\n            c3QYBCADKAsyJi5CbGFja0phY2suQ29uZmlnRGF0YS5MaW5rU2xvdENoYXJJ\r\n            bmZvYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataPeakArenaPublicHeroPoolGodDemonInfo), ConfigDataPeakArenaPublicHeroPoolGodDemonInfo.Parser, new string[3] { "ID", "AttackLinkSlotList", "DefendLinkSlotList" }, null, null, null)
		}));
	}
}
