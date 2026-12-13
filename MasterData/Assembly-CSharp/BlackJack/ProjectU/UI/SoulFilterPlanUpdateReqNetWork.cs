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

	public SoulFilterPlanUpdateReqNetWork(int _1, List<int> _1, Dictionary<uint, byte> _1, string _1)
	{
		m_index = _1;
		m_nameIds = _1;
		m_filterInfos = _1;
		m_name = _1;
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

	private void OnAck(int _1, int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
