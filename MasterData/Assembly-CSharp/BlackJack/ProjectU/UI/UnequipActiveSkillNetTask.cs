using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class UnequipActiveSkillNetTask : NetWorkTaskBase
{
	private int m_charId;

	private int m_skillId;

	public UnequipActiveSkillNetTask(int p1, int p2)
	{
		m_charId = p1;
		m_skillId = p2;
		m_autoRetry = false;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnUnequipActiveSkill += EventOnUnequipActiveSkill;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnUnequipActiveSkill -= EventOnUnequipActiveSkill;
		}
	}

	private void EventOnUnequipActiveSkill(int p1, int p2, int p3)
	{
		Result = p1;
		m_charId = p2;
		m_skillId = p3;
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendUnequipActiveSkill(m_charId, m_skillId);
	}
}
