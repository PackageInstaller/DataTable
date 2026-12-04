using CSnap.Core;
using Entitas;
using cfg.AI;

namespace CustomGamePlay;

[TimelineEvent(ELogicTimelineEventType.OpenUIEvent_Role, typeof(TimelineSummonMinionTrack_Role), 10)]
public class TimelineSummonMinionEvent_Role : LogicTimelineDurationEventBase
{
	public FCreateMinionParam Param;

	protected override void OnInit(World world, LogicTimelineDurationEventArgs durationEventArgs)
	{
	}

	protected override LogicTimelineDurationEventBase? OnCopyLogicTimelineEventBase()
	{
		TimelineSummonMinionEvent_Role oneObject = CommonObjectPool.Instance().GetOneObject<TimelineSummonMinionEvent_Role>();
		oneObject.Param = Param;
		return oneObject;
	}

	protected override void OnTrigger(float curFrameIndex)
	{
		if (!OwnerWorld.IsRunningClient() || OwnerWorld.IsStandalone)
		{
			Entity entity = OwnerWorld.GetEntity(OwnerEntityID);
			PlayerAimViewComponent playerAimViewComponent = ((entity != null) ? entity.GetComponent<PlayerAimViewComponent>() : null);
			if (entity != null && playerAimViewComponent != null)
			{
				EntitySpawnUtil.SpawnMonsterEntity(spawnInfo: new MonsterSpawnInfo
				{
					SpawnPos = playerAimViewComponent.AbilityTargetPosition,
					SpawnRot = playerAimViewComponent.AbilityTargetRotation,
					LevelType = LevelType.Normal,
					MonsterInstanceId = Param.MonsterInstanceId,
					PerceptionType = (PerceptionSourceType)10,
					team = (ETeam)TeamUtils.GetTeamGroupId(OwnerWorld, OwnerEntityID),
					camp = ECamp.Player,
					isStandaloneMonster = OwnerWorld.IsStandalone,
					SpawnEventName = "SummonMinion",
					StartActionImmediately = true,
					MasterEntityId = OwnerEntityID,
					Lifetime = Param.Lifetime,
					BDSource = new BDSource
					{
						SourceType = EBDSourceType.Ability,
						BDSourceId = (uint)AbilityID
					}
				}, world: OwnerWorld);
			}
		}
	}

	protected override void OnFinish()
	{
	}

	public override void OnReset()
	{
		base.OnReset();
		Param = default;
	}
}
