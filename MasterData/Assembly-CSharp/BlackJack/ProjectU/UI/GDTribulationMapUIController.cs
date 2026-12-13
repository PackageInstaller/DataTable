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
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(m_playerObj, m_mapElementRoot.transform);
		m_playerCtrl = GameObjectUtility.AddControllerToGameObject<GDTribulationMapPlayerUIController>(gameObject);
		m_playerCtrl.Init(this);
		m_playerCtrl.SetActiveSafely(_1: true);
		m_prefabRoot.SetActiveSafely(_1: false);
	}

	public void ClearMoveState()
	{
		if (m_playerCtrl != null)
		{
			m_playerCtrl.StopMove();
		}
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
					gDTribulationMapPathPointUIController = GameObjectUtility.AddControllerToGameObject<GDTribulationMapChallengePathPointUIController>(gameObject3);
					GDTribulationMapChallengePathPointUIController obj = gDTribulationMapPathPointUIController as GDTribulationMapChallengePathPointUIController;
					GameObject gameObject4 = GameObjectInstanteUtil.Instantiate(m_challengeDescPanelObj, m_mapElementRoot.transform);
					obj.InitChallengeDescPanel(gameObject4);
				}
				else if (configDataGDTribulationLevelInfo2 != null && configDataGDTribulationLevelInfo2.LevelType == GDTribulationLevelType.GDTribulationLevelType_BossBattle)
				{
					gDTribulationMapPathPointUIController = GameObjectUtility.AddControllerToGameObject<GDTribulationMapBossPathPointUIController>(gameObject3);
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
				GameObject gameObject5 = GameObjectInstanteUtil.Instantiate(gameObject2, m_mapElementRoot.transform);
				gDTribulationMapPathPointUIController.Init(num2, child.GetOrAddComponent<JianghuStoryMapPathPointParam>(), gameObject5, child.gameObject.transform.localPosition);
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
					GameObject gameObject6 = GameObjectInstanteUtil.Instantiate(gameObject2, m_mapElementRoot.transform);
					GDTribulationMapEventPathPointUIController gDTribulationMapEventPathPointUIController = GameObjectUtility.AddControllerToGameObject<GDTribulationMapEventPathPointUIController>(GameObjectInstanteUtil.Instantiate(gameObject, m_mapElementRoot.transform));
					gDTribulationMapEventPathPointUIController.Init(num3, child2.GetOrAddComponent<JianghuStoryMapPathPointParam>(), gameObject6, child2.gameObject.transform.localPosition);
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

	public void UpdateMap(int _1, int _1)
	{
		m_playerCtrl.StandIndex = 0;
		foreach (GDTribulationMapPathPointUIController pathPointCtrl in m_pathPointCtrlList)
		{
			pathPointCtrl.UpdateItem(EntryId, _1);
			if (!pathPointCtrl.IsEmptyPoint && pathPointCtrl.IsContainLevel(_1))
			{
				m_playerCtrl.StandIndex = m_pathPointCtrlList.IndexOf(pathPointCtrl);
			}
		}
		m_playerCtrl.SetPosition(m_pathPointCtrlList.get_Item(m_playerCtrl.StandIndex).GetPlayerDummyPos());
		UpdateCloudState(_1: true, null);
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

	public void UpdateCloudState(bool _1, Action _1)
	{
		m_cloudCount = 0;
		m_cloudStateEndAction = _1;
		foreach (GDTribulationMapCloudItemUIController cloudItemCtrl in m_cloudItemCtrlList)
		{
			cloudItemCtrl.UpdateItem(EntryId, _1, OnCloudStateEnd);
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

	public void PlayActorMove(int _1, Action _1 = null)
	{
		int num = -1;
		foreach (GDTribulationMapPathPointUIController pathPointCtrl in m_pathPointCtrlList)
		{
			if (pathPointCtrl.IsContainLevel(_1))
			{
				num = m_pathPointCtrlList.IndexOf(pathPointCtrl);
			}
		}
		if (num < 0)
		{
			_1?.Invoke();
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
		m_playerCtrl.PlayMove(list, _1);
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
