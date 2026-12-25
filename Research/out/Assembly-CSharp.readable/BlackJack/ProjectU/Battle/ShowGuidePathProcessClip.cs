using System.Collections.Generic;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Battle;

public class ShowGuidePathProcessClip : ProcessClip
{
	public List<BattleGrid> gridList;

	public override void OnRelease()
	{
		base.OnRelease();
		gridList = null;
	}

	protected override void OnStartClip()
	{
		if (!isInstant)
		{
			Singleton<BattleSceneGridManager>.Instance.ShowGuidePath(gridList);
		}
		End();
	}
}
