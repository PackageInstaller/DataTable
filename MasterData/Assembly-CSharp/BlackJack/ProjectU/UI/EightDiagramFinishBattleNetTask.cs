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

	public EightDiagramFinishBattleNetTask(int _1, bool _1, BattleRecord _1)
	{
		m_levelId = _1;
		m_isHard = _1;
		m_record = _1;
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

	protected void OnEightDiagramBattleFinishAck(int _1, List<BagItem> _1)
	{
		Result = _1;
		m_rewards = _1;
		OnTransactionComplete();
	}
}
