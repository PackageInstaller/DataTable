using BlackJack.ProjectU.Other;

namespace BlackJack.ProjectU.Battle;

public class ReplayStateProcessClip : ProcessClip
{
	private bool m_isReplaying;

	public static ProcessClip Create(bool _1)
	{
		ReplayStateProcessClip replayStateProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<ReplayStateProcessClip>();
		replayStateProcessClip.m_isReplaying = _1;
		return replayStateProcessClip;
	}

	protected override void OnStartClip()
	{
		BattleLocalManager.Instance.IsReplaying = m_isReplaying;
		End();
	}
}
