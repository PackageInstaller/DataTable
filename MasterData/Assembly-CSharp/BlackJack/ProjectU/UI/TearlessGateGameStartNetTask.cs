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

	public TearlessGateGameStartNetTask(int p1, List<int> p2)
	{
		m_confId = p1;
		m_fabaoLst = p2;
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

	private void OnTearlessGateGameStartAck(int p1, List<TearlessGateResultInfo> p2)
	{
		Result = p1;
		m_result.Clear();
		m_result.AddRange(p2);
		OnTransactionComplete();
	}
}
