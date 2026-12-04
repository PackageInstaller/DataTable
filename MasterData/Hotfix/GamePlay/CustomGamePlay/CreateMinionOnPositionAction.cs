#define LOG_PUBLISH
using CSnap.Core;
using CSnap.Math;
using Entitas;
using cfg.AI;
using cfg.common;

namespace CustomGamePlay;

[GenerateTemplate]
[SkillActionType(ESkillActionType.CreateMinionOnPosition)]
public class CreateMinionOnPositionAction : SkillActionBase
{
	protected override void OnExecute(uint entityId, uint senderId, uint casterId, SkillActionConfig Config, FSkillActionExecuteParam executeParam)
	{
		if (OwnerWorld.IsRunningClient() && !OwnerWorld.IsStandalone)
		{
			return;
		}
		int byIndex = Config.ActionParamA.GetByIndex(0);
		int byIndex2 = Config.ActionParamC.GetByIndex(0);
		float lifetime = (float)Config.ActionParamD.GetByIndex(0) * 0.001f;
		float3 zero = float3.zero;
		float3 forward = float3.forward;
		if (byIndex2 == 1)
		{
			if (executeParam.SkillActionExecuteWay != ESkillActionExecuteWay.Ability)
			{
				Log.Error($"[CreateMinionOnPositionAction] id:{Config.Id} this action should only be raised by ability, source:{executeParam.SkillActionExecuteWay} {executeParam.BDSource}");
				return;
			}
			Entity entity = OwnerWorld.GetEntity(entityId);
			PlayerAimViewComponent playerAimViewComponent = ((entity != null) ? entity.GetComponent<PlayerAimViewComponent>() : null);
			if (entity == null || playerAimViewComponent == null)
			{
				Log.Error($"[CreateMinionOnPositionAction] id:{Config.Id} OwnerEntity {entityId} or playerAimViewComponent is null ");
				return;
			}
			zero = playerAimViewComponent.AbilityTargetPosition;
			forward = playerAimViewComponent.AbilityTargetRotation;
			EntitySpawnUtil.SpawnMonsterEntity(spawnInfo: new MonsterSpawnInfo
			{
				SpawnPos = zero,
				SpawnRot = forward,
				LevelType = LevelType.Normal,
				MonsterInstanceId = byIndex,
				PerceptionType = (PerceptionSourceType)10,
				team = (ETeam)TeamUtils.GetTeamGroupId(OwnerWorld, entityId),
				camp = ECamp.Player,
				isStandaloneMonster = OwnerWorld.IsStandalone,
				SpawnEventName = "SummonMinion",
				StartActionImmediately = true,
				MasterEntityId = entityId,
				BDSource = executeParam.BDSource,
				Lifetime = lifetime
			}, world: OwnerWorld);
		}
		else
		{
			Log.Error($"[CreateMinionOnPositionAction] id:{Config.Id} PosType {byIndex2} not supported yet");
		}
	}
}
