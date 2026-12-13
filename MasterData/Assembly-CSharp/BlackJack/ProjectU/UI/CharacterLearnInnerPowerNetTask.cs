using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class CharacterLearnInnerPowerNetTask : NetWorkTaskBase
{
	private int m_charId;

	private InnerPowerBranch m_branch;

	public int CharId => m_charId;

	public CharacterLearnInnerPowerNetTask(int _1, InnerPowerBranch _1)
	{
		m_charId = _1;
		m_branch = _1;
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

	private void OnLearnInnerPower(int _1, int _1, InnerPowerBranch _1)
	{
		Result = _1;
		m_charId = _1;
		m_branch = _1;
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendInnerPowerGradeUp(m_charId, m_branch);
	}
}
