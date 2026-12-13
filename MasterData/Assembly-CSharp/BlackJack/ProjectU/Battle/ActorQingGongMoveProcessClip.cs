using BlackJack.ProjectU.Scene;
using UnityEngine;

namespace BlackJack.ProjectU.Battle;

public class ActorQingGongMoveProcessClip : ProcessClip
{
	public int actorId;

	public bool isRapid;

	public Vector3 destPos;

	public bool isLarge;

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
		Vector3 vector = destPos - battleSceneActor.transform.position;
		vector.y = 0f;
		battleSceneActor.UpdateActorPhysicalDir(vector);
		if (isInstant || isRapid)
		{
			battleSceneActor.transform.position = destPos;
			battleSceneActor.AdjustActorPhysicsHeight();
			End();
			return;
		}
		battleSceneActor.SetAnimatorParam("Move", _1: false);
		float horizontalMotionRootRatio = Vector3.Distance(battleSceneActor.transform.position, destPos);
		float num = battleSceneActor.PlayAnimation(isLarge ? "Jump.JumpLarge" : "Jump.JumpSmall", true);
		battleSceneActor.SetHorizontalMotionRootRatio(horizontalMotionRootRatio);
		battleSceneActor.SetVerticalMotionRootRatio(1f);
		battleSceneActor.SetRootMotionEnable();
		DelayEnd(num);
	}

	protected override void OnEndClip()
	{
		base.OnEndClip();
		SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(actorId);
		if (sceneActor != null)
		{
			sceneActor.SetRootMotionDisable();
			sceneActor.SetActorPosition(destPos);
			sceneActor.AdjustActorPhysicsHeight();
		}
	}
}
