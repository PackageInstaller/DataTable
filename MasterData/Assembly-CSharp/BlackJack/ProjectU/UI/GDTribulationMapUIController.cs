using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class GDTribulationMapUIController : UIControllerBase
{
	private List<GDTribulationMapPathPointUIController> m_pathPointCtrlList = new List<GDTribulationMapPathPointUIController>();

	private List<GDTribulationMapEventPathPointUIController> m_eventPointCtrlList = new List<GDTribulationMapEventPathPointUIController>();

	private List<GDTribulationMapCloudItemUIController> m_cloudItemCtrlList = new List<GDTribulationMapCloudItemUIController>();

	private List<GameObject> m_pathPointDummyList = new List<GameObject>();

	private GDTribulationMapPlayerUIController m_playerCtrl;

	private int m_cloudCount;

	private Action m_cloudStateEndAction;

	[AutoBind("./PathPointDummyGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_pathPointRoot;

	[AutoBind("./EventDummyGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_eventPointRoot;

	[AutoBind("./Prefab/PathPoint", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_pathPointObj;

	[AutoBind("./Prefab/Sign", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_signObj;

	[AutoBind("./Prefab/RewardDetailPrefab", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_challengeDescPanelObj;

	[AutoBind("./Prefab/Player1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_playerObj;

	[AutoBind("./RuntimeDummyGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_mapElementRoot;

	[AutoBind("./Prefab", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_prefabRoot;

	[AutoBindWithParent("../BG", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_cloudRoot;

	public int EntryId { get; private set; }

	public bool IsActorMove => m_playerCtrl.IsMoving;

	public event Action<int> EventOnPathPointClick;

	public event Action EventOnStartPointClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObject p = GameObjectInstanteUtil.Instantiate(m_playerObj, m_mapElementRoot.transform);
		m_playerCtrl = GameObjectUtility.AddControllerToGameObject<GDTribulationMapPlayerUIController>(p);
		m_playerCtrl.Init(this);
		m_playerCtrl.SetActiveSafely(p2: true);
		m_prefabRoot.SetActiveSafely(p2: false);
	}

	public void ClearMoveState()
	{
		if (m_playerCtrl != null)
		{
			m_playerCtrl.StopMove();
		}
	}

	public void InitMap(int p1)
	{
		EntryId = p1;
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
				GameObject p2 = GameObjectInstanteUtil.Instantiate(gameObject, m_mapElementRoot.transform);
				int p3 = (dictionary.ContainsKey(child.name) ? dictionary.get_Item(child.name) : 0);
				ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo2 = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(p3);
				GDTribulationMapPathPointUIController gDTribulationMapPathPointUIController = null;
				if (configDataGDTribulationLevelInfo2 != null && configDataGDTribulationLevelInfo2.LevelType == GDTribulationLevelType.GDTribulationLevelType_ChallengeBattle)
				{
					gDTribulationMapPathPointUIController = GameObjectUtility.AddControllerToGameObject<GDTribulationMapChallengePathPointUIController>(p2);
					GDTribulationMapChallengePathPointUIController obj = gDTribulationMapPathPointUIController as GDTribulationMapChallengePathPointUIController;
					GameObject p4 = GameObjectInstanteUtil.Instantiate(m_challengeDescPanelObj, m_mapElementRoot.transform);
					obj.InitChallengeDescPanel(p4);
				}
				else if (configDataGDTribulationLevelInfo2 != null && configDataGDTribulationLevelInfo2.LevelType == GDTribulationLevelType.GDTribulationLevelType_BossBattle)
				{
					gDTribulationMapPathPointUIController = GameObjectUtility.AddControllerToGameObject<GDTribulationMapBossPathPointUIController>(p2);
				}
				else if (num == 0)
				{
					gDTribulationMapPathPointUIController = GameObjectUtility.AddControllerToGameObject<GDTribulationMapStartPathPointUIController>(p2);
					(gDTribulationMapPathPointUIController as GDTribulationMapStartPathPointUIController).EventOnStartButtonClick += OnStartPointClick;
				}
				else
				{
					gDTribulationMapPathPointUIController = GameObjectUtility.AddControllerToGameObject<GDTribulationMapPathPointUIController>(p2);
				}
				GameObject p5 = GameObjectInstanteUtil.Instantiate(gameObject2, m_mapElementRoot.transform);
				gDTribulationMapPathPointUIController.Init(p3, child.GetOrAddComponent<JianghuStoryMapPathPointParam>(), p5, child.gameObject.transform.localPosition);
				gDTribulationMapPathPointUIController.EventOnButtonClick += OnPathPointClick;
				m_pathPointCtrlList.Add(gDTribulationMapPathPointUIController);
				num++;
			}
		}
		foreach (GameObject child2 in m_eventPointRoot.GetChildren())
		{
			if (child2.name.Contains("Dummy"))
			{
				int p6 = (dictionary2.ContainsKey(child2.name) ? dictionary2.get_Item(child2.name) : 0);
				ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo3 = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(p6);
				if (configDataGDTribulationLevelInfo3 != null && configDataGDTribulationLevelInfo3.LevelType == GDTribulationLevelType.GDTribulationLevelType_Dialog)
				{
					GameObject p7 = GameObjectInstanteUtil.Instantiate(gameObject2, m_mapElementRoot.transform);
					GDTribulationMapEventPathPointUIController gDTribulationMapEventPathPointUIController = GameObjectUtility.AddControllerToGameObject<GDTribulationMapEventPathPointUIController>(GameObjectInstanteUtil.Instantiate(gameObject, m_mapElementRoot.transform));
					gDTribulationMapEventPathPointUIController.Init(p6, child2.GetOrAddComponent<JianghuStoryMapPathPointParam>(), p7, child2.gameObject.transform.localPosition);
					gDTribulationMapEventPathPointUIController.EventOnButtonClick += OnPathPointClick;
					m_eventPointCtrlList.Add(gDTribulationMapEventPathPointUIController);
				}
			}
		}
		UnityEngine.Object.Destroy(gameObject);
		UnityEngine.Object.Destroy(gameObject2);
		m_playerCtrl.transform.SetAsLastSibling();
		m_cloudItemCtrlList.Clear();
		foreach (GDTCloudUnlockInfo cloudUnlockInfo in configDataGDTribulationEntryInfo.CloudUnlockInfoList)
		{
			Transform transform = m_cloudRoot.transform.Find(cloudUnlockInfo.RootName);
			if (transform != null)
			{
				GDTribulationMapCloudItemUIController gDTribulationMapCloudItemUIController = GameObjectUtility.AddControllerToGameObject<GDTribulationMapCloudItemUIController>(transform.gameObject);
				gDTribulationMapCloudItemUIController.InitItem(cloudUnlockInfo.BindLevelId);
				m_cloudItemCtrlList.Add(gDTribulationMapCloudItemUIController);
			}
		}
	}

	public void UpdateMap(int p1, int p2)
	{
		m_playerCtrl.StandIndex = 0;
		foreach (GDTribulationMapPathPointUIController pathPointCtrl in m_pathPointCtrlList)
		{
			pathPointCtrl.UpdateItem(EntryId, p2);
			if (!pathPointCtrl.IsEmptyPoint && pathPointCtrl.IsContainLevel(p1))
			{
				m_playerCtrl.StandIndex = m_pathPointCtrlList.IndexOf(pathPointCtrl);
			}
		}
		m_playerCtrl.SetPosition(m_pathPointCtrlList.get_Item(m_playerCtrl.StandIndex).GetPlayerDummyPos());
		UpdateCloudState(p1: true, null);
	}

	public void UpdateSpInfo(int p1)
	{
		foreach (GDTribulationMapPathPointUIController pathPointCtrl in m_pathPointCtrlList)
		{
			if (pathPointCtrl is GDTribulationMapStartPathPointUIController)
			{
				(pathPointCtrl as GDTribulationMapStartPathPointUIController).UpdateItem(EntryId, p1);
			}
		}
	}

	public void RefreshEventPoint(int p1)
	{
		foreach (GDTribulationMapEventPathPointUIController eventPointCtrl in m_eventPointCtrlList)
		{
			eventPointCtrl.UpdateItem(EntryId, p1);
		}
	}

	public void UpdateCloudState(bool p1, Action p2)
	{
		m_cloudCount = 0;
		m_cloudStateEndAction = p2;
		foreach (GDTribulationMapCloudItemUIController cloudItemCtrl in m_cloudItemCtrlList)
		{
			cloudItemCtrl.UpdateItem(EntryId, p1, OnCloudStateEnd);
		}
	}

	private void OnCloudStateEnd()
	{
		m_cloudCount++;
		if (m_cloudCount == m_cloudItemCtrlList.Count)
		{
			if (m_cloudStateEndAction != null)
			{
				Action cloudStateEndAction = m_cloudStateEndAction;
				m_cloudStateEndAction = null;
				cloudStateEndAction();
			}
			m_cloudCount = 0;
		}
	}

	public void PlayActorMove(int p1, Action p2 = null)
	{
		int num = -1;
		foreach (GDTribulationMapPathPointUIController pathPointCtrl in m_pathPointCtrlList)
		{
			if (pathPointCtrl.IsContainLevel(p1))
			{
				num = m_pathPointCtrlList.IndexOf(pathPointCtrl);
			}
		}
		if (num < 0)
		{
			p2?.Invoke();
			return;
		}
		List<Vector3> list = new List<Vector3>();
		if (m_playerCtrl.StandIndex < num)
		{
			for (int i = m_playerCtrl.StandIndex; i <= num; i++)
			{
				list.Add(m_pathPointCtrlList.get_Item(i).GetPlayerDummyPos());
			}
		}
		else
		{
			for (int num2 = m_playerCtrl.StandIndex; num2 >= num; num2--)
			{
				list.Add(m_pathPointCtrlList.get_Item(num2).GetPlayerDummyPos());
			}
		}
		m_playerCtrl.PlayMove(list, p2);
	}

	public int GetPathIndexByPathPos(Vector3 p1)
	{
		for (int i = 0; i <= m_pathPointCtrlList.Count; i++)
		{
			if (p1 == m_pathPointCtrlList.get_Item(i).GetPlayerDummyPos())
			{
				return i;
			}
		}
		return 0;
	}

	public JianghuStoryMapPathPointParam.MoveType GetMoveTypeByPathPos(Vector3 p1, Vector3 p2)
	{
		int pathIndexByPathPos = GetPathIndexByPathPos(p1);
		int pathIndexByPathPos2 = GetPathIndexByPathPos(p2);
		int index = Mathf.Min(pathIndexByPathPos, pathIndexByPathPos2);
		return m_pathPointCtrlList.get_Item(index).NextPointMoveType;
	}

	public RectTransform GetPathPoint(int p1)
	{
		foreach (GDTribulationMapPathPointUIController pathPointCtrl in m_pathPointCtrlList)
		{
			if (pathPointCtrl.ConfigId == p1)
			{
				return pathPointCtrl.GetComponent<RectTransform>();
			}
		}
		return null;
	}

	private void OnPathPointClick(int p1)
	{
		if (EventOnPathPointClick != null)
		{
			EventOnPathPointClick(p1);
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
