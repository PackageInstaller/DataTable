using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.UI;
using UnityEngine;

namespace BlackJack.ProjectU.Guide;

[GuideActionAttibute(UserGuideTriggerActionType.UserGuideTriggerActionType_DragCardToGridByIndex)]
public class GuideActionDragCardToGridByIndex : GuideAction
{
	private int m_cardId;

	private int m_index;

	private Grid2D m_grid;

	private bool m_canEnd;

	private List<Vector3> m_vertexList = new List<Vector3>();

	private GameObject m_cardItem;

	private BattleSceneGridItem m_gridItem;

	private Vector3 m_preCardPos;

	private Vector3 m_gridCardPos;

	protected override List<int> CreateEnableInputList()
	{
		return new List<int> { 0 };
	}

	protected override void OnHandle()
	{
		m_canEnd = false;
		m_cardItem = null;
		m_gridItem = null;
		m_index = GetParam<int>(0);
		int param = GetParam<int>(1);
		int param2 = GetParam<int>(2);
		m_grid = new Grid2D(param, param2);
		Debug.Log($"StartGuide: DragActorToGrid {m_index}, ({param}, {param2})");
		BattleSouShenHandItemRootUI handCardItemUIByIndex = BattleCardGameHelper.GetHandCardItemUIByIndex(m_index);
		if (handCardItemUIByIndex == null)
		{
			End();
			return;
		}
		m_cardId = handCardItemUIByIndex.m_cardInstanceInfo.CardConfigId;
		m_cardItem = handCardItemUIByIndex.m_cardItemDummy.gameObject;
		m_preCardPos = m_cardItem.transform.position;
		m_gridItem = Singleton<BattleSceneGridManager>.Instance.GetGridItem(m_grid);
		if (m_gridItem == null)
		{
			Debug.LogError("新手引导： 格子不存在" + param + ", " + param2);
			End();
			return;
		}
		m_gridCardPos = m_gridItem.BattleGridDecal.Position;
		m_gridItem.BattleGridDecal.DecalMeshFilter.mesh.GetVertices(m_vertexList);
		for (int i = 0; i < m_vertexList.Count; i++)
		{
			m_vertexList.get_Item(i) += m_gridItem.BattleGridDecal.Position;
		}
		BattleCardGameHelper.SetEventOnCanDragCardOrRefinerSkill(OnDragCardEnd);
		Singleton<EventManager>.Instance._0024xob<BattleSouShenHandItemRootUI, Vector2>(EventID.SouShenBattleHandCardDragEnd, OnPlayerPlayedCard);
		Singleton<EventManager>.Instance._0024cOb(EventID.GuideDragActorToGrid, m_cardItem, m_vertexList);
	}

	private void OnPlayerPlayedCard(BattleSouShenHandItemRootUI p1, Vector2 p2)
	{
		if (p1.m_cardInstanceInfo.CardConfigId == m_cardId && m_canEnd)
		{
			End();
		}
	}

	private bool OnDragCardEnd(Grid2D p1)
	{
		m_canEnd = false;
		if (m_grid.X == p1.X && m_grid.Y == p1.Y)
		{
			m_canEnd = true;
			return true;
		}
		return false;
	}

	protected override void OnEnd()
	{
		base.OnEnd();
		BattleCardGameHelper.SetEventOnCanDragCardOrRefinerSkill(null);
		Singleton<EventManager>.Instance._0024bOb(EventID.GuideDragActorToGridEnd);
		Singleton<EventManager>.Instance._0024Zob<BattleSouShenHandItemRootUI, Vector2>(EventID.SouShenBattleHandCardDragEnd, OnPlayerPlayedCard);
	}

	protected override void OnTick(float p1)
	{
		base.OnTick(p1);
		if (m_cardItem.transform.position != m_preCardPos || m_gridCardPos != m_gridItem.BattleGridDecal.Position)
		{
			m_preCardPos = m_cardItem.transform.position;
			m_gridCardPos = m_gridItem.BattleGridDecal.Position;
			m_vertexList.Clear();
			m_gridItem.BattleGridDecal.DecalMeshFilter.mesh.GetVertices(m_vertexList);
			for (int i = 0; i < m_vertexList.Count; i++)
			{
				m_vertexList.get_Item(i) += m_gridItem.BattleGridDecal.Position;
			}
			Singleton<EventManager>.Instance._0024cOb(EventID.GuideDragActorToGrid, m_cardItem, m_vertexList);
		}
	}
}
