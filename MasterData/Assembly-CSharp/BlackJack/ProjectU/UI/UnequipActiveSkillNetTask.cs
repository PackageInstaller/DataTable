using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class UnequipActiveSkillNetTask : NetWorkTaskBase
{
	private int m_charId;

	private int m_skillId;

	public UnequipActiveSkillNetTask(int _1, int _1)
	{
		m_charId = _1;
		m_skillId = _1;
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

	private void EventOnUnequipActiveSkill(int _1, int _1, int _1)
	{
		Result = _1;
		m_charId = _1;
		m_skillId = _1;
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendUnequipActiveSkill(m_charId, m_skillId);
	}
}
