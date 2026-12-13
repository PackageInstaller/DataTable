using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class EuqipPassiveSkillNetTask : NetWorkTaskBase
{
	private int m_charId;

	private int m_skillId;

	public EuqipPassiveSkillNetTask(int _1, int _1)
	{
		m_charId = _1;
		m_skillId = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnEquipPassiveSkill += OnEquipPassiveSkill;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnEquipPassiveSkill -= OnEquipPassiveSkill;
		}
	}

	private void OnEquipPassiveSkill(int _1, int _1, int _1)
	{
		Result = _1;
		m_charId = _1;
		m_skillId = _1;
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendEquipPassiveSkill(m_charId, m_skillId);
	}
}
