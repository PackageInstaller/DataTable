using System;
using System.Collections.Generic;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Protocol;

namespace ProjectU.LogicComp.Comp.Client;

public class GlobalEventOfChasm : GlobalEventOfChasmBaseBase, IGlobalEventOfChasm, IGlobalEventOfChasmBase
{
	private Queue<ChasmSubmitInfo> m_submitCaches = new Queue<ChasmSubmitInfo>();

	public void UpdateGlobalEventOfChasm(ProChasmInfo p1)
	{
		m_currentPoint = p1.CurrentPoint;
		m_chasmId = p1.ChasmId;
		m_nodes.Clear();
		foreach (ProChasmNodeInfo node in p1.Nodes)
		{
			IChasmNodeBase item = _0024Jhb(p3: new DateTime(node.CompletedTime), p1: node.NodeId, p2: node.IsCompleted, p4: node.BossKillerUserId);
			m_nodes.Add(item);
		}
		m_startTime = new DateTime(p1.StartTime);
		m_endTime = new DateTime(p1.EndTime);
	}

	public IEnumerable<ChasmSubmitInfo> GetChasmSubmitItemInfos()
	{
		return m_submitCaches;
	}

	public void AddChasmSubmitItemInfo(ChasmSubmitInfo p1)
	{
		m_submitCaches.Enqueue(p1);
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
		return m_currentPoint >= _0024DId().ShowDoublePoint;
	}
}
