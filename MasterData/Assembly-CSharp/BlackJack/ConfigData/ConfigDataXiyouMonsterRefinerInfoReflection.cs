using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataXiyouMonsterRefinerInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataXiyouMonsterRefinerInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CidDb25maWdEYXRhWGl5b3VNb25zdGVyUmVmaW5lckluZm8ucHJvdG8SFEJs\r\n            YWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNT\r\n            dWJEYXRhRGVmaW5lLnByb3RvIrkBCiFDb25maWdEYXRhWGl5b3VNb25zdGVy\r\n            UmVmaW5lckluZm8SCgoCSUQYAiABKAUSDQoFTWF4SHAYAyABKAUSIQoZUmVw\r\n            bGFjZU1vbnN0ZXJSZWZpbmVyTGlzdBgEIAMoBRIaChJFeGNsdWRlUmVsaWNJ\r\n            ZExpc3QYBSADKAUSIAoYRXhjbHVkZVNvdVNoZW5DYXJkSWRMaXN0GAYgAygF\r\n            EhgKEFVubG9ja0Rlc2NTdHJLZXkYByABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataXiyouMonsterRefinerInfo), ConfigDataXiyouMonsterRefinerInfo.Parser, new string[6] { "ID", "MaxHp", "ReplaceMonsterRefinerList", "ExcludeRelicIdList", "ExcludeSouShenCardIdList", "UnlockDescStrKey" }, null, null, null)
		}));
	}
}
