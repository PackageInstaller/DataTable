using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Battle;

public class SkipCutSceneProcessClip : ProcessClip
{
	protected override void OnStartClip()
	{
		base.OnStartClip();
		Singleton<EventManager>.Instance._0024bOb(EventID.Battle_SkipCutScene);
		End();
	}
}
