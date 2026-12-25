using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using UnityEngine;

namespace BlackJack.ProjectU.Guide;

[GuideActionAttibute(UserGuideTriggerActionType.UserGuideTriggerActionType_ShowHintByGrid)]
public class GuideActionShowHintByGrid : GuideAction
{
	private List<Vector3> m_vertexList = new List<Vector3>();

	protected override void OnHandle()
	{
		int param = GetParam<int>(0);
		int param2 = GetParam<int>(1);
		int param3 = GetParam<int>(2);
		Debug.Log($"StartGuide: ShowHintByGrid {param}, ({param2}, {param3})");
		BattleSceneGridItem gridItem = Singleton<BattleSceneGridManager>.Instance.GetGridItem(new Grid2D(param2, param3));
		if (gridItem == null)
		{
			Debug.LogError("新手引导： 格子不存在" + param2 + ", " + param3);
			End();
			return;
		}
		gridItem.BattleGridDecal.DecalMeshFilter.mesh.GetVertices(m_vertexList);
		for (int i = 0; i < m_vertexList.Count; i++)
		{
			m_vertexList.get_Item(i) += gridItem.BattleGridDecal.Position;
		}
		Singleton<EventManager>.Instance._0024cOb(EventID.GuideHintShowByGrid, param, m_vertexList);
		End();
	}
}
