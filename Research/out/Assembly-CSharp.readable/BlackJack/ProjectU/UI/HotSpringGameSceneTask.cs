using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.ActivityCamp;
using BlackJack.ProjectU.Camp;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Tick;
using BlackJack.ProjectU.WorldMap;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;

namespace BlackJack.ProjectU.UI;

public class HotSpringGameSceneTask(string p1) : MapSceneTaskBase(typeof(HotSpringGameSceneTask).Name)
{
	public Action<bool> ActionOnLoadEnd;

	public static bool m_isLoading;

	public static HotSpringGameSceneTask Instance;

	public UnityEngine.SceneManagement.Scene m_scene;

	public List<GameObject> m_ActorSlotList = new List<GameObject>();

	public Dictionary<int, HotSpringGameActor> m_springGameActorDic = new Dictionary<int, HotSpringGameActor>();

	public Camera m_mainCamera;

	public GameObject m_largeFogEfx;

	public GameObject m_smallFogEfx;

	public PlayableDirector m_enterGameTimeline;

	private LayerDesc[] m_layerDes = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "HotSpringGameScene_layer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/Scenes/LanZhou01Series/Maps/WenQuan01_ABS/WenQuanDaYuan02.unity",
			m_isUILayer = false
		}
	};

	public const string m_resPath = "Assets/GameProject/RuntimeAssets/Scenes/LanZhou01Series/Maps/WenQuan01_ABS/WenQuanDaYuan02.unity";

	protected override LayerDesc[] LayerDescArray => m_layerDes;

	public static void ShowScene(Action<bool> p1)
	{
		if (m_isLoading)
		{
			Debug.LogError("HotSpringGameSceneTask is loading");
			p1?.Invoke(obj: false);
			return;
		}
		m_isLoading = true;
		if (WorldMapUtil.CurrentStateIsCamp)
		{
			if (CampMapTask.Instance != null)
			{
				CampMapTask.Instance.Pause();
			}
		}
		else if (WorldMapUtil.CurrentStateIsActivityCamp)
		{
			if (ActivityCampMapTask.Instance != null)
			{
				ActivityCampMapTask.Instance.Pause();
			}
		}
		else if (CommonUITask.Instance.EnterMapType == EnterMapType.Home)
		{
			UIManager.Instance.PauseUITask(typeof(HomeMainUITask).Name);
		}
		else
		{
			WorldMapTask.PauseTask();
		}
		Instance = TaskManager.Instance.FindTaskByName<HotSpringGameSceneTask>(typeof(HotSpringGameSceneTask).Name);
		if (Instance != null)
		{
			m_isLoading = false;
			p1?.Invoke(obj: true);
		}
		else
		{
			Instance = new HotSpringGameSceneTask(typeof(HotSpringGameSceneTask).Name);
			Instance.ActionOnLoadEnd = p1;
			Instance.Start();
		}
	}

	public static void HideScene(bool p1)
	{
		if (Instance == null)
		{
			return;
		}
		if (CommonUITask.Instance != null)
		{
			if (CommonUITask.Instance.EnterMapType == EnterMapType.World)
			{
				WorldMapTask.StartTask(p1: true);
			}
			else if (CampMapTask.Instance != null)
			{
				CampMapTask.ResumeMapTask(-1);
			}
			CommonUITask.Instance.HideItemDescView();
		}
		DialogUITask.PauseUITask();
		Instance.SetActive(p1: false);
		if (p1)
		{
			Instance.Stop();
		}
		else
		{
			Instance.Pause();
		}
	}

	protected override void OnPause()
	{
		m_corutineHelper.CancelAll();
		Clear();
		base.OnPause();
	}

	protected override void OnStop()
	{
		m_corutineHelper.CancelAll();
		Clear();
		base.OnStop();
	}

	public void SetActive(bool p1)
	{
		if (p1)
		{
			UnityEngine.SceneManagement.SceneManager.SetActiveScene(m_scene);
		}
		else
		{
			Clear();
		}
	}

	public void Clear()
	{
		ClearActors();
	}

	public void ClearActors()
	{
		if (m_springGameActorDic.Count > 0)
		{
			foreach (HotSpringGameActor value in m_springGameActorDic.Values)
			{
				UnityEngine.Object.Destroy(value.gameObject);
			}
		}
		m_springGameActorDic.Clear();
	}

	protected override void OnLoadStaticResCompleted(MapSceneUpdatePipeLineCtxBase p1)
	{
		UnitySceneLayer unitySceneLayer = m_layerArray[0] as UnitySceneLayer;
		if (unitySceneLayer == null)
		{
			return;
		}
		m_scene = unitySceneLayer.Scene;
		GameObject gameObject = unitySceneLayer.UnitySceneRootObjs.Find((GameObject gameObject2) => gameObject2.name == "CampConfig");
		if (!(gameObject == null))
		{
			m_mainCamera = unitySceneLayer.UnitySceneRootObjs.Find((GameObject gameObject2) => gameObject2.name == "MainCamera").GetComponent<Camera>();
			m_ActorSlotList.Add(gameObject.transform.Find("3").gameObject);
			m_ActorSlotList.Add(gameObject.transform.Find("1").gameObject);
			m_ActorSlotList.Add(gameObject.transform.Find("4").gameObject);
			m_ActorSlotList.Add(gameObject.transform.Find("2").gameObject);
			m_ActorSlotList.Add(gameObject.transform.Find("5").gameObject);
			m_ActorSlotList.Add(gameObject.transform.Find("6").gameObject);
			m_ActorSlotList.Add(gameObject.transform.Find("7").gameObject);
			m_largeFogEfx = gameObject.transform.Find("FX_wenquan_Large").gameObject;
			m_smallFogEfx = gameObject.transform.Find("FX_wenquan_Small").gameObject;
			m_smallFogEfx.SetActiveSafely(p2: true);
			m_largeFogEfx.SetActiveSafely(p2: false);
			m_enterGameTimeline = unitySceneLayer.UnitySceneRootObjs.Find((GameObject gameObject2) => gameObject2.name == "CutScene_WenQuan_01").GetComponent<PlayableDirector>();
			base.OnLoadStaticResCompleted(p1);
			m_isLoading = false;
			if (ActionOnLoadEnd != null)
			{
				ActionOnLoadEnd(obj: true);
			}
		}
	}

	public void RefreshActors(List<int> p1)
	{
		ClearActors();
		for (int i = 0; i < p1.Count; i++)
		{
			int num = p1.get_Item(i);
			GameObject gameObject = m_ActorSlotList.get_Item(i);
			HotSpringGameActor hotSpringGameActor = HotSpringGameActor.Create(num, gameObject.transform);
			hotSpringGameActor.transform.localPosition = Vector3.zero;
			hotSpringGameActor.transform.localRotation = Quaternion.identity;
			hotSpringGameActor.PlayAnimation(hotSpringGameActor.IdleAnim, p2: false);
			m_springGameActorDic.Add(num, hotSpringGameActor);
		}
	}

	public HotSpringGameActor GetActor(int p1)
	{
		m_springGameActorDic.TryGetValue(p1, out var value);
		return value;
	}

	public HotSpringGameActor RaycastFindActor(Vector2 p1)
	{
		if (Physics.Raycast(m_mainCamera.ScreenPointToRay(p1), out var hitInfo, float.PositiveInfinity, LayerMask.GetMask("Character")))
		{
			HotSpringGameActor componentInParent = hitInfo.collider.gameObject.GetComponentInParent<HotSpringGameActor>();
			if ((bool)componentInParent)
			{
				return componentInParent;
			}
		}
		return null;
	}

	public void PlayEnterGameTimeline(Action p1)
	{
		if (m_enterGameTimeline == null)
		{
			Debug.LogError("m_enterGameTimeline==null");
			if (p1 != null)
			{
				p1();
			}
			return;
		}
		m_enterGameTimeline.SetActiveSafely(p2: true);
		m_enterGameTimeline.time = 0.0;
		double duration = m_enterGameTimeline.duration;
		m_enterGameTimeline.Play();
		Singleton<TimerManager>.Instance.Start((float)duration, () =>
		{
			m_enterGameTimeline.Stop();
			m_enterGameTimeline.SetActiveSafely(p2: false);
			if (p1 != null)
			{
				p1();
			}
		});
	}
}
