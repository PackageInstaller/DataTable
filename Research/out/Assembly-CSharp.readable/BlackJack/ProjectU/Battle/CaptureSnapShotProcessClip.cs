using BlackJack.ProjectU.Other;

namespace BlackJack.ProjectU.Battle;

public class CaptureSnapShotProcessClip : ProcessClip
{
	public static CaptureSnapShotProcessClip Create()
	{
		return Singleton<ClassPoolManager>.Instance.Fetch<CaptureSnapShotProcessClip>();
	}

	protected override void OnStartClip()
	{
		MonoSingleton<WithDrawSnapShotLocalDataManager>.Instance.CreateSnapShot(BattleStaticVar.curTurnNum, End);
	}
}
