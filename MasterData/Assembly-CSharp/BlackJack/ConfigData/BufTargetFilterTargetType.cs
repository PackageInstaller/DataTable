using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum BufTargetFilterTargetType
{
	[OriginalName("BufTargetFilterTargetType_None")]
	BufTargetFilterTargetType_None,
	[OriginalName("BufTargetFilterTargetType_Friendly")]
	BufTargetFilterTargetType_Friendly,
	[OriginalName("BufTargetFilterTargetType_NotFriendly")]
	BufTargetFilterTargetType_NotFriendly,
	[OriginalName("BufTargetFilterTargetType_MyMaster")]
	BufTargetFilterTargetType_MyMaster,
	[OriginalName("BufTargetFilterTargetType_MySummons")]
	BufTargetFilterTargetType_MySummons,
	[OriginalName("BufTargetFilterTargetType_AnySummons")]
	BufTargetFilterTargetType_AnySummons,
	[OriginalName("BufTargetFilterTargetType_Facilitie")]
	BufTargetFilterTargetType_Facilitie,
	[OriginalName("BufTargetFilterTargetType_GroundBuf")]
	BufTargetFilterTargetType_GroundBuf,
	[OriginalName("BufTargetFilterTargetType_PlayerOrNPC")]
	BufTargetFilterTargetType_PlayerOrNPC,
	[OriginalName("BufTargetFilterTargetType_NotMyMaster")]
	BufTargetFilterTargetType_NotMyMaster,
	[OriginalName("BufTargetFilterTargetType_IncludeCharList")]
	BufTargetFilterTargetType_IncludeCharList,
	[OriginalName("BufTargetFilterTargetType_NotIncludeCharList")]
	BufTargetFilterTargetType_NotIncludeCharList,
	[OriginalName("BufTargetFilterTargetType_IsBehindTarget")]
	BufTargetFilterTargetType_IsBehindTarget,
	[OriginalName("BufTargetFilterTargetType_IsInSkillRange")]
	BufTargetFilterTargetType_IsInSkillRange,
	[OriginalName("BufTargetFilterTargetType_HasDivineWeaponSkill")]
	BufTargetFilterTargetType_HasDivineWeaponSkill
}
