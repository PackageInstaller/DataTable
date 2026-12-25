using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class EquipActiveSkillNetTask : NetWorkTaskBase
{
	private int m_charId;

	private int m_skillId;

	public EquipActiveSkillNetTask(int p1, int p2)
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

	private void OnEquipActiveSkill(int p1, int p2, int p3)
	{
		Result = p1;
		m_charId = p2;
		m_skillId = p3;
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendEquipActiveSkill(m_charId, m_skillId);
	}
}
