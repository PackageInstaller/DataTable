using System;
using System.Collections.Generic;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Protocol;

namespace ProjectU.LogicComp.Comp.Client;

public class GlobalEventOfChasm : GlobalEventOfChasmBaseBase, IGlobalEventOfChasm, IGlobalEventOfChasmBase
{
	private Queue<ChasmSubmitInfo> m_submitCaches = new Queue<ChasmSubmitInfo>();

	public void UpdateGlobalEventOfChasm(ProChasmInfo _1)
	{
		m_currentPoint = _1.CurrentPoint;
		m_chasmId = _1.ChasmId;
		m_nodes.Clear();
		foreach (ProChasmNodeInfo node in _1.Nodes)
		{
			DateTime dateTime = new DateTime(node.CompletedTime);
			IChasmNodeBase item = _0024DGb(node.NodeId, node.IsCompleted, dateTime, node.BossKillerUserId);
			m_nodes.Add(item);
		}
		m_startTime = new DateTime(_1.StartTime);
		m_endTime = new DateTime(_1.EndTime);
	}

	public IEnumerable<ChasmSubmitInfo> GetChasmSubmitItemInfos()
	{
		return m_submitCaches;
	}

	public void AddChasmSubmitItemInfo(ChasmSubmitInfo _1)
	{
		m_submitCaches.Enqueue(_1);
		if (m_submitCaches.Count >= 100)
		{
			m_submitCaches.Dequeue();
		}
	}

	public void ClearChasmSubmitItemInfos()
	{
		m_submitCaches.Clear();
	}

	public bool IsShowDoubleSubmitPoint()
	{
		return m_currentPoint >= _0024BHd().ShowDoublePoint;
	}
}
