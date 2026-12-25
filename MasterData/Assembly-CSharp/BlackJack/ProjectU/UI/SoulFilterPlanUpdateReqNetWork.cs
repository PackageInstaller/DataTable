using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

internal class SoulFilterPlanUpdateReqNetWork : NetWorkTaskBase
{
	private int m_index;

	private List<int> m_nameIds;

	private Dictionary<uint, byte> m_filterInfos;

	private string m_name;

	public SoulFilterPlanUpdateReqNetWork(int p1, List<int> p2, Dictionary<uint, byte> p3, string p4)
	{
		m_index = p1;
		m_nameIds = p2;
		m_filterInfos = p3;
		m_name = p4;
	}

	protected override bool StartNetWorking()
	{
		bool flag = base.StartNetWorking();
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext))
		{
			return flag;
		}
		return flag & projectUPlayerContext.SendSoulFilterPlanUpdateReq(m_index, new SoulFilterPlanInfo
		{
			FilterInfos = m_filterInfos,
			Name = m_name,
			NameIds = m_nameIds
		});
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnSoulFilterPlanUpdateAck += OnAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnSoulFilterPlanUpdateAck -= OnAck;
		}
	}

	private void OnAck(int p1, int p2)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
