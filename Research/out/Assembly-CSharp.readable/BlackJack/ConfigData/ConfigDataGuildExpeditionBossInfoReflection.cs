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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CidDb25maWdEYXRhR3VpbGRFeHBlZGl0aW9uQm9zc0luZm8ucHJvdG8SFEJs\r\n            YWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNT\r\n            dWJEYXRhRGVmaW5lLnByb3RvIskCCiFDb25maWdEYXRhR3VpbGRFeHBlZGl0\r\n            aW9uQm9zc0luZm8SCgoCSUQYAiABKAUSFgoOQ2hhcmFjdGVyQ291bnQYAyAB\r\n            KAUSOgoIQ29uZExpc3QYBCADKAsyKC5CbGFja0phY2suQ29uZmlnRGF0YS5F\r\n            eHBlZGl0aW9uQ29uZEluZm8SFAoMUGxheWVyTnVtYmVyGAUgASgFEg0KBUZp\r\n            Z2h0GAYgASgFEhIKCkRyb3BSZXdhcmQYByABKAUSEwoLRHJvcFJld2FyZDAY\r\n            CCABKAUSEwoLRHJvcFJld2FyZDMYCSABKAUSEwoLRHJvcFJld2FyZDYYCiAB\r\n            KAUSDQoFU3BpbmUYCyABKAUSEAoISXRlbUljb24YDCABKAkSEgoKTmFtZVN0\r\n            cktleRgNIAEoCRIXCg9MZXZlbERlc2NTdHJLZXkYDiABKAliBnByb3RvMw=="), new FileDescriptor[2]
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
