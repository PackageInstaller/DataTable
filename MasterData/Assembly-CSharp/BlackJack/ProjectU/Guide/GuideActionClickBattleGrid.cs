using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using UnityEngine;

namespace BlackJack.ProjectU.Guide;

[GuideActionAttibute(UserGuideTriggerActionType.UserGuideTriggerActionType_ClickBattleGrid)]
public class GuideActionClickBattleGrid : GuideActionClickBase
{
	private List<Vector3> m_vertexList = new List<Vector3>();

	private Grid2D m_clickGrid;

	private bool m_showMask;

	private bool m_isCameraStarted;

	public override void OnRelease()
	{
		base.OnRelease();
		m_showMask = false;
		m_isCameraStarted = false;
	}

	protected override void RegisterListener()
	{
		base.RegisterListener();
		Singleton<EventManager>.Instance._0024MNb(EventID.GuideCenterBtnClicked, OnBtnClicked);
	}

	protected override void UnRegisterListener()
	{
		base.UnRegisterListener();
		Singleton<EventManager>.Instance._0024pNb(EventID.GuideCenterBtnClicked, OnBtnClicked);
	}

	private void OnBtnClicked()
	{
		Singleton<EventManager>.Instance._0024RNb(EventID.GuideTouchMaskHide);
		End();
		Singleton<BattleModeHandler>.Instance.OnGridClick(m_clickGrid);
	}

	protected override void OnTickAction(float _1)
	{
		int param = GetParam<int>(0);
		int param2 = GetParam<int>(1);
		int param3 = GetParam<int>(2);
		m_clickGrid = new Grid2D(param, param2);
		BattleSceneGridItem gridItem = Singleton<BattleSceneGridManager>.Instance.GetGridItem(m_clickGrid);
		if (gridItem == null)
		{
			End();
			return;
		}
		gridItem.BattleGridDecal.DecalMeshFilter.mesh.GetVertices(m_vertexList);
		for (int i = 0; i < m_vertexList.Count; i++)
		{
			m_vertexList.get_Item(i) += gridItem.BattleGridDecal.Position;
		}
		if (param3 != 0)
		{
			if (!m_isCameraStarted)
			{
				m_isCameraStarted = true;
				MonoSingleton<BattleSceneCameraManager>.Instance.SetCameraLookAtPos(new Grid2D(param, param2), param3 == 1, _1: false, () =>
				{
					StartTimer(0f, StartShowMask);
				});
			}
		}
		else
		{
			StartShowMask();
		}
		if (m_showMask)
		{
			HandleCommonParamsFrom(3);
			Singleton<EventManager>.Instance._0024sNb(EventID.GuideTouchMaskShowByVertexList, m_vertexList);
		}
	}

	private void StartShowMask()
	{
		m_showMask = true;
	}
}
