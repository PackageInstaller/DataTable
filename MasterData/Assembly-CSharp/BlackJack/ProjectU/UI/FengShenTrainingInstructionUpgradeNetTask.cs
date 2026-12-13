using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class FengShenTrainingInstructionUpgradeNetTask : NetWorkTaskBase<FengShenTrainingInstructionUpgradeNetTask>
{
	private int m_instructionId;

	public FengShenTrainingInstructionUpgradeNetTask(int _1)
	{
		m_instructionId = _1;
	}

	protected override bool StartNetWorking()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext))
		{
			return false;
		}
		return base.StartNetWorking() & projectUPlayerContext.SendFengShenTrainingInstructionUpgradeReq(m_instructionId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnFengShenTrainingInstructionUpgradeAck += OnEventFengShenTrainingInstructionUpgrade;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnFengShenTrainingInstructionUpgradeAck -= OnEventFengShenTrainingInstructionUpgrade;
		}
	}

	private void OnEventFengShenTrainingInstructionUpgrade(int _1, int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
