using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum BattleSceneActorSetupFlags
{
	[OriginalName("BattleSceneActorSetupFlags_Unknow")]
	BattleSceneActorSetupFlags_Unknow = 0,
	[OriginalName("BattleSceneActorSetupFlags_UseCharConfInstanceData")]
	BattleSceneActorSetupFlags_UseCharConfInstanceData = 1,
	[OriginalName("BattleSceneActorSetupFlags_FixPose")]
	BattleSceneActorSetupFlags_FixPose = 2,
	[OriginalName("BattleSceneActorSetupFlags_CantRemove")]
	BattleSceneActorSetupFlags_CantRemove = 4,
	[OriginalName("BattleSceneActorSetupFlags_Hero")]
	BattleSceneActorSetupFlags_Hero = 6,
	[OriginalName("BattleSceneActorSetupFlags_Theatre")]
	BattleSceneActorSetupFlags_Theatre = 7
}
