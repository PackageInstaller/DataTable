using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class EquipActiveSkillNetTask : NetWorkTaskBase
{
	private int m_charId;

	private int m_skillId;

	public EquipActiveSkillNetTask(int _1, int _1)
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
			projectUPlayerContext.EventOnEquipActiveSkill += OnEquipActiveSkill;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnEquipActiveSkill -= OnEquipActiveSkill;
		}
	}

	private void OnEquipActiveSkill(int _1, int _1, int _1)
	{
		Result = _1;
		m_charId = _1;
		m_skillId = _1;
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendEquipActiveSkill(m_charId, m_skillId);
	}
}
