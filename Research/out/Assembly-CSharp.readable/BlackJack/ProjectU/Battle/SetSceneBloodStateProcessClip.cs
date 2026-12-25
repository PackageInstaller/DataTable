using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Battle;

public class SetSceneBloodStateProcessClip : ProcessClip
{
	public bool state;

	public static SetSceneBloodStateProcessClip Create(bool p1)
	{
		SetSceneBloodStateProcessClip setSceneBloodStateProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<SetSceneBloodStateProcessClip>();
		setSceneBloodStateProcessClip.state = p1;
		return setSceneBloodStateProcessClip;
	}

	protected override void OnStartClip()
	{
		if (!Singleton<BattleWithdrawManager>.Instance.IsInWithDrawChangeTurn)
		{
			BattleSceneActorManager.Instance.ShowOrHideAllSceneBlood(state);
		}
		End();
	}
}
