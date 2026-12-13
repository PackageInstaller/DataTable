using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

internal class SouShenCardGroupAddCharReqNetWork : NetWorkTaskBase
{
	private int m_groupId;

	private int m_cardId;

	private List<int> m_localActiveIds = new List<int>();

	private List<int> m_localPassiveIds = new List<int>();

	private List<int> m_serverActiveIds;

	private List<int> m_serverPassiveIds;

	public SouShenCardGroupAddCharReqNetWork(int _1, int _1, List<int> _1, List<int> _1)
	{
		m_groupId = _1;
		m_cardId = _1;
		m_localActiveIds.AddRange(_1);
		m_localPassiveIds.AddRange(_1);
	}

	protected override bool StartNetWorking()
	{
		bool flag = base.StartNetWorking();
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext))
		{
			return flag;
		}
		return flag & projectUPlayerContext.SendSouShenCardGroupAddCharReq(m_groupId, m_cardId, m_localActiveIds, m_localPassiveIds);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventSouShenCardGroupAddCharAck += OnAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventSouShenCardGroupAddCharAck -= OnAck;
		}
	}

	private void OnAck(int _1, List<int> _1, List<int> _1)
	{
		Result = _1;
		m_serverActiveIds = _1;
		m_serverPassiveIds = _1;
		OnTransactionComplete();
	}

	public bool IsEquipAllSkills()
	{
		int num = ((m_localActiveIds != null) ? m_localActiveIds.Count : 0);
		int num2 = ((m_serverActiveIds != null) ? m_serverActiveIds.Count : 0);
		int num3 = ((m_localPassiveIds != null) ? m_localPassiveIds.Count : 0);
		int num4 = ((m_serverPassiveIds != null) ? m_serverPassiveIds.Count : 0);
		if (num != num2 || num3 != num4)
		{
			return false;
		}
		for (int i = 0; i < num2; i++)
		{
			if (!m_localActiveIds.Contains(m_serverActiveIds.get_Item(i)))
			{
				return false;
			}
		}
		for (int j = 0; j < num4; j++)
		{
			if (!m_localPassiveIds.Contains(m_serverPassiveIds.get_Item(j)))
			{
				return false;
			}
		}
		return true;
	}
}
