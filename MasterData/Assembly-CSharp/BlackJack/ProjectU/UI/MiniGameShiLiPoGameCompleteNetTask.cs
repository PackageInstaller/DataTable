using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class MiniGameShiLiPoGameCompleteNetTask : NetWorkTaskBase
{
	private Dictionary<int, int> m_enemy2CountDic;

	private long m_instanceId;

	public MiniGameShiLiPoGameCompleteNetTask(Dictionary<int, int> _1, long _1)
	{
		m_enemy2CountDic = _1;
		m_instanceId = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnShilipoGameCompleteAck += OnCompleteGameAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnShilipoGameCompleteAck -= OnCompleteGameAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendShilipoGameCompleteReq(m_enemy2CountDic, m_instanceId);
	}

	protected void OnCompleteGameAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
