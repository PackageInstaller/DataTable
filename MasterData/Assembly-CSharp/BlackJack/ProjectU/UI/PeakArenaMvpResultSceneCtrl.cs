using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class PeakArenaMvpResultSceneCtrl : PeakArenaResultSceneCtrlBase
{
	private PeakArenaResultRoleCtrl m_roleCtrl;

	protected override void OnInit(BattleResultDataCollection _1)
	{
		base.OnInit(_1);
		m_mvpCampRoot.SetActiveSafely(_1: true);
		m_mvpCameraRoot.SetActiveSafely(_1: true);
		m_teamCampRoot.SetActiveSafely(_1: false);
		m_teamCameraRoot.SetActiveSafely(_1: false);
		PeakArenaResultRoleCtrl orCreateMvpRoleCtrl = GetOrCreateMvpRoleCtrl();
		if (!(orCreateMvpRoleCtrl == null))
		{
			PeakArenaMvpInfo peakArenaMvpInfo = _1.peakArenaResultFeatureData.peakArenaMvpInfo;
			orCreateMvpRoleCtrl.UpdateRole(peakArenaMvpInfo.MvpCharId, peakArenaMvpInfo.MvpSkinId, _1: true);
		}
	}

	protected override void OnClearScene()
	{
		base.OnClearScene();
		if (m_roleCtrl != null)
		{
			m_roleCtrl.ClearRole();
			m_roleCtrl = null;
		}
	}

	protected override GameObject GetActiveCameraRoot()
	{
		return m_mvpCameraRoot;
	}

	protected override void OnPostUpdateView()
	{
		m_roleCtrl?.PlayAnimation();
		base.OnPostUpdateView();
	}

	private PeakArenaResultRoleCtrl GetOrCreateMvpRoleCtrl()
	{
		if (m_roleCtrl != null)
		{
			return m_roleCtrl;
		}
		if (m_mvpCampRoot == null)
		{
			return null;
		}
		GameObject gameObject = ((m_mvpCampRoot.transform.childCount > 0) ? m_mvpCampRoot.transform.GetChild(0).gameObject : m_mvpCampRoot);
		m_roleCtrl = gameObject.GetOrAddComponent<PeakArenaResultRoleCtrl>();
		return m_roleCtrl;
	}
}
