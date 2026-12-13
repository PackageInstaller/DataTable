using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum XiyouChooseEffectType
{
	[OriginalName("XiyouChooseEffectType_None")]
	XiyouChooseEffectType_None,
	[OriginalName("XiyouChooseEffectType_TriggerEffect")]
	XiyouChooseEffectType_TriggerEffect,
	[OriginalName("XiyouChooseEffectType_UpgradeMonsterRefinerSkill")]
	XiyouChooseEffectType_UpgradeMonsterRefinerSkill,
	[OriginalName("XiyouChooseEffectType_DropRelic")]
	XiyouChooseEffectType_DropRelic
}
