using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSouShenMonsterRefinerInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSouShenMonsterRefinerInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CilDb25maWdEYXRhU291U2hlbk1vbnN0ZXJSZWZpbmVySW5mby5wcm90bxIU\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8a\n            E1N1YkRhdGFEZWZpbmUucHJvdG8imQUKI0NvbmZpZ0RhdGFTb3VTaGVuTW9u\n            c3RlclJlZmluZXJJbmZvEgoKAklEGAIgASgFEhMKC0NoYXJhY3RlcklkGAMg\n            ASgFEhEKCU5QQ0NoYXJJZBgEIAEoBRIQCghOUENMZXZlbBgFIAEoBRIqCiJP\n            dmVycmlkZVByb3BlcnRpZXNUZW1wbGF0ZUdyb3VwSWRzGAYgAygFEh8KF01v\n            bnN0ZXJSZWZpbmVyU3BlbGxDb3N0GAcgASgFEhUKDVNwZWxsVXNlTGltaXQY\n            CCABKAUSFQoNU3BlbGxDb29sRG93bhgJIAEoBRIWCg5JbmhlcmVudEJ1Zklk\n            cxgKIAMoBRIQCghUYWxlbnRJZBgLIAMoBRIaChJJbnRlcmFjdEFjdGlvbkxp\n            c3QYDCADKAkSGQoRRGVmYXVsdEFjdGlvbkxpc3QYDSADKAkSRAoSQ2hhcmFj\n            dGVyUGxhY2VUeXBlGA4gASgOMiguQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQ2hh\n            cmFjdGVyUGxhY2VUeXBlEhQKDFNwZWxsRWZmZWN0cxgPIAMoBRIRCglTZXBs\n            bEljb24YECABKAkSMQoHSW5pdFRhZxgRIAEoDjIgLkJsYWNrSmFjay5Db25m\n            aWdEYXRhLlNvdVNoZW5UYWcSEgoKTmFtZVN0cktleRgSIAEoCRIZChFEZXNj\n            cmlwdGlvblN0cktleRgTIAEoCRIdChVTcGVsbEVmZmVjdE5hbWVTdHJLZXkY\n            FCABKAkSHQoVU3BlbGxFZmZlY3REZXNjU3RyS2V5GBUgASgJEigKIFNwZWxs\n            RWZmZWN0RGVzY091dE9mQmF0dGxlU3RyS2V5GBYgASgJEhcKD1JhbmdlRGVz\n            Y1N0cktleRgXIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSouShenMonsterRefinerInfo), ConfigDataSouShenMonsterRefinerInfo.Parser, new string[22]
			{
				"ID", "CharacterId", "NPCCharId", "NPCLevel", "OverridePropertiesTemplateGroupIds", "MonsterRefinerSpellCost", "SpellUseLimit", "SpellCoolDown", "InherentBufIds", "TalentId",
				"InteractActionList", "DefaultActionList", "CharacterPlaceType", "SpellEffects", "SepllIcon", "InitTag", "NameStrKey", "DescriptionStrKey", "SpellEffectNameStrKey", "SpellEffectDescStrKey",
				"SpellEffectDescOutOfBattleStrKey", "RangeDescStrKey"
			}, null, null, null)
		}));
	}
}
