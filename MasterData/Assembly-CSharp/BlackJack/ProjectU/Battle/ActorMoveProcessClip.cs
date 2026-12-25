using System.Collections.Generic;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using UnityEngine;

namespace BlackJack.ProjectU.Battle;

public class ActorMoveProcessClip : ProcessClip
{
	public int actorId;

	public List<Vector3> waypointList = new List<Vector3>();

	public bool isWalk;

	public bool isRapid;

	public Grid2D destLocaltion;

	private MoveToDestCatmuller m_iter;

	public override bool canStart => !IsCancelMoveAction();

	public override bool needStop => IsCancelMoveAction();

	private bool IsCancelMoveAction()
	{
		BattleSceneActor battleSceneActor = BattleSceneActorManager.Instance.GetSceneActor(actorId) as BattleSceneActor;
		if (battleSceneActor != null)
		{
			return battleSceneActor.IsCancelMoveAction;
		}
		return false;
	}

	protected override void OnStartClip()
	{
		BattleSceneActor battleSceneActor = BattleSceneActorManager.Instance.GetSceneActor(actorId) as BattleSceneActor;
		if (battleSceneActor == null)
		{
			End();
			return;
		}
		battleSceneActor.SetAnimatorParam("Move", p2: true);
		battleSceneActor.SetClipOverrideName("Move", EIdleOverridePriority.Move, isWalk ? "Walk" : "Move");
		battleSceneActor.PlayAnimation("Move");
		m_iter = new MoveToDestCatmuller(battleSceneActor, waypointList, isWalk ? 1f : 0.17887498f, End);
		if (isInstant || isRapid)
		{
			while (m_iter.isRunning)
			{
				m_iter.Tick(0.1f);
			}
			battleSceneActor.SetAnimatorParam("Move", p2: false);
		}
	}

	protected override void OnUpdate(float p1)
	{
		m_iter.Tick(p1);
	}
}
