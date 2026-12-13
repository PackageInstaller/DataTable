using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class GDTribulationMapType2UIController : UIControllerBase
{
	private List<GDTribulationMapPathPointUIController> m_pathPointCtrlList = new List<GDTribulationMapPathPointUIController>();

	private List<GDTribulationMapEventPathPointUIController> m_eventPointCtrlList = new List<GDTribulationMapEventPathPointUIController>();

	private List<GDTribulationMapFxItemUIController> m_fxItemCtrlList = new List<GDTribulationMapFxItemUIController>();

	private List<GameObject> m_pathPointDummyList = new List<GameObject>();

	private int m_fxCount;

	private Action m_fxStateEndAction;

	[AutoBind("./PathPointDummyGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_pathPointRoot;

	[AutoBind("./EventDummyGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_eventPointRoot;

	[AutoBind("./Prefab/PathPoint", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_pathPointObj;

	[AutoBind("./Prefab/Sign", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_signObj;

	[AutoBind("./Prefab/Player1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_playerObj;

	[AutoBind("./RuntimeDummyGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_mapElementRoot;

	[AutoBind("./Prefab", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_prefabRoot;

	[AutoBindWithParent("../", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_fxRoot;

	public int EntryId { get; private set; }

	public event Action<int> EventOnPathPointClick;

	public event Action EventOnStartPointClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_prefabRoot.SetActiveSafely(_1: false);
	}

	public void InitMap(int _1)
	{
		EntryId = _1;
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(EntryId);
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		Dictionary<string, int> dictionary2 = new Dictionary<string, int>();
		foreach (int leveld in configDataGDTribulationEntryInfo.Levelds)
		{
			ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(leveld);
			if (configDataGDTribulationLevelInfo != null)
			{
				if (configDataGDTribulationLevelInfo.LevelType != GDTribulationLevelType.GDTribulationLevelType_Dialog)
				{
					dictionary.set_Item(configDataGDTribulationLevelInfo.MapDummyName, leveld);
				}
				else
				{
					dictionary2.set_Item(configDataGDTribulationLevelInfo.MapDummyName, leveld);
				}
			}
		}
		m_pathPointCtrlList.Clear();
		m_eventPointCtrlList.Clear();
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(m_pathPointObj, m_mapElementRoot.transform);
		GameObject gameObject2 = GameObjectInstanteUtil.Instantiate(m_signObj, m_mapElementRoot.transform);
		int num = 0;
		foreach (GameObject child in m_pathPointRoot.GetChildren())
		{
			if (child.name.Contains("Dummy"))
			{
				GameObject gameObject3 = GameObjectInstanteUtil.Instantiate(gameObject, m_mapElementRoot.transform);
				int num2 = (dictionary.ContainsKey(child.name) ? dictionary.get_Item(child.name) : 0);
				ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo2 = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(num2);
				GDTribulationMapPathPointUIController gDTribulationMapPathPointUIController = null;
				if (configDataGDTribulationLevelInfo2 != null && configDataGDTribulationLevelInfo2.LevelType == GDTribulationLevelType.GDTribulationLevelType_ChallengeBattle)
				{
					gDTribulationMapPathPointUIController = GameObjectUtility.AddControllerToGameObject<GDTribulationMapChallengePathPointType2UIController>(gameObject3);
				}
				else if (configDataGDTribulationLevelInfo2 != null && configDataGDTribulationLevelInfo2.LevelType == GDTribulationLevelType.GDTribulationLevelType_BossBattle)
				{
					gDTribulationMapPathPointUIController = GameObjectUtility.AddControllerToGameObject<GDTribulationMapBossPathPointType2UIController>(gameObject3);
				}
				else if (num == 0)
				{
					gDTribulationMapPathPointUIController = GameObjectUtility.AddControllerToGameObject<GDTribulationMapStartPathPointUIController>(gameObject3);
					(gDTribulationMapPathPointUIController as GDTribulationMapStartPathPointUIController).EventOnStartButtonClick += OnStartPointClick;
				}
				else
				{
					gDTribulationMapPathPointUIController = GameObjectUtility.AddControllerToGameObject<GDTribulationMapPathPointUIController>(gameObject3);
				}
				GameObject gameObject4 = GameObjectInstanteUtil.Instantiate(gameObject2, m_mapElementRoot.transform);
				gDTribulationMapPathPointUIController.Init(num2, child.GetOrAddComponent<JianghuStoryMapPathPointParam>(), gameObject4, child.gameObject.transform.localPosition);
				gDTribulationMapPathPointUIController.EventOnButtonClick += OnPathPointClick;
				m_pathPointCtrlList.Add(gDTribulationMapPathPointUIController);
				num++;
			}
		}
		foreach (GameObject child2 in m_eventPointRoot.GetChildren())
		{
			if (child2.name.Contains("Dummy"))
			{
				int num3 = (dictionary2.ContainsKey(child2.name) ? dictionary2.get_Item(child2.name) : 0);
				ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo3 = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(num3);
				if (configDataGDTribulationLevelInfo3 != null && configDataGDTribulationLevelInfo3.LevelType == GDTribulationLevelType.GDTribulationLevelType_Dialog)
				{
					GameObject gameObject5 = GameObjectInstanteUtil.Instantiate(gameObject2, m_mapElementRoot.transform);
					GDTribulationMapEventPathPointUIController gDTribulationMapEventPathPointUIController = GameObjectUtility.AddControllerToGameObject<GDTribulationMapEventPathPointUIController>(GameObjectInstanteUtil.Instantiate(gameObject, m_mapElementRoot.transform));
					gDTribulationMapEventPathPointUIController.Init(num3, child2.GetOrAddComponent<JianghuStoryMapPathPointParam>(), gameObject5, child2.gameObject.transform.localPosition);
					gDTribulationMapEventPathPointUIController.EventOnButtonClick += OnPathPointClick;
					m_eventPointCtrlList.Add(gDTribulationMapEventPathPointUIController);
				}
			}
		}
		UnityEngine.Object.Destroy(gameObject);
		UnityEngine.Object.Destroy(gameObject2);
		int mapFxGroupId = ConfigDataGDTribulationEntryInfo.GetMapFxGroupId(_1);
		m_fxItemCtrlList.Clear();
		List<GameObject> list = new List<GameObject>();
		foreach (GameObject child3 in m_fxRoot.GetChildren())
		{
			if (child3.name.Contains("FX"))
			{
				list.Add(child3);
			}
		}
		foreach (ConfigDataGDTribulationMapFxInfo value in ConfigDataLoader.Instance.GetAllConfigDataGDTribulationMapFxInfo().Values)
		{
			if (value.GroupId != mapFxGroupId)
			{
				continue;
			}
			GameObject gameObject6 = null;
			foreach (GameObject item in list)
			{
				Transform transform = item.transform.FindChild(value.RootName);
				if (transform != null)
				{
					gameObject6 = transform.gameObject;
					break;
				}
			}
			if (gameObject6 != null)
			{
				GDTribulationMapFxItemUIController gDTribulationMapFxItemUIController = GameObjectUtility.AddControllerToGameObject<GDTribulationMapFxItemUIController>(gameObject6.gameObject);
				gDTribulationMapFxItemUIController.InitItem(value.ID);
				if (!m_fxItemCtrlList.Contains(gDTribulationMapFxItemUIController))
				{
					m_fxItemCtrlList.Add(gDTribulationMapFxItemUIController);
				}
			}
		}
	}

	public void UpdateMap(int _1, int _1, bool _1)
	{
		foreach (GDTribulationMapPathPointUIController pathPointCtrl in m_pathPointCtrlList)
		{
			pathPointCtrl.UpdateItem(EntryId, _1);
		}
		if (_1)
		{
			UpdateFxState(_1: true, null);
		}
	}

	public void UpdateSpInfo(int _1)
	{
		foreach (GDTribulationMapPathPointUIController pathPointCtrl in m_pathPointCtrlList)
		{
			if (pathPointCtrl is GDTribulationMapStartPathPointUIController)
			{
				(pathPointCtrl as GDTribulationMapStartPathPointUIController).UpdateItem(EntryId, _1);
			}
		}
	}

	public void RefreshEventPoint(int _1)
	{
		foreach (GDTribulationMapEventPathPointUIController eventPointCtrl in m_eventPointCtrlList)
		{
			eventPointCtrl.UpdateItem(EntryId, _1);
		}
	}

	public void UpdateFxState(bool _1, Action _1)
	{
		m_fxStateEndAction = _1;
		foreach (GDTribulationMapFxItemUIController fxItemCtrl in m_fxItemCtrlList)
		{
			fxItemCtrl.UpdateItem(_1, OnFxStateEnd);
		}
	}

	private void OnFxStateEnd()
	{
		m_fxCount++;
		if (m_fxCount == m_fxItemCtrlList.Count)
		{
			if (m_fxStateEndAction != null)
			{
				Action fxStateEndAction = m_fxStateEndAction;
				m_fxStateEndAction = null;
				fxStateEndAction();
			}
			m_fxCount = 0;
		}
	}

	public int GetPathIndexByPathPos(Vector3 _1)
	{
		for (int i = 0; i <= m_pathPointCtrlList.Count; i++)
		{
			if (_1 == m_pathPointCtrlList.get_Item(i).GetPlayerDummyPos())
			{
				return i;
			}
		}
		return 0;
	}

	public JianghuStoryMapPathPointParam.MoveType GetMoveTypeByPathPos(Vector3 _1, Vector3 _1)
	{
		int pathIndexByPathPos = GetPathIndexByPathPos(_1);
		int pathIndexByPathPos2 = GetPathIndexByPathPos(_1);
		int index = Mathf.Min(pathIndexByPathPos, pathIndexByPathPos2);
		return m_pathPointCtrlList.get_Item(index).NextPointMoveType;
	}

	public RectTransform GetPathPoint(int _1)
	{
		foreach (GDTribulationMapPathPointUIController pathPointCtrl in m_pathPointCtrlList)
		{
			if (pathPointCtrl.ConfigId == _1)
			{
				return pathPointCtrl.GetComponent<RectTransform>();
			}
		}
		return null;
	}

	private void OnPathPointClick(int _1)
	{
		if (EventOnPathPointClick != null)
		{
			EventOnPathPointClick(_1);
		}
	}

	private void OnStartPointClick()
	{
		if (EventOnStartPointClick != null)
		{
			EventOnStartPointClick();
		}
	}
}
