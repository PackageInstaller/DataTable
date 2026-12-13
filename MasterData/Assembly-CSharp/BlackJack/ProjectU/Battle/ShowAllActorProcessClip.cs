using System.Collections.Generic;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Battle;

public class ShowAllActorProcessClip : ProcessClip
{
	public List<int> exceptSet;

	public static ShowAllActorProcessClip Create(List<int> _1)
	{
		ShowAllActorProcessClip showAllActorProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<ShowAllActorProcessClip>();
		showAllActorProcessClip.exceptSet = _1;
		return showAllActorProcessClip;
	}

	protected override void OnStartClip()
	{
		BattleSceneActorManager.Instance.ShowBattleSceneActorExcept(exceptSet);
		End();
	}
}
