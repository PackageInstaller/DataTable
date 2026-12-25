using System;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Utility;
using Cinemachine;
using UnityEngine;

namespace BlackJack.ProjectU.WorldMap;

public class WorldMapCameraManager : MonoSingleton<WorldMapCameraManager>
{
	private WorldMapCamera m_worldMapMapCamera;

	private Camera m_mainCamera;

	private bool m_isInit;

	public GameObject m_root;

	public Transform m_baseCameraRoot;

	public GameObject m_mapSceneRoot;

	public BattleSceneOverlay m_sceneOverlay;

	public WorldMapCamera WorldMapCamera => m_worldMapMapCamera;

	public Camera OrgMainCamera => m_mainCamera;

	public bool IsInit => m_isInit;

	public bool Initialize(GameObject p1, ConfigDataWorldMapInfo p2 = null, GameObject p3 = null)
	{
		if (p1 == null)
		{
			return false;
		}
		m_root = p1;
		m_baseCameraRoot = m_root.FindChild("BaseCameraRoot").transform;
		m_mapSceneRoot = p3;
		m_worldMapMapCamera = new WorldMapCamera(m_baseCameraRoot.gameObject);
		m_worldMapMapCamera.Initialize(p2);
		m_worldMapMapCamera.Enable();
		m_mainCamera = GetMainCamera();
		if (m_mainCamera != null)
		{
			m_sceneOverlay = m_mainCamera.gameObject.GetOrAddComponent<BattleSceneOverlay>();
			m_mainCamera.GetComponent<CinemachineBrain>().m_UpdateMethod = CinemachineBrain.UpdateMethod.LateUpdate;
		}
		m_isInit = true;
		return m_isInit;
	}

	public void UnInitialize()
	{
		if (m_isInit)
		{
			m_isInit = false;
			m_root = null;
			m_worldMapMapCamera.UnInitialize();
		}
	}

	public void Update()
	{
		if (m_isInit)
		{
			Input.GetKeyDown(KeyCode.F);
			if (Input.GetKeyDown(KeyCode.Q))
			{
				SetFollowActor(null);
			}
			m_worldMapMapCamera.Tick(Time.deltaTime);
			if (m_baseCameraRoot != null && m_mainCamera != null)
			{
				AudioPlayUtility.Set3DListener(m_baseCameraRoot.position, m_mainCamera.transform.rotation);
			}
		}
	}

	public void LockCamera(bool p1)
	{
		m_worldMapMapCamera.ProcessLock4TouchMove(TouchLockType.Worldmap, p1);
	}

	public Camera GetMainCamera()
	{
		if ((bool)m_mapSceneRoot)
		{
			return m_mapSceneRoot.GetComponentInChildren<Camera>(includeInactive: true);
		}
		return null;
	}

	public void SetCameraLookAtPos(Vector3 p1, Action p2 = null, bool p3 = false)
	{
		m_worldMapMapCamera.SetCameraPosition(p1, 0f, p3, p2);
	}

	public void SetFollowActor(Transform p1)
	{
		if (WorldMapCamera != null)
		{
			WorldMapCamera.SetFollowActorMode(p1, (p1 != null) ? CameraFollowMode.Follow : CameraFollowMode.Default);
		}
	}

	public float GetCameraDis(Vector3 p1)
	{
		if (WorldMapCamera != null)
		{
			return WorldMapCamera.GetCameraDis(p1);
		}
		return 0f;
	}

	public float GetCurrentZoomValue()
	{
		if (WorldMapCamera != null)
		{
			return WorldMapCamera.GetCurrentZoomValue();
		}
		return 0f;
	}

	public float GetDefaultZoomValue()
	{
		if (WorldMapCamera != null)
		{
			return WorldMapCamera.GetDefaultZoomValue();
		}
		return 0f;
	}

	public float GetMinZoomValue()
	{
		if (WorldMapCamera != null)
		{
			return WorldMapCamera.GetMinZoomValue();
		}
		return 0f;
	}

	public void RefreshDefaultValue()
	{
		m_worldMapMapCamera.InitializeDefaultValue();
	}
}
