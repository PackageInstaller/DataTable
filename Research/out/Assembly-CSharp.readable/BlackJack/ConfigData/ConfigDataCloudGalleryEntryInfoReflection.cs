using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCloudGalleryEntryInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCloudGalleryEntryInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiVDb25maWdEYXRhQ2xvdWRHYWxsZXJ5RW50cnlJbmZvLnByb3RvEhRCbGFj\r\n            a0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3Vi\r\n            RGF0YURlZmluZS5wcm90byLCAgofQ29uZmlnRGF0YUNsb3VkR2FsbGVyeUVu\r\n            dHJ5SW5mbxIKCgJJRBgCIAEoBRISCgpBY3Rpdml0eUlkGAMgASgFEhgKEERp\r\n            ZmZpY3VsdHlJZExpc3QYBCADKAUSGQoRU2NvcmVSZXdhcmRJZExpc3QYBSAD\r\n            KAUSHgoWQ2hhcmFjdGVyVXNlQ291bnRMaW1pdBgGIAEoBRIeChZTY29yZVVw\r\n            Q2hhcmFjdGVySWRMaXN0GAcgAygFEiAKGFNjb3JlVXBDaGFyYWN0ZXJBZGRp\r\n            dGlvbhgIIAEoBRIaChJTY29yZUFkZGl0aW9uTGltaXQYCSABKAUSGAoQQm9u\r\n            dXNUaXRsZVN0cktleRgKIAEoCRIYChBCb251c0Rlc2MxU3RyS2V5GAsgASgJ\r\n            EhgKEEJvbnVzRGVzYzJTdHJLZXkYDCABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCloudGalleryEntryInfo), ConfigDataCloudGalleryEntryInfo.Parser, new string[11]
			{
				"ID", "ActivityId", "DifficultyIdList", "ScoreRewardIdList", "CharacterUseCountLimit", "ScoreUpCharacterIdList", "ScoreUpCharacterAddition", "ScoreAdditionLimit", "BonusTitleStrKey", "BonusDesc1StrKey",
				"BonusDesc2StrKey"
			}, null, null, null)
		}));
	}
}
