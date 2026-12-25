using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class EightDiagramFinishBattleNetTask : NetWorkTaskBase
{
	public int m_levelId;

	public bool m_isHard;

	public List<BagItem> m_rewards = new List<BagItem>();

	public BattleRecord m_record;

	public EightDiagramFinishBattleNetTask(int p1, bool p2, BattleRecord p3)
	{
		m_levelId = p1;
		m_isHard = p2;
		m_record = p3;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnEightDiagramBattleFinishAck += OnEightDiagramBattleFinishAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnEightDiagramBattleFinishAck -= OnEightDiagramBattleFinishAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendEightDiagramBattleFinishReq(m_levelId, m_isHard, m_record);
	}

	protected void OnEightDiagramBattleFinishAck(int p1, List<BagItem> p2)
	{
		Result = p1;
		m_rewards = p2;
		OnTransactionComplete();
	}
}
