using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class ItemLockNetTask : NetWorkTaskBase
{
	private List<long> m_instanceId = new List<long>();

	private bool m_isLock;

	public ItemLockNetTask(long p1, bool p2)
	{
		m_instanceId.Clear();
		m_instanceId.Add(p1);
		m_isLock = p2;
	}

	public ItemLockNetTask(List<long> p1, bool p2)
	{
		m_instanceId.Clear();
		m_instanceId.AddRange(p1);
		m_isLock = p2;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnLockItemAck += OnItemUserAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnLockItemAck -= OnItemUserAck;
		}
	}

	protected void OnItemUserAck(int p1, IEnumerable<long> p2)
	{
		Result = p1;
		m_instanceId = p2.ToList();
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendLockItem(m_instanceId, m_isLock);
	}
}
