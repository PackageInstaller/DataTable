using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Battle;
using Cinemachine;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public abstract class PeakArenaResultSceneCtrlBase : UIControllerBase
{
	protected new bool m_inited;

	protected BattleResultDataCollection m_collection;

	protected List<GameObject> m_sceneRootObjs;

	private const string MvpCameraRootName = "CampMapCinemachineCamera_1";

	private const string TeamCameraRootName = "CampMapCinemachineCamera_5";

	private const string MvpCampConfigName = "CampConfig_1";

	private const string TeamCampConfigName = "CampConfig_5";

	protected GameObject m_mvpCameraRoot;

	protected GameObject m_mvpCampRoot;

	protected GameObject m_teamCameraRoot;

	protected GameObject m_teamCampRoot;

	private CinemachineTrackedDolly m_trackDolly;

	private float m_trackStartPos;

	private float m_trackEndPos;

	private float m_trackCurrentTime;

	private float m_trackTotalTime;

	private float m_originalXDamping;

	private float m_originalYDamping;

	private float m_originalZDamping;

	private bool m_isTracking;

	private Action m_onTrackEnd;

	public void Init(List<GameObject> p1, BattleResultDataCollection p2)
	{
		m_sceneRootObjs = p1;
		m_inited = m_sceneRootObjs != null && m_sceneRootObjs.Count > 0;
		if (m_inited)
		{
			m_mvpCameraRoot = FindSceneNodeByName("CampMapCinemachineCamera_1");
			m_mvpCampRoot = FindSceneNodeByName("CampConfig_1");
			m_teamCameraRoot = FindSceneNodeByName("CampMapCinemachineCamera_5");
			m_teamCampRoot = FindSceneNodeByName("CampConfig_5");
			OnInit(p2);
		}
	}

	protected virtual void OnInit(BattleResultDataCollection p1)
	{
	}

	public void UpdateView(BattleResultDataCollection p1)
	{
		if (m_inited && p1 != null)
		{
			m_collection = p1;
		}
	}

	public void PostUpdateView()
	{
		OnPostUpdateView();
	}

	protected virtual void OnPostUpdateView()
	{
	}

	public void Tick()
	{
		if (m_inited)
		{
			UpdateCameraTrack(Time.deltaTime);
		}
	}

	public void ClearScene()
	{
		OnClearScene();
		StopCameraTrack();
		m_collection = null;
		m_inited = false;
		m_sceneRootObjs = null;
		m_mvpCameraRoot = null;
		m_mvpCampRoot = null;
		m_teamCameraRoot = null;
		m_teamCampRoot = null;
	}

	protected virtual void OnClearScene()
	{
	}

	public void StartCameraTrack(Action p1)
	{
		GameObject activeCameraRoot = GetActiveCameraRoot();
		if (activeCameraRoot == null)
		{
			p1?.Invoke();
			return;
		}
		CinemachineTrackedDolly cinemachineTrackedDolly = activeCameraRoot.GetComponentInChildren<CinemachineVirtualCamera>()?.GetCinemachineComponent<CinemachineTrackedDolly>();
		if (cinemachineTrackedDolly == null || cinemachineTrackedDolly.m_Path == null)
		{
			p1?.Invoke();
			return;
		}
		m_trackDolly = cinemachineTrackedDolly;
		m_originalXDamping = cinemachineTrackedDolly.m_XDamping;
		m_originalYDamping = cinemachineTrackedDolly.m_YDamping;
		m_originalZDamping = cinemachineTrackedDolly.m_ZDamping;
		cinemachineTrackedDolly.m_XDamping = 0f;
		cinemachineTrackedDolly.m_YDamping = 0f;
		cinemachineTrackedDolly.m_ZDamping = 0f;
		CampCameraSetting component = activeCameraRoot.GetComponent<CampCameraSetting>();
		float num = ((component != null) ? component.m_defaultZoomPercent : 0.32f);
		m_trackStartPos = cinemachineTrackedDolly.m_Path.MinPos;
		m_trackEndPos = cinemachineTrackedDolly.m_Path.MinPos + (cinemachineTrackedDolly.m_Path.MaxPos - cinemachineTrackedDolly.m_Path.MinPos) * num;
		m_trackCurrentTime = 0f;
		m_trackTotalTime = ((component != null) ? component.m_smoothZoomTotalTime : 2f);
		m_onTrackEnd = p1;
		m_isTracking = true;
		cinemachineTrackedDolly.m_PathPosition = m_trackStartPos;
	}

	private void UpdateCameraTrack(float p1)
	{
		if (m_isTracking)
		{
			m_trackCurrentTime += p1;
			float num = Mathf.Clamp01(m_trackCurrentTime / m_trackTotalTime);
			m_trackDolly.m_PathPosition = Mathf.LerpUnclamped(m_trackStartPos, m_trackEndPos, Easing.Sinusoidal.InOut(num));
			if (num >= 1f)
			{
				m_onTrackEnd?.Invoke();
				StopCameraTrack();
			}
		}
	}

	private void StopCameraTrack()
	{
		if (m_trackDolly != null)
		{
			m_trackDolly.m_XDamping = m_originalXDamping;
			m_trackDolly.m_YDamping = m_originalYDamping;
			m_trackDolly.m_ZDamping = m_originalZDamping;
		}
		m_isTracking = false;
		m_trackDolly = null;
		m_onTrackEnd = null;
	}

	protected abstract GameObject GetActiveCameraRoot();

	private GameObject FindSceneNodeByName(string p1)
	{
		if (string.IsNullOrEmpty(p1) || m_sceneRootObjs == null)
		{
			return null;
		}
		foreach (GameObject sceneRootObj in m_sceneRootObjs)
		{
			if (!(sceneRootObj == null) && sceneRootObj.name == p1)
			{
				return sceneRootObj;
			}
		}
		return null;
	}
}
