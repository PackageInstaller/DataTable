using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Battle;

public class ActorSetRawLocationProcessClip : ProcessClip
{
	public int actorId;

	public Grid2D grid;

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
		BattleActorInfoManager.Instance.GetActor(actorId).RawLocation = grid;
		if (!isInstant)
		{
			BattleSceneActorManager.Instance.UpdateSceneActorInFogState(actorId);
		}
		End();
	}
}
