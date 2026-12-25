using BlackJack.ProjectU.Other;

namespace BlackJack.ProjectU.Battle;

public class ReplayStateProcessClip : ProcessClip
{
	private bool m_isReplaying;

	public static ProcessClip Create(bool p1)
	{
		ReplayStateProcessClip replayStateProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<ReplayStateProcessClip>();
		replayStateProcessClip.m_isReplaying = p1;
		return replayStateProcessClip;
	}

	protected override void OnStartClip()
	{
		BattleLocalManager.Instance.IsReplaying = m_isReplaying;
		End();
	}
}
