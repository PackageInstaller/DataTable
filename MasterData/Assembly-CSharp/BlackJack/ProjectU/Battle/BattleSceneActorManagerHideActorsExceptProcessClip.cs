using System.Collections.Generic;
using BlackJack.ProjectU.Other;

namespace BlackJack.ProjectU.Battle;

public class BattleSceneActorManagerHideActorsExceptProcessClip : ProcessClip
{
	public IList<int> actors;

	public static BattleSceneActorManagerHideActorsExceptProcessClip Create(IList<int> _1)
	{
		BattleSceneActorManagerHideActorsExceptProcessClip battleSceneActorManagerHideActorsExceptProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<BattleSceneActorManagerHideActorsExceptProcessClip>();
		battleSceneActorManagerHideActorsExceptProcessClip.actors = _1;
		return battleSceneActorManagerHideActorsExceptProcessClip;
	}

	protected override void OnStartClip()
	{
		End();
	}
}
