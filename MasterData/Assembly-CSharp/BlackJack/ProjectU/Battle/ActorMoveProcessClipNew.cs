using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class ActorMoveProcessClipNew : ProcessClip
{
	public int actorId;

	public List<Grid2D> waypointList = new List<Grid2D>();

	public List<List<BattleGrid>> showPathList = new List<List<BattleGrid>>();

	public bool isWalk;

	public bool isRapid;

	public bool isContinueMove;

	private MoveToDestCatmullerNew m_iter = new MoveToDestCatmullerNew();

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

	public override void OnRelease()
	{
		base.OnRelease();
		m_iter.Clear();
		waypointList.Clear();
		showPathList.Clear();
	}

	protected override void OnStartClip()
	{
		BattleSceneActor battleSceneActor = BattleSceneActorManager.Instance.GetSceneActor(actorId) as BattleSceneActor;
		if (battleSceneActor == null)
		{
			End();
			return;
		}
		float num = (isWalk ? 1f : (5.6f * battleSceneActor.MoveSpeedRate));
		ConfigDataCharacterShowInfo configDataCharacterShowInfo = null;
		if (battleSceneActor.BattleActorInfo != null)
		{
			configDataCharacterShowInfo = battleSceneActor.BattleActorInfo.CharacterShowInfo;
			if (configDataCharacterShowInfo != null)
			{
				num *= configDataCharacterShowInfo.MoveSpeedRatio;
			}
		}
		m_iter.Init(battleSceneActor, waypointList, showPathList, num, isContinueMove, End);
		if (isInstant || isRapid)
		{
			while (m_iter.isRunning)
			{
				m_iter.Tick(0.1f);
			}
		}
		else
		{
			battleSceneActor.SetAnimatorParam("Move", _1: true);
			battleSceneActor.SetClipOverrideName("Move", EIdleOverridePriority.Move, isWalk ? "Walk" : "Move");
			battleSceneActor.PlayAnimation("Move", _1: false, 0.2f);
		}
	}

	protected override void OnUpdate(float _1)
	{
		m_iter.Tick(_1);
	}

	protected override void OnEndClip()
	{
		BattleUITask.GetUITask().ForceRefreshActorSkillStateAfterMove();
		base.OnEndClip();
	}
}
