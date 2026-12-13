using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBossChallengeInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBossChallengeInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiFDb25maWdEYXRhQm9zc0NoYWxsZW5nZUluZm8ucHJvdG8SFEJsYWNrSmFj\r\n            ay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRh\r\n            RGVmaW5lLnByb3RvItcBChtDb25maWdEYXRhQm9zc0NoYWxsZW5nZUluZm8S\r\n            CgoCSUQYAiABKAUSEQoJTGV2ZWxMaXN0GAMgAygFEg8KB0VudHJ5SWQYBCAB\r\n            KAUSNAoLQWN0b3JTaWduSWQYBSABKA4yHy5CbGFja0phY2suQ29uZmlnRGF0\r\n            YS5BY3RvclNpZ24SEgoKQmdJbWFnZVN0chgGIAEoCRIWCg5CZ1NpZ25JbWFn\r\n            ZVN0chgHIAEoCRISCgpOYW1lU3RyS2V5GAggASgJEhIKCkluZm9TdHJLZXkY\r\n            CSABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBossChallengeInfo), ConfigDataBossChallengeInfo.Parser, new string[8] { "ID", "LevelList", "EntryId", "ActorSignId", "BgImageStr", "BgSignImageStr", "NameStrKey", "InfoStrKey" }, null, null, null)
		}));
	}
}
