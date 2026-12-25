using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSouShenMonsterCardInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSouShenMonsterCardInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiZDb25maWdEYXRhU291U2hlbk1vbnN0ZXJDYXJkSW5mby5wcm90bxIUQmxh\r\n            Y2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1\r\n            YkRhdGFEZWZpbmUucHJvdG8irgIKIENvbmZpZ0RhdGFTb3VTaGVuTW9uc3Rl\r\n            ckNhcmRJbmZvEgoKAklEGAIgASgFEhMKC0NoYXJhY3RlcklkGAMgASgFEhAK\r\n            CE5QQ0xldmVsGAQgASgFEioKIk92ZXJyaWRlUHJvcGVydGllc1RlbXBsYXRl\r\n            R3JvdXBJZHMYBSADKAUSEAoITGlmZVR1cm4YBiABKAUSGgoSQ2FuRmlyc3RU\r\n            dXJuQWN0aW9uGAcgASgFEhMKC0NhcmRFZmZlY3RzGAggAygFEhAKCFRhbGVu\r\n            dElkGAkgAygFEhoKEkNhcmRUeXBlTmFtZVN0cktleRgKIAEoCRIcChRDYXJk\r\n            RWZmZWN0TmFtZVN0cktleRgLIAEoCRIcChRDYXJkRWZmZWN0RGVzY1N0cktl\r\n            eRgMIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSouShenMonsterCardInfo), ConfigDataSouShenMonsterCardInfo.Parser, new string[11]
			{
				"ID", "CharacterId", "NPCLevel", "OverridePropertiesTemplateGroupIds", "LifeTurn", "CanFirstTurnAction", "CardEffects", "TalentId", "CardTypeNameStrKey", "CardEffectNameStrKey",
				"CardEffectDescStrKey"
			}, null, null, null)
		}));
	}
}
