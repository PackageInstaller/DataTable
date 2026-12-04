using System.Collections.Generic;
using CSnap.Core;
using CustomGamePlay;
using Entitas;

namespace CSnap.Client;

public class LocalRevengeTargetTagReactiveSystem : ReactiveSystemBase<Game>, ICleanupSystem, ISystem
{
	protected uint MarkTagFrame;

	protected uint ClearMarkFrame;

	protected uint MarkedTagEntityId;

	private uint DisplayRevengeIndicatorFrame;

	protected override void OnCreate()
	{
		IMatcher matcher = Matcher.AllOfTags(51);
		IGroup obj = GetContext<Game>().GetGroup(matcher);
		monitors += obj.OnAdded(ProcessAdd);
		monitors += obj.OnRemoved(ProcessRemove);
		DisplayRevengeIndicatorFrame = GetWorld().CalcFrameAfterSecs(GameConfigManager.GetCurModeConfigData(GetWorld()).DisplayRevengeIndicatorDuration);
	}

	protected void ProcessAdd(List<Entity> entities)
	{
		MarkTagFrame = GetWorld().CommandFrame;
		ClearMarkFrame = MarkTagFrame + DisplayRevengeIndicatorFrame;
		MarkedTagEntityId = entities.get_Item(0).ID;
		Signals.Get<DisplayRevengeIndicator>().Dispatch(new FAIHudInfo
		{
			OwnerEntityId = MarkedTagEntityId
		});
	}

	protected void ProcessRemove(List<Entity> entities)
	{
		if (entities.get_Item(0).ID == MarkedTagEntityId)
		{
			ResetMark();
		}
		Signals.Get<HideRevengeIndicator>().Dispatch(new FAIHudInfo
		{
			OwnerEntityId = entities.get_Item(0).ID
		});
	}

	protected override void OnExecute()
	{
		if (MarkTagFrame == 0 || ClearMarkFrame == 0 || MarkedTagEntityId == 0)
		{
			return;
		}
		if (GetWorld().CommandFrame >= ClearMarkFrame)
		{
			DetachRevengeTagFromTarget();
			ResetMark();
			return;
		}
		Entity entity = GetWorld().GetEntity(MarkedTagEntityId);
		if (entity == null || !PawnUtil.IsAlive(entity))
		{
			DetachRevengeTagFromTarget();
			ResetMark();
		}
	}

	public void DetachRevengeTagFromTarget()
	{
		Entity entity = PawnUtil.LocalPlayerEntity(GetWorld());
		if (entity != null)
		{
			uint iD = entity.ID;
			Entity entity2 = GetWorld().GetEntity(iD);
			if (entity2 != null && entity2.GetComponent<BaseCombatActorComponent, Game>().BaseCombatActor is CombatActorPlayer combatActorPlayer)
			{
				combatActorPlayer.DetachRevengeTagFromTarget();
			}
		}
	}

	public void ResetMark(bool force = false)
	{
		MarkTagFrame = 0u;
		MarkedTagEntityId = 0u;
		ClearMarkFrame = 0u;
	}

	public void Cleanup()
	{
		ResetMark();
	}
}
