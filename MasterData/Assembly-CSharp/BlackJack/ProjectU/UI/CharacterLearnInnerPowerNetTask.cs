using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class CharacterLearnInnerPowerNetTask : NetWorkTaskBase
{
	private int m_charId;

	private InnerPowerBranch m_branch;

	public int CharId => m_charId;

	public CharacterLearnInnerPowerNetTask(int p1, InnerPowerBranch p2)
	{
		m_charId = p1;
		m_branch = p2;
		m_autoRetry = false;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnLearnInnerPower += OnLearnInnerPower;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnLearnInnerPower -= OnLearnInnerPower;
		}
	}

	private void OnLearnInnerPower(int p1, int p2, InnerPowerBranch p3)
	{
		Result = p1;
		m_charId = p2;
		m_branch = p3;
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendInnerPowerGradeUp(m_charId, m_branch);
	}
}
