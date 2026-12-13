using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class TianDiZhanJiChallengeSweepNetTask : TianDiZhanJiNetTaskBase<TianDiZhanJiChallengeSweepNetTask>
{
	private int m_levelId;

	public List<BagItem> Rewards { get; private set; }

	public TianDiZhanJiChallengeSweepNetTask(int _1)
	{
		m_levelId = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnTianDiZhanJiBattleSweepAck += OnTianDiZhanJiChallengeSweepStart;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnTianDiZhanJiBattleSweepAck -= OnTianDiZhanJiChallengeSweepStart;
		}
	}

	protected override bool StartNetWorking()
	{
		bool result = base.StartNetWorking();
		if (playerContext != null)
		{
			result = playerContext.SendTianDiZhanJiBattleSweepReq(m_levelId);
		}
		return result;
	}

	private void OnTianDiZhanJiChallengeSweepStart(int _1, int _1, List<BagItem> _1)
	{
		m_result = _1;
		Rewards = _1;
		OnTransactionComplete();
	}
}
