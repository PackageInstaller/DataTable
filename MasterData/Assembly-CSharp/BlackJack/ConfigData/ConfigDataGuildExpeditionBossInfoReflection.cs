using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataGuildExpeditionBossInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataGuildExpeditionBossInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CidDb25maWdEYXRhR3VpbGRFeHBlZGl0aW9uQm9zc0luZm8ucHJvdG8SFEJs\n            YWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNT\n            dWJEYXRhRGVmaW5lLnByb3RvIskCCiFDb25maWdEYXRhR3VpbGRFeHBlZGl0\n            aW9uQm9zc0luZm8SCgoCSUQYAiABKAUSFgoOQ2hhcmFjdGVyQ291bnQYAyAB\n            KAUSOgoIQ29uZExpc3QYBCADKAsyKC5CbGFja0phY2suQ29uZmlnRGF0YS5F\n            eHBlZGl0aW9uQ29uZEluZm8SFAoMUGxheWVyTnVtYmVyGAUgASgFEg0KBUZp\n            Z2h0GAYgASgFEhIKCkRyb3BSZXdhcmQYByABKAUSEwoLRHJvcFJld2FyZDAY\n            CCABKAUSEwoLRHJvcFJld2FyZDMYCSABKAUSEwoLRHJvcFJld2FyZDYYCiAB\n            KAUSDQoFU3BpbmUYCyABKAUSEAoISXRlbUljb24YDCABKAkSEgoKTmFtZVN0\n            cktleRgNIAEoCRIXCg9MZXZlbERlc2NTdHJLZXkYDiABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataGuildExpeditionBossInfo), ConfigDataGuildExpeditionBossInfo.Parser, new string[13]
			{
				"ID", "CharacterCount", "CondList", "PlayerNumber", "Fight", "DropReward", "DropReward0", "DropReward3", "DropReward6", "Spine",
				"ItemIcon", "NameStrKey", "LevelDescStrKey"
			}, null, null, null)
		}));
	}
}
