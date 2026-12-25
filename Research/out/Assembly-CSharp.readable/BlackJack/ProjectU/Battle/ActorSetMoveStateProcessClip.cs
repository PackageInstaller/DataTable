using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Battle;

public class ActorSetMoveStateProcessClip : ProcessClip
{
	public int actorId;

	public bool isMoving;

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
		if (battleSceneActor != null)
		{
			battleSceneActor.IsMoving = isMoving;
		}
		End();
	}
}
