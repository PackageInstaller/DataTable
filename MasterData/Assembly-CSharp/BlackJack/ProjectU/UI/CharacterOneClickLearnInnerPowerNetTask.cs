using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class CharacterOneClickLearnInnerPowerNetTask : NetWorkTaskBase
{
	private InnerPowerBranch m_branch;

	public int CharId { get; private set; }

	public int DestUnitId { get; private set; }

	public CharacterOneClickLearnInnerPowerNetTask(int _1, InnerPowerBranch _1, int _1)
	{
		CharId = _1;
		m_branch = _1;
		DestUnitId = _1;
		m_autoRetry = false;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnCharacterInnerPowerOneClickUpgradeAck += OnLearnInnerPower;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnCharacterInnerPowerOneClickUpgradeAck -= OnLearnInnerPower;
		}
	}

	private void OnLearnInnerPower(int _1, int _1)
	{
		Result = _1;
		DestUnitId = _1;
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendCharacterInnerPowerOneClickUpgradeReq(CharId, (int)m_branch, DestUnitId);
	}
}
