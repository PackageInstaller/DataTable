using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum HomeBuffValType
{
	[ProtoEnum(Name = "HBVT_NUM")]
	HbvtNum = 1,
	[ProtoEnum(Name = "HBVT_RATIO")]
	HbvtRatio,
	[ProtoEnum(Name = "HBVT_TIME")]
	HbvtTime,
	[ProtoEnum(Name = "HBVT_CATCH_PET")]
	HbvtCatchPet,
	[ProtoEnum(Name = "HBVT_BATTLE_ATTR")]
	HbvtBattleAttr
}
