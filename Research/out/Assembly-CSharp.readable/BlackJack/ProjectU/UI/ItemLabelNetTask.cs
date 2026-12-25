using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;
using Sirenix.Utilities;

namespace BlackJack.ProjectU.UI;

public class ItemLabelNetTask : NetWorkTaskBase
{
	private HashSet<long> m_instanceId = new HashSet<long>();

	public int m_label;

	public ItemLabelNetTask(long p1, int p2)
	{
		m_instanceId.Clear();
		m_instanceId.Add(p1);
		m_label = p2;
	}

	public ItemLabelNetTask(List<long> p1, int p2)
	{
		m_instanceId.Clear();
		m_instanceId.AddRange(p1);
		m_label = p2;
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

	protected void OnSoulLabelAck(int p1, int p2, IEnumerable<long> p3)
	{
		Result = p1;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendSoulLabelReq(m_label, m_instanceId);
	}
}
