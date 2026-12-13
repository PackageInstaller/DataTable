using System.Collections.Generic;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class PeakArenaTeamShowSceneCtrl : PeakArenaResultSceneCtrlBase
{
	private readonly List<PeakArenaResultRoleCtrl> m_roleCtrls = new List<PeakArenaResultRoleCtrl>();

	private Camera m_sceneCamera;

	protected override void OnInit(BattleResultDataCollection _1)
	{
		base.OnInit(_1);
		m_mvpCampRoot.SetActiveSafely(_1: false);
		m_mvpCameraRoot.SetActiveSafely(_1: false);
		m_teamCampRoot.SetActiveSafely(_1: true);
		m_teamCameraRoot.SetActiveSafely(_1: true);
		EnsureRoleCtrls();
		if (m_roleCtrls.Count == 0)
		{
			return;
		}
		List<PeakArenaTeamCharInfo> peakArenaTeamDisplayActors = _1.peakArenaResultFeatureData.peakArenaTeamDisplayActors;
		for (int i = 0; i < m_roleCtrls.Count; i++)
		{
			int num = 0;
			int num2 = 0;
			if (i < peakArenaTeamDisplayActors.Count)
			{
				num = peakArenaTeamDisplayActors.get_Item(i).CharId;
				num2 = peakArenaTeamDisplayActors.get_Item(i).SkinId;
			}
			PeakArenaResultSlotSetting component = m_roleCtrls.get_Item(i).GetComponent<PeakArenaResultSlotSetting>();
			bool flag = !(component != null) || !component.Animation.Contains("Sit");
			m_roleCtrls.get_Item(i).UpdateRole(num, num2, flag);
		}
	}

	protected override void OnClearScene()
	{
		base.OnClearScene();
		for (int i = 0; i < m_roleCtrls.Count; i++)
		{
			if (m_roleCtrls.get_Item(i) != null)
			{
				m_roleCtrls.get_Item(i).ClearRole();
			}
		}
		m_roleCtrls.Clear();
		m_sceneCamera = null;
	}

	private void EnsureRoleCtrls()
	{
		if (m_roleCtrls.Count <= 0 && !(m_teamCampRoot == null))
		{
			for (int i = 0; i < m_teamCampRoot.transform.childCount; i++)
			{
				GameObject gameObject = m_teamCampRoot.transform.GetChild(i).gameObject;
				m_roleCtrls.Add(gameObject.GetOrAddComponent<PeakArenaResultRoleCtrl>());
			}
		}
	}

	public List<Transform> GetHubTransforms()
	{
		List<Transform> list = new List<Transform>();
		int count = m_roleCtrls.Count;
		for (int i = 0; i < count; i++)
		{
			list.Add(m_roleCtrls.get_Item(i).GetHubTransform());
		}
		return list;
	}

	public Camera GetSceneCamera()
	{
		if (m_sceneCamera == null && m_teamCameraRoot != null)
		{
			m_sceneCamera = m_teamCameraRoot.GetComponentInChildren<Camera>();
		}
		return m_sceneCamera;
	}

	protected override GameObject GetActiveCameraRoot()
	{
		return m_teamCameraRoot;
	}
}
