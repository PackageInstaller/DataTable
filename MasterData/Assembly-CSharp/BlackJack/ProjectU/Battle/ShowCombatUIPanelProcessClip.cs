using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Battle;

public class ShowCombatUIPanelProcessClip : ProcessClip
{
	public int srcId;

	public int skillId;

	public Grid2D destLocation;

	public int cooperateActorId;

	public int realHitterId;

	protected override void OnStartClip()
	{
		SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(srcId);
		SceneActorBase sceneActor2 = BattleSceneActorManager.Instance.GetSceneActor(realHitterId);
		if (sceneActor2 == null)
		{
			BattleSceneActorManager.Instance.GetSceneActor(destLocation, ActorType.Actor);
		}
		if (sceneActor != null && sceneActor2 != null)
		{
			CombatActorWrap combatActorWrap = new CombatActorWrap
			{
				attackerId = srcId,
				cooperateAttackerId = cooperateActorId,
				hitterId = sceneActor2.ActorId,
				skillId = skillId,
				onEnd = End
			};
			Singleton<EventManager>.Instance._0024sNb(EventID.CombatFlow_OnShowCombatUIPanel, combatActorWrap);
		}
		else
		{
			End();
		}
	}

	public override void OnRelease()
	{
		base.OnRelease();
		cooperateActorId = 0;
	}
}
