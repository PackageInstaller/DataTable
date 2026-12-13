using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class TearlessGateGameStartNetTask : NetWorkTaskBase
{
	protected int m_confId;

	private List<int> m_fabaoLst = new List<int>();

	public new List<TearlessGateResultInfo> m_result = new List<TearlessGateResultInfo>();

	public List<TearlessGateResultInfo> ResultInfos => m_result;

	public TearlessGateGameStartNetTask(int _1, List<int> _1)
	{
		m_confId = _1;
		m_fabaoLst = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnTearlessGateGameStartAck += OnTearlessGateGameStartAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnTearlessGateGameStartAck -= OnTearlessGateGameStartAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendTearlessGateGameStartReq(m_confId, m_fabaoLst);
	}

	private void OnTearlessGateGameStartAck(int _1, List<TearlessGateResultInfo> _1)
	{
		Result = _1;
		m_result.Clear();
		m_result.AddRange(_1);
		OnTransactionComplete();
	}
}
