using System;
using System.Collections;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using BlackJack.Utils;
using Cinemachine;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BlackJack.ProjectU.UI;

public class ManualSimpleSceneTask : Task
{
	protected enum ENManualSimpleSceneTaskState
	{
		None,
		LoadingScene,
		Errored,
		ActiveEnd
	}

	protected ENManualSimpleSceneTaskState m_loadState;

	protected string m_scenePath;

	protected UnitySceneLayer m_sceneLayer;

	protected List<UIControllerBase> m_controllers = new List<UIControllerBase>();

	protected TinyCorutineHelper m_corutineHelper = new TinyCorutineHelper();

	protected Action<bool> m_sceneCb;

	public ManualSimpleSceneTask(string p1, string p2)
		: base(p1)
	{
		m_scenePath = p2;
		m_loadState = ENManualSimpleSceneTaskState.None;
	}

	protected override void OnStop()
	{
		m_sceneCb = null;
		foreach (UIControllerBase controller in m_controllers)
		{
			if (null != controller)
			{
				controller.Clear();
			}
		}
		m_controllers.Clear();
		if (null != m_sceneLayer)
		{
			BlackJack.BJFramework.Runtime.Scene.SceneManager.Instance.FreeLayer(m_sceneLayer);
		}
		m_sceneLayer = null;
		base.OnStop();
	}

	protected override void OnPause()
	{
		if (null != m_sceneLayer)
		{
			BlackJack.BJFramework.Runtime.Scene.SceneManager.Instance.PopLayer(m_sceneLayer);
		}
		base.OnPause();
	}

	protected override bool OnResume(object p1 = null, Action<bool> p2 = null)
	{
		if (null != m_sceneLayer)
		{
			BlackJack.BJFramework.Runtime.Scene.SceneManager.Instance.PushLayer(m_sceneLayer);
		}
		return base.OnResume(p1, p2);
	}

	public static ManualSimpleSceneTask GetTask(string p1)
	{
		return TaskManager.Instance.FindTaskByName<ManualSimpleSceneTask>(p1);
	}

	public static void StopTask(string p1)
	{
		GetTask(p1)?.Stop();
	}

	public static void PauseTask(string p1)
	{
		GetTask(p1)?.Pause();
	}

	public static void UpdateTask(string p1, string p2 = "", Action<bool> p3 = null)
	{
		ManualSimpleSceneTask manualSimpleSceneTask = GetTask(p1);
		if (manualSimpleSceneTask == null)
		{
			manualSimpleSceneTask = new ManualSimpleSceneTask(p1, p2);
			manualSimpleSceneTask.Start();
		}
		manualSimpleSceneTask.ActiveScene(p3);
	}

	public void SetCameraToSameHorizontal(float p1, float p2, float p3 = 1920f, float p4 = 1080f)
	{
		if (null == m_sceneLayer)
		{
			return;
		}
		_ = m_sceneLayer.Scene;
		if (null == m_sceneLayer.LayerCamera)
		{
			return;
		}
		Camera layerCamera = m_sceneLayer.LayerCamera;
		if (layerCamera.orthographic)
		{
			return;
		}
		float num = p3 / p4;
		float num2 = p1 * ((float)Math.PI / 180f);
		float num3 = 2f * Mathf.Atan(Mathf.Tan(num2 / 2f) * num);
		float num4 = (float)Screen.width / (float)Screen.height;
		float num5 = Mathf.Tan(num3 / 2f);
		float b = 2f * Mathf.Atan(num5 / num4) * 57.29578f;
		List<CinemachineVirtualCamera> list = new List<CinemachineVirtualCamera>();
		foreach (GameObject unitySceneRootObj in m_sceneLayer.UnitySceneRootObjs)
		{
			CinemachineVirtualCamera[] componentsInChildren = unitySceneRootObj.GetComponentsInChildren<CinemachineVirtualCamera>(includeInactive: true);
			if (componentsInChildren != null)
			{
				list.AddRange(componentsInChildren);
			}
		}
		foreach (CinemachineVirtualCamera item in list)
		{
			item.m_Lens.FieldOfView = Mathf.Max(p2, b);
		}
		layerCamera.fieldOfView = Mathf.Max(p2, b);
	}

