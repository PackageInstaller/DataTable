using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum StaminaBoxSystemType
{
	[ProtoEnum(Name = "SBST_CAMPAIGN")]
	SbstCampaign = 1,
	[ProtoEnum(Name = "SBST_BATTLE_CAMPAIGN")]
	SbstBattleCampaign,
	[ProtoEnum(Name = "SBST_WORLD_ENEMY")]
	SbstWorldEnemy,
	[ProtoEnum(Name = "SBST_MULTI_CAMPAIGN")]
	SbstMultiCampaign
}
