using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GDTribulationParallaxMapUIController : UIControllerBase
{
	private readonly List<GDTribulationParallaxMapPathPointUIController> m_pathPointCtrlList = new List<GDTribulationParallaxMapPathPointUIController>();

	private readonly List<GDTribulationParallaxMapPathPointUIController> m_eventPointCtrlList = new List<GDTribulationParallaxMapPathPointUIController>();

	private readonly List<GDTribulationMapFxItemUIController> m_fxItemCtrlList = new List<GDTribulationMapFxItemUIController>();

	private Action m_fxStateEndAction;

	private int m_fxCount;

	private int m_curSelectLevelId;

	private int m_nextLevelId;

	private bool m_isCreated;

	[AutoBind("./JinJingScroll", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_nearScrollRect;

	[AutoBind("./YuanJingScroll", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_farScrollRect;

	[AutoBind("./YuanJingScroll/Viewport/Content/MapGroup/PathPointDummyGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_mapPathContent;

	[AutoBind("./YuanJingScroll/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_mapFxContent;

	public int EntryId { get; private set; }

	public GDTribulationMainType4SceneType SceneType { get; private set; }

	public event Action<int> EventOnPathPointClick;

	public void InitMap(int p1, GDTribulationMainType4SceneType p2)
	{
		EntryId = p1;
		SceneType = p2;
		CreateMap();
	}

	public void CreateMap()
	{
		if (!m_isCreated)
		{
			m_isCreated = true;
			CreatePathPoints();
			CreateMapFxItems();
		}
	}

	public void UpdateMap(int p1, int p2, bool p3)
	{
		SyncMapState(p1, p2);
		if (p3)
		{
			LocateToLevel(p1);
		}
	}

	public void PlayMapProcessState(Action p1)
	{
		int finishCount = 0;
		Action p2 = () =>
		{
			finishCount++;
			if (finishCount >= 2)
			{
				p1?.Invoke();
			}
		};
		PlayPathPointProcessState(p2);
		PlayFxProcessState(p2);
	}

	public void FinishFxProcessStateByConfig()
	{
		foreach (GDTribulationMapFxItemUIController fxItemCtrl in m_fxItemCtrlList)
		{
			fxItemCtrl.FinishProcessStateByConfig();
		}
	}

	private void SyncMapState(int p1, int p2)
	{
		m_curSelectLevelId = p1;
		m_nextLevelId = p2;
		SyncPathPointState();
		RefreshEventPoint(p2);
		SyncFxState(null);
	}

	private void RefreshEventPoint(int p1)
	{
		foreach (GDTribulationParallaxMapPathPointUIController eventPointCtrl in m_eventPointCtrlList)
		{
			eventPointCtrl.UpdateItem(EntryId, p1, p3: false);
		}
	}

	private void SyncPathPointState()
	{
		foreach (GDTribulationParallaxMapPathPointUIController pathPointCtrl in m_pathPointCtrlList)
		{
			pathPointCtrl.UpdateItem(EntryId, m_nextLevelId, pathPointCtrl.ConfigId == m_curSelectLevelId);
		}
	}

	private void PlayPathPointProcessState(Action p1)
	{
		int processCount = GetPendingPathPointProcessCount();
		if (processCount == 0)
		{
			p1?.Invoke();
			return;
		}
		int finishCount = 0;
		Action p2 = () =>
		{
			finishCount++;
			if (finishCount >= processCount)
			{
				p1?.Invoke();
			}
		};
		foreach (GDTribulationParallaxMapPathPointUIController pathPointCtrl in m_pathPointCtrlList)
		{
			if (pathPointCtrl.HasPendingUnlockAni(EntryId, m_nextLevelId))
			{
				pathPointCtrl.PlayProcessState(EntryId, m_nextLevelId, p2);
			}
		}
	}

	private int GetPendingPathPointProcessCount()
	{
		int num = 0;
		foreach (GDTribulationParallaxMapPathPointUIController pathPointCtrl in m_pathPointCtrlList)
		{
			if (pathPointCtrl.HasPendingUnlockAni(EntryId, m_nextLevelId))
			{
				num++;
			}
		}
		return num;
	}

	public void LocateToLevel(int p1)
	{
		GDTribulationParallaxMapPathPointUIController gDTribulationParallaxMapPathPointUIController = m_pathPointCtrlList.Find((GDTribulationParallaxMapPathPointUIController gDTribulationParallaxMapPathPointUIController2) => gDTribulationParallaxMapPathPointUIController2.ConfigId == p1);
		if (gDTribulationParallaxMapPathPointUIController == null || m_farScrollRect == null || m_farScrollRect.content == null)
		{
			return;
		}
		RectTransform rectTransform = gDTribulationParallaxMapPathPointUIController.transform as RectTransform;
		RectTransform viewport = m_farScrollRect.viewport;
		if (rectTransform == null || viewport == null)
		{
			return;
		}
		RectTransform content = m_farScrollRect.content;
		Vector3 vector = content.InverseTransformPoint(rectTransform.TransformPoint(rectTransform.rect.center));
		if (m_farScrollRect.vertical && content.rect.height > viewport.rect.height)
		{
			m_farScrollRect.StopMovement();
			if (m_nearScrollRect != null)
			{
				m_nearScrollRect.StopMovement();
			}
			float value = (vector.y - content.rect.yMin - viewport.rect.height * 0.5f) / (content.rect.height - viewport.rect.height);
			m_farScrollRect.verticalNormalizedPosition = Mathf.Clamp01(value);
		}
		SyncNearScrollToFar();
	}

	private void SyncFxState(Action p1)
	{
		RefreshFxState(p1: true, p2: false, p1);
	}

	private void PlayFxProcessState(Action p1)
	{
		RefreshFxState(p1: false, p2: true, p1);
	}

	private void RefreshFxState(bool p1, bool p2, Action p3)
	{
		if (m_fxItemCtrlList.Count == 0)
		{
			p3?.Invoke();
			return;
		}
		m_fxCount = 0;
		m_fxStateEndAction = p3;
		foreach (GDTribulationMapFxItemUIController fxItemCtrl in m_fxItemCtrlList)
		{
			if (p2)
			{
				fxItemCtrl.PlayStateByConfig(p1, OnFxStateEnd);
			}
			else
			{
				fxItemCtrl.SyncFinalStateByConfig(OnFxStateEnd);
			}
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		if (m_farScrollRect != null)
		{
			m_farScrollRect.onValueChanged.AddListener(OnFarScrollValueChanged);
		}
	}

	private void CreatePathPoints()
	{
		m_pathPointCtrlList.Clear();
		m_eventPointCtrlList.Clear();
		foreach (int sceneLevelId in GDTribulationMainType4Util.GetSceneLevelIds(EntryId, SceneType))
		{
			ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(sceneLevelId);
			if (configDataGDTribulationLevelInfo == null || string.IsNullOrEmpty(configDataGDTribulationLevelInfo.MapDummyName))
			{
				continue;
			}
			bool flag = configDataGDTribulationLevelInfo.LevelType == GDTribulationLevelType.GDTribulationLevelType_Dialog;
			GameObject gameObject = (flag ? FindDummy(configDataGDTribulationLevelInfo.MapDummyName, m_mapFxContent) : FindDummy(configDataGDTribulationLevelInfo.MapDummyName, m_mapPathContent));
			if (gameObject == null)
			{
				Debug.Log($"[GDTribulationParallaxMapUIController] no path Dummy In prefab level={sceneLevelId},name={configDataGDTribulationLevelInfo.MapDummyName},sceneType={SceneType},prefab={transform.name}");
				continue;
			}
			GDTribulationParallaxMapPathPointUIController gDTribulationParallaxMapPathPointUIController = gameObject.GetComponent<GDTribulationParallaxMapPathPointUIController>();
			if (gDTribulationParallaxMapPathPointUIController == null)
			{
				gDTribulationParallaxMapPathPointUIController = GameObjectUtility.AddControllerToGameObject<GDTribulationParallaxMapPathPointUIController>(gameObject);
			}
			gDTribulationParallaxMapPathPointUIController.Init(sceneLevelId);
			gDTribulationParallaxMapPathPointUIController.EventOnButtonClick -= OnPathPointClick;
			gDTribulationParallaxMapPathPointUIController.EventOnButtonClick += OnPathPointClick;
			if (flag)
			{
				m_eventPointCtrlList.Add(gDTribulationParallaxMapPathPointUIController);
			}
			else
			{
				m_pathPointCtrlList.Add(gDTribulationParallaxMapPathPointUIController);
			}
		}
	}

	private void CreateMapFxItems()
	{
		m_fxItemCtrlList.Clear();
		int mapFxGroupId = ConfigDataGDTribulationEntryInfo.GetMapFxGroupId(EntryId);
		if (mapFxGroupId <= 0)
		{
			return;
		}
		foreach (ConfigDataGDTribulationMapFxInfo value in ConfigDataLoader.Instance.GetAllConfigDataGDTribulationMapFxInfo().Values)
		{
			if (value.GroupId != mapFxGroupId || string.IsNullOrEmpty(value.RootName))
			{
				continue;
			}
			GameObject gameObject = FindDummy(value.RootName, m_mapFxContent);
			if (!(gameObject == null))
			{
				GDTribulationMapFxItemUIController gDTribulationMapFxItemUIController = gameObject.GetComponent<GDTribulationMapFxItemUIController>();
				if (gDTribulationMapFxItemUIController == null)
				{
					gDTribulationMapFxItemUIController = GameObjectUtility.AddControllerToGameObject<GDTribulationMapFxItemUIController>(gameObject);
				}
				gDTribulationMapFxItemUIController.InitItem(value.ID);
				if (!m_fxItemCtrlList.Contains(gDTribulationMapFxItemUIController))
				{
					m_fxItemCtrlList.Add(gDTribulationMapFxItemUIController);
				}
			}
		}
	}

	private GameObject FindDummy(string p1, GameObject p2)
	{
		if (p2 == null || string.IsNullOrEmpty(p1))
		{
			return null;
		}
		Transform transform = p2.transform.Find(p1);
		if (!(transform != null))
		{
			return null;
		}
		return transform.gameObject;
	}

	private void OnPathPointClick(int p1)
	{
		EventOnPathPointClick?.Invoke(p1);
	}

	private void OnFarScrollValueChanged(Vector2 p1)
	{
		SyncNearScrollToFar();
	}

	private void SyncNearScrollToFar()
	{
		m_nearScrollRect.normalizedPosition = new Vector2(m_nearScrollRect.normalizedPosition.x, m_farScrollRect.normalizedPosition.y);
	}

	private void OnFxStateEnd()
	{
		m_fxCount++;
		if (m_fxCount >= m_fxItemCtrlList.Count)
		{
			Action fxStateEndAction = m_fxStateEndAction;
			m_fxStateEndAction = null;
			fxStateEndAction?.Invoke();
		}
	}
}
