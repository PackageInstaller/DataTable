using System;
using GameStart.WithoutGameplay;
using Lens.Framework.Core;
using Lens.Framework.Managers;
using UnityEngine;
using YooAsset;

namespace Lens.Gameplay.Managers.WorldScene;

public class WorldSceneTest : MonoBehaviour
{
	public string m_sceneName;

	public string platformName = "Standalone";

	public bool visualizeFaCustumCulling = true;

	public bool isSettingsActive = true;

	public bool isVisible = true;

	public Transform transmit;

	public Action<float> loadingProgress;

	private bool m_isSettingsActive = true;

	private bool m_isVisible = true;

	private Transform m_transmit;

	private CameraManager m_cameraManager;

	private bool isLoadingEnd = true;

	public string sceneName
	{
		get
		{
			return m_sceneName;
		}
		set
		{
			if (m_sceneName != value)
			{
				m_sceneName = value;
				if (m_sceneName != null && WorldSceneManager.currrentSceneName != m_sceneName)
				{
					ChangeScene(m_sceneName);
				}
			}
		}
	}

	private void Callback(AssetHandle obj)
	{
		if (obj.Status == EOperationStatus.Succeed && sceneName != null)
		{
			Init();
		}
	}

	private void Init()
	{
		m_cameraManager = Camera.main.gameObject.GetComponent<CameraManager>();
		if (m_cameraManager == null)
		{
			m_cameraManager = Camera.main.gameObject.AddComponent<CameraManager>();
			m_cameraManager.Initialize();
			m_cameraManager.InitCameraConfig();
			CameraManager.GetMainCameraBrain().enabled = false;
		}
		Camera.main.gameObject.AddComponent<ColliderProbe>().length = 5f;
		if (m_transmit == null)
		{
			m_transmit = m_cameraManager.transform;
			transmit = m_transmit;
		}
		isLoadingEnd = false;
		WorldSceneManager.Enable();
		WorldSceneManager.RegisterSceneSetLayerEvent(SetLayerEvent);
	}

	private void SetLayerEvent(int layer)
	{
	}

	private void OnEnable()
	{
		m_transmit = transmit;
		Init();
	}

	private void OnDestroy()
	{
		m_cameraManager?.Dispose();
	}

	public void ChangeScene(string name)
	{
		isLoadingEnd = false;
		Singleton<WorldSceneManager>.Instance.PrepareFlow(TransitionType.ChangeScene, GameStartWithoutGameplay.mainCamera.transform, ProgressCall);
		Singleton<WorldSceneManager>.Instance.StartFlow(TransitionType.ChangeScene, name);
		void ProgressCall(float progress)
		{
			if (loadingProgress != null)
			{
				loadingProgress(progress);
			}
			if (progress >= 1f)
			{
				WorldSceneManager.SetLoadReady();
				ColliderProbe[] array = UnityEngine.Object.FindObjectsOfType<ColliderProbe>();
				for (int i = 0; i < array.Length; i++)
				{
					array[i].OnEnable();
				}
				isLoadingEnd = true;
			}
		}
	}

	private void Update()
	{
		if (isSettingsActive != m_isSettingsActive && isLoadingEnd)
		{
			m_isSettingsActive = isSettingsActive;
			WorldSceneManager.SetSettingsActive(m_isSettingsActive);
			if (!isSettingsActive)
			{
				WorldSceneManager.UnRegisterSceneSetLayerEvent(SetLayerEvent);
			}
		}
		if (isVisible != m_isVisible && isLoadingEnd)
		{
			m_isVisible = isVisible;
			if (!m_isVisible)
			{
				WorldSceneManager.Hide();
			}
			else
			{
				WorldSceneManager.Show();
			}
		}
		if (transmit != m_transmit && isLoadingEnd)
		{
			m_transmit = transmit;
			Singleton<WorldSceneManager>.Instance.PrepareFlow(TransitionType.SameSceneTeleport, m_transmit, ProgressCall);
			Singleton<WorldSceneManager>.Instance.StartFlow(TransitionType.SameSceneTeleport, null);
		}
	}

	private void ProgressCall(float progress)
	{
		if (loadingProgress != null)
		{
			loadingProgress(progress);
		}
		_ = 1f;
	}

	private void OnDisable()
	{
		WorldSceneManager.Disable();
	}

	private void LateUpdate()
	{
	}

	protected void OnFixedUpdate()
	{
	}
}
