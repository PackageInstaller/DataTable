using CSnap.Core;
using CSnap.Gameplay;
using CustomGamePlay;
using Entitas;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace CSnap.Server;

[Name("寻找友军单位", 0)]
[Description("用来给npc单位寻找己方玩家")]
[Category("行为树/目标")]
public class BTAT_FindAllyTarget : BT_ActionTask
{
	public BBParameter<GameObject> AllyTarget;

	protected override void OnExecute()
	{
		SetDetectedFriendliesState(on: true);
	}

	protected override void OnUpdate()
	{
		AICombatComponent component = Context.OwnerEntity.GetComponent<AICombatComponent, Game>();
		if (component == null)
		{
			EndAction(success: false);
			return;
		}
		float num = AISenseSourceInfo.InvalidScore;
		foreach (AISenseSourceInfo senseSource in component.SenseSourceList)
		{
			if (!senseSource.IsInvalid)
			{
				Entity entity = Context.AttachedEntityWorld.GetEntity(senseSource.SourceId.EntityId);
				if (entity != null && TeamUtils.IsTeamMate(Context.OwnerEntity, entity) && senseSource.Score > num)
				{
					num = senseSource.Score;
					AllyTarget.value = Context.AttachedEntityWorld.GetEntityActor<EntityActor>(entity)?.gameObject;
				}
			}
		}
		if (num > AISenseSourceInfo.InvalidScore)
		{
			SetDetectedFriendliesState(on: false);
			EndAction(success: true);
		}
	}

	private void SetDetectedFriendliesState(bool on)
	{
		foreach (AISenseConfig item in Context.OwnerEntity.GetComponent<AIPerceptionComponent, Game>().SensesConfig)
		{
			if (item.SourceType == PerceptionSourceType.kSenseSight)
			{
				item.DigestPropertyDirty = true;
				item.DetectionByAffiliation.DetectedFriendlies = (on ? 1 : 0);
			}
		}
	}
}
