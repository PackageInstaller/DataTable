using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum FaBaoEnergyRecoverType
{
	[OriginalName("FaBaoEnergyRecoverType_None")]
	FaBaoEnergyRecoverType_None,
	[OriginalName("FaBaoEnergyRecoverType_BattleTurnStart")]
	FaBaoEnergyRecoverType_BattleTurnStart,
	[OriginalName("FaBaoEnergyRecoverType_UseSkill")]
	FaBaoEnergyRecoverType_UseSkill,
	[OriginalName("FaBaoEnergyRecoverType_Kill")]
	FaBaoEnergyRecoverType_Kill,
	[OriginalName("FaBaoEnergyRecoverType_Hit")]
	FaBaoEnergyRecoverType_Hit,
	[OriginalName("FaBaoEnergyRecoverType_ChaseAttack")]
	FaBaoEnergyRecoverType_ChaseAttack,
	[OriginalName("FaBaoEnergyRecoverType_DoubleAttack")]
	FaBaoEnergyRecoverType_DoubleAttack,
	[OriginalName("FaBaoEnergyRecoverType_Fightback")]
	FaBaoEnergyRecoverType_Fightback,
	[OriginalName("FaBaoEnergyRecoverType_AttachBuf")]
	FaBaoEnergyRecoverType_AttachBuf,
	[OriginalName("FaBaoEnergyRecoverType_BattleTurnStartCustomize")]
	FaBaoEnergyRecoverType_BattleTurnStartCustomize,
	[OriginalName("FaBaoEnergyRecoverType_MoveDistance")]
	FaBaoEnergyRecoverType_MoveDistance,
	[OriginalName("FaBaoEnergyRecoverType_PassThroughEnemy")]
	FaBaoEnergyRecoverType_PassThroughEnemy
}
