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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CidDb25maWdEYXRhSml1cnVDb21wYW5pb25MZXZlbEluZm8ucHJvdG8SFEJs\n            YWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNT\n            dWJEYXRhRGVmaW5lLnByb3RvIpoCCiFDb25maWdEYXRhSml1cnVDb21wYW5p\n            b25MZXZlbEluZm8SCgoCSUQYAiABKAUSQAoJRW50ZXJUeXBlGAMgASgOMi0u\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEuSml1cnVDb21wYW5pb25FbnRlclR5cGUS\n            FAoMRGlmZmljdWx0eUlkGAQgASgFEhUKDUJhdHRsZVNjZW5lSWQYBSABKAUS\n            PgoNQ29uZEJ1ZkZpbHRlchgGIAEoDjInLkJsYWNrSmFjay5Db25maWdEYXRh\n            LkNvbmRCdWZGaWx0ZXJUeXBlEhMKC0NvbmRCdWZMaXN0GAcgAygFEhEKCUFm\n            Zml4TGlzdBgIIAMoBRISCgpOYW1lU3RyS2V5GAkgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataJiuruCompanionLevelInfo), ConfigDataJiuruCompanionLevelInfo.Parser, new string[8] { "ID", "EnterType", "DifficultyId", "BattleSceneId", "CondBufFilter", "CondBufList", "AffixList", "NameStrKey" }, null, null, null)
		}));
	}
}
