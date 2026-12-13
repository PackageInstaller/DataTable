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

	public void InitMap(int _1, GDTribulationMainType4SceneType _1)
	{
		EntryId = _1;
		SceneType = _1;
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

	public void UpdateMap(int _1, int _1, bool _1)
	{
		SyncMapState(_1, _1);
		if (_1)
		{
			LocateToLevel(_1);
		}
	}

	public void PlayMapProcessState(Action _1)
	{
		int finishCount = 0;
		Action action = () =>
		{
			finishCount++;
			if (finishCount >= 2)
			{
				_1?.Invoke();
			}
		};
		PlayPathPointProcessState(action);
		PlayFxProcessState(action);
	}

	public void FinishFxProcessStateByConfig()
	{
		foreach (GDTribulationMapFxItemUIController fxItemCtrl in m_fxItemCtrlList)
		{
			fxItemCtrl.FinishProcessStateByConfig();
		}
	}

	private void SyncMapState(int _1, int _1)
	{
		m_curSelectLevelId = _1;
		m_nextLevelId = _1;
		SyncPathPointState();
		RefreshEventPoint(_1);
		SyncFxState(null);
	}

	private void RefreshEventPoint(int _1)
	{
		foreach (GDTribulationParallaxMapPathPointUIController eventPointCtrl in m_eventPointCtrlList)
		{
			eventPointCtrl.UpdateItem(EntryId, _1, _1: false);
		}
	}

	private void SyncPathPointState()
	{
		foreach (GDTribulationParallaxMapPathPointUIController pathPointCtrl in m_pathPointCtrlList)
		{
			pathPointCtrl.UpdateItem(EntryId, m_nextLevelId, pathPointCtrl.ConfigId == m_curSelectLevelId);
		}
	}

	private void PlayPathPointProcessState(Action _1)
	{
		int processCount = GetPendingPathPointProcessCount();
		if (processCount == 0)
		{
			_1?.Invoke();
			return;
		}
		int finishCount = 0;
		Action action = () =>
		{
			finishCount++;
			if (finishCount >= processCount)
			{
				_1?.Invoke();
			}
		};
		foreach (GDTribulationParallaxMapPathPointUIController pathPointCtrl in m_pathPointCtrlList)
		{
			if (pathPointCtrl.HasPendingUnlockAni(EntryId, m_nextLevelId))
			{
				pathPointCtrl.PlayProcessState(EntryId, m_nextLevelId, action);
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

	public void LocateToLevel(int _1)
	{
		GDTribulationParallaxMapPathPointUIController gDTribulationParallaxMapPathPointUIController = m_pathPointCtrlList.Find((GDTribulationParallaxMapPathPointUIController gDTribulationParallaxMapPathPointUIController2) => gDTribulationParallaxMapPathPointUIController2.ConfigId == _1);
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

	private void SyncFxState(Action _1)
	{
		RefreshFxState(_1: true, _1: false, _1);
	}

	private void PlayFxProcessState(Action _1)
	{
		RefreshFxState(_1: false, _1: true, _1);
	}

	private void RefreshFxState(bool _1, bool _1, Action _1)
	{
		if (m_fxItemCtrlList.Count == 0)
		{
			_1?.Invoke();
			return;
		}
		m_fxCount = 0;
		m_fxStateEndAction = _1;
		foreach (GDTribulationMapFxItemUIController fxItemCtrl in m_fxItemCtrlList)
		{
			if (_1)
			{
				fxItemCtrl.PlayStateByConfig(_1, OnFxStateEnd);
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

	private GameObject FindDummy(string _1, GameObject _1)
	{
		if (_1 == null || string.IsNullOrEmpty(_1))
		{
			return null;
		}
		Transform transform = _1.transform.Find(_1);
		if (!(transform != null))
		{
			return null;
		}
		return transform.gameObject;
	}

	private void OnPathPointClick(int _1)
	{
		EventOnPathPointClick?.Invoke(_1);
	}

	private void OnFarScrollValueChanged(Vector2 _1)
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
