using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;
using Sirenix.Utilities;

namespace BlackJack.ProjectU.UI;

public class ItemLabelNetTask : NetWorkTaskBase
{
	private HashSet<long> m_instanceId = new HashSet<long>();

	public int m_label;

	public ItemLabelNetTask(long _1, int _1)
	{
		m_instanceId.Clear();
		m_instanceId.Add(_1);
		m_label = _1;
	}

	public ItemLabelNetTask(List<long> _1, int _1)
	{
		m_instanceId.Clear();
		m_instanceId.AddRange(_1);
		m_label = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnSoulLabelAck += OnSoulLabelAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnSoulLabelAck -= OnSoulLabelAck;
		}
	}

	protected void OnSoulLabelAck(int _1, int _1, IEnumerable<long> _1)
	{
		Result = _1;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendSoulLabelReq(m_label, m_instanceId);
	}
}
