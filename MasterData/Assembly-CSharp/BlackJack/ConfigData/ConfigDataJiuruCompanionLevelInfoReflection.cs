using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataJiuruCompanionLevelInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataJiuruCompanionLevelInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CidDb25maWdEYXRhSml1cnVDb21wYW5pb25MZXZlbEluZm8ucHJvdG8SFEJs\r\n            YWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNT\r\n            dWJEYXRhRGVmaW5lLnByb3RvIpoCCiFDb25maWdEYXRhSml1cnVDb21wYW5p\r\n            b25MZXZlbEluZm8SCgoCSUQYAiABKAUSQAoJRW50ZXJUeXBlGAMgASgOMi0u\r\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEuSml1cnVDb21wYW5pb25FbnRlclR5cGUS\r\n            FAoMRGlmZmljdWx0eUlkGAQgASgFEhUKDUJhdHRsZVNjZW5lSWQYBSABKAUS\r\n            PgoNQ29uZEJ1ZkZpbHRlchgGIAEoDjInLkJsYWNrSmFjay5Db25maWdEYXRh\r\n            LkNvbmRCdWZGaWx0ZXJUeXBlEhMKC0NvbmRCdWZMaXN0GAcgAygFEhEKCUFm\r\n            Zml4TGlzdBgIIAMoBRISCgpOYW1lU3RyS2V5GAkgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataJiuruCompanionLevelInfo), ConfigDataJiuruCompanionLevelInfo.Parser, new string[8] { "ID", "EnterType", "DifficultyId", "BattleSceneId", "CondBufFilter", "CondBufList", "AffixList", "NameStrKey" }, null, null, null)
		}));
	}
}
