using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.UI;
using UnityEngine;

namespace BlackJack.ProjectU.Guide;

[GuideActionAttibute(UserGuideTriggerActionType.UserGuideTriggerActionType_DragActorToGrid)]
public class GuideActionDragActorToGrid : GuideAction
{
	private int m_charId;

	private Grid2D m_grid;

	private List<Vector3> m_vertexList = new List<Vector3>();

	protected override List<int> CreateEnableInputList()
	{
		return new List<int> { 0 };
	}

	protected override void OnHandle()
	{
		m_charId = GetParam<int>(0);
		int param = GetParam<int>(1);
		int param2 = GetParam<int>(2);
		m_grid = new Grid2D(param, param2);
		Debug.Log($"StartGuide: DragActorToGrid {m_charId}, ({param}, {param2})");
		GameObject heroItemObject = BattleFormationUITask.GetHeroItemObject(m_charId);
		if (heroItemObject == null)
		{
			End();
			return;
		}
		BattleSceneGridItem gridItem = Singleton<BattleSceneGridManager>.Instance.GetGridItem(m_grid);
		if (gridItem == null)
		{
			Debug.LogError("新手引导： 格子不存在" + param + ", " + param2);
			End();
			return;
		}
		gridItem.BattleGridDecal.DecalMeshFilter.mesh.GetVertices(m_vertexList);
		for (int i = 0; i < m_vertexList.Count; i++)
		{
			m_vertexList.get_Item(i) += gridItem.BattleGridDecal.Position;
		}
		Singleton<EventManager>.Instance._0024Wob<BattleActorInfo>(EventID.Formation_SceneActorAdd, OnSceneActorSetUp);
		Singleton<EventManager>.Instance._0024cOb(EventID.GuideDragActorToGrid, heroItemObject, m_vertexList);
	}

	private void OnSceneActorSetUp(BattleActorInfo p1)
	{
		if (p1.CharacterId == m_charId)
		{
			End();
		}
	}

	protected override void OnEnd()
	{
		base.OnEnd();
		Singleton<EventManager>.Instance._0024bOb(EventID.GuideDragActorToGridEnd);
		Singleton<EventManager>.Instance._0024zob<BattleActorInfo>(EventID.Formation_SceneActorAdd, OnSceneActorSetUp);
	}
}
