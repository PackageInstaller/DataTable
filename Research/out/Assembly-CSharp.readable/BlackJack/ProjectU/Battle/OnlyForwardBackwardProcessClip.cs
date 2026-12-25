using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Battle;

public class OnlyForwardBackwardProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		base.OnStartClip();
		ActionProcessOnlyForwardBackward actionProcessOnlyForwardBackward = m_actionProcess as ActionProcessOnlyForwardBackward;
		Singleton<BattleSceneManager>.Instance.StartMoveLimitEfx(new Grid2D(actionProcessOnlyForwardBackward.m_posX, actionProcessOnlyForwardBackward.m_posY), !isInstant, End);
	}
}