	public T GetOrAddCtrl<T>(string p1) where T : UIControllerBase
	{
		if (null == m_sceneLayer)
		{
			return null;
		}
		foreach (GameObject unitySceneRootObj in m_sceneLayer.UnitySceneRootObjs)
		{
			if (unitySceneRootObj.name == p1)
			{
				T val = GameObjectUtility.AddControllerToGameObject<T>(unitySceneRootObj);
				if (!m_controllers.Contains(val))
				{
					m_controllers.Add(val);
				}
				return val;
			}
		}
		return null;
	}

	protected void ActiveScene(Action<bool> p1 = null)
	{
		if (p1 != null)
		{
			if (m_sceneCb != null)
			{
				m_sceneCb = (Action<bool>)Delegate.Remove(m_sceneCb, p1);
			}
			m_sceneCb = (Action<bool>)Delegate.Combine(m_sceneCb, p1);
		}
		if (m_loadState == ENManualSimpleSceneTaskState.ActiveEnd)
		{
			StartOrResumeTask();
		}
		else if (m_loadState == ENManualSimpleSceneTaskState.Errored)
		{
			SetState(ENManualSimpleSceneTaskState.Errored);
		}
		else if (m_loadState == ENManualSimpleSceneTaskState.None)
		{
			m_corutineHelper.StartCorutine(ActiveSceneCorutine());
		}
	}

	protected IEnumerator ActiveSceneCorutine()
	{
		SetState(ENManualSimpleSceneTaskState.LoadingScene);
		bool isLoading = m_scenePath.EndsWith(".unity");
		if (m_scenePath.EndsWith(".unity"))
		{
			BlackJack.BJFramework.Runtime.Scene.SceneManager.Instance.CreateLayer(typeof(UnitySceneLayer), Name, m_scenePath, (SceneLayerBase p1) =>
			{
				isLoading = false;
				m_sceneLayer = p1 as UnitySceneLayer;
			});
		}
		while (isLoading)
		{
			yield return null;
		}
		if (!(null == m_sceneLayer))
		{
			_ = m_sceneLayer.Scene;
			if (State == TaskState.Stopped)
			{
				OnStop();
				SetState(ENManualSimpleSceneTaskState.Errored);
			}
			else
			{
				StartOrResumeTask();
			}
		}
		else
		{
			Debug.LogError($"ManualSimpleSceneTask task={Name} scenepath={m_scenePath} scene is null");
			SetState(ENManualSimpleSceneTaskState.Errored);
		}
	}

	protected void StartOrResumeTask()
	{
		bool flag = State == TaskState.Running;
		if (State == TaskState.Init)
		{
			flag = Start();
		}
		else if (State == TaskState.Paused)
		{
			flag = Resume();
		}
		bool flag2 = flag;
		int num;
		if (null != m_sceneLayer)
		{
			_ = m_sceneLayer.Scene;
			num = 1;
		}
		else
		{
			num = 0;
		}
		flag = (byte)((flag2 ? 1u : 0u) & (uint)num) != 0;
		if (flag)
		{
			UnityEngine.SceneManagement.SceneManager.SetActiveScene(m_sceneLayer.Scene);
		}
		SetState(flag ? ENManualSimpleSceneTaskState.ActiveEnd : ENManualSimpleSceneTaskState.Errored);
	}

	protected override void OnTick()
	{
		m_corutineHelper.Tick();
		base.OnTick();
	}

	protected void SetState(ENManualSimpleSceneTaskState p1)
	{
		m_loadState = p1;
		Action<bool> sceneCb = m_sceneCb;
		if (m_loadState >= ENManualSimpleSceneTaskState.Errored)
		{
			sceneCb?.Invoke(m_loadState == ENManualSimpleSceneTaskState.ActiveEnd);
			m_sceneCb = null;
		}
	}
}
