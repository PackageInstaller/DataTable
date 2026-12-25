using System.Collections.Generic;
using EZ_Pooling;
using UnityEngine;

namespace BlackJack.ProjectU.Battle;

public class BattleLineHandler : Singleton<BattleLineHandler>
{
	private GameObject m_linePrefab;

	private readonly List<BattleLineRender> m_displayLines = new List<BattleLineRender>();

	protected override void UnInit()
	{
		HideAllBattleLine();
		base.UnInit();
	}

	public void Init(GameObject p1)
	{
		m_linePrefab = p1;
	}

	public void ShowBattleLine(List<BattleLineData> p1)
	{
		HideAllBattleLine();
		foreach (BattleLineData item in p1)
		{
			BattleLineRender orAddComponent = EZ_PoolManager.Spawn(m_linePrefab.transform).gameObject.GetOrAddComponent<BattleLineRender>();
			orAddComponent.m_fromId = item.m_fromId;
			orAddComponent.m_toId = item.m_toId;
			orAddComponent.SetLinePosition(item.m_from, item.m_to, item.LineHeight);
			orAddComponent.SetLineRenderer();
			m_displayLines.Add(orAddComponent);
		}
	}

	public void HideAllBattleLine()
	{
		m_displayLines.ForEach((BattleLineRender p1) =>
		{
			EZ_PoolManager.Despawn(p1.transform);
		});
		m_displayLines.Clear();
	}

	public void UpdateLinePos(int p1, Vector3 p2)
	{
		if (m_displayLines.IsNullOrEmpty())
		{
			return;
		}
		foreach (BattleLineRender displayLine in m_displayLines)
		{
			if (displayLine.m_fromId == p1)
			{
				displayLine.SetLinePosition(p2, displayLine.m_posData.m_end, displayLine.m_posData.m_height);
				displayLine.SetLineRenderer();
			}
			else if (displayLine.m_toId == p1)
			{
				displayLine.SetLinePosition(displayLine.m_posData.m_start, p2, displayLine.m_posData.m_height);
				displayLine.SetLineRenderer();
			}
		}
	}
}
