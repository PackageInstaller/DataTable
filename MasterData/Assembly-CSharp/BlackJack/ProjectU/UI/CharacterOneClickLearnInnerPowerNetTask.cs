using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class CharacterOneClickLearnInnerPowerNetTask : NetWorkTaskBase
{
	private InnerPowerBranch m_branch;

	public int CharId { get; private set; }

	public int DestUnitId { get; private set; }

	public CharacterOneClickLearnInnerPowerNetTask(int p1, InnerPowerBranch p2, int p3)
	{
		CharId = p1;
		m_branch = p2;
		DestUnitId = p3;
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

	private void OnLearnInnerPower(int p1, int p2)
	{
		Result = p1;
		DestUnitId = p2;
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendCharacterInnerPowerOneClickUpgradeReq(CharId, (int)m_branch, DestUnitId);
	}
}
