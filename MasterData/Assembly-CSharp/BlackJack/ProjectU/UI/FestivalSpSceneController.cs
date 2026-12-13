using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Camp;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Utility;
using BlackJack.UtilityTools;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class FestivalSpSceneController : UIControllerBase
{
	public UnitySceneLayer m_sceneLayer;

	public CampCamera mCameraCtrl;

	public GameObject mCameraCtrlObj;

	public BattleSceneOverlay m_sceneOverlay;

	private ConfigDataFestiveValueInfo m_festiveValueConf;

	private ConfigDataFestiveHotSpring m_hotSpringConf;

	private float m_mFreshTime;

	private List<FestivalSubEntryParam> m_funDescs = new List<FestivalSubEntryParam>();

	public List<FestivalSpActor> m_swimActor = new List<FestivalSpActor>();

	public List<FestivalSpActor> m_actors = new List<FestivalSpActor>();

	public List<FestivalSpActor> m_tmpReleaseActor = new List<FestivalSpActor>();

	public Dictionary<int, int> m_charIds = new Dictionary<int, int>();

	private System.Random m_random;

	private Dictionary<int, int> m_weightDic = new Dictionary<int, int>();

	public Camera CampCamera { get; private set; }

	public GameObject DummyParent { get; private set; }

	public GameObject SwimParent { get; private set; }

	public void Init(UnitySceneLayer _1)
	{
		m_funDescs.Clear();
		m_sceneLayer = _1;
		InitGameObject();
		IntHotSpringConf();
		if (mCameraCtrlObj != null)
		{
			mCameraCtrl = new CampCamera(mCameraCtrlObj);
			mCameraCtrl.Init();
		}
		UpdateCharacter();
	}

	private void Update()
	{
		if (mCameraCtrl != null)
		{
			mCameraCtrl.Tick(Time.deltaTime);
		}
		foreach (FestivalSpActor actor in m_actors)
		{
			actor.Tick();
		}
		ClearReleaseActors();
		CheckCreateChar();
	}

	public void UpdateActorState()
	{
		foreach (FestivalSpActor actor in m_actors)
		{
			actor.PlayDefaultAni(-1f);
		}
		foreach (FestivalSpActor item in m_swimActor)
		{
			item.PlayDefaultAni(-1f);
		}
	}

	public List<FestivalSubEntryParam> GetFunDesc()
	{
		return m_funDescs;
	}

	public bool IsCameraMove()
	{
		if (mCameraCtrl == null)
		{
			return false;
		}
		return mCameraCtrl.IsSmoothZooming();
	}

	private void UpdateCharacter()
	{
		m_random = new System.Random(Time.frameCount);
		CreateActorWith(m_hotSpringConf.SwimChar, m_hotSpringConf.SwimCharMax, _1: true);
		CreateActorWith(m_hotSpringConf.WalkChar, m_hotSpringConf.WalkCharMax, _1: false);
		m_mFreshTime = (float)m_hotSpringConf.RefreshTime / 1000f;
	}

	private void ClearReleaseActors()
	{
		if (m_tmpReleaseActor.Count <= 0)
		{
			return;
		}
		foreach (FestivalSpActor item in m_tmpReleaseActor)
		{
			item.Stop();
			m_charIds.Remove(item.m_charConf.ID);
			m_actors.Remove(item);
		}
		m_tmpReleaseActor.Clear();
	}

	private void CheckCreateChar()
	{
		if (!(DummyParent == null))
		{
			m_mFreshTime -= Time.deltaTime;
			if (m_actors.Count < m_hotSpringConf.WalkCharMax && m_mFreshTime <= 0f)
			{
				CreateActorWith(m_hotSpringConf.WalkChar, m_hotSpringConf.WalkCharMax - m_actors.Count, _1: false);
				m_mFreshTime = (float)m_hotSpringConf.RefreshTime / 1000f;
			}
		}
	}

	private void CreateActorWith(List<Id2Char> _1, int _1, bool _1)
	{
		if (_1 >= _1.Count)
		{
			foreach (Id2Char item in _1)
			{
				ConfigDataFestiveHotSpringWayPoint configDataFestiveHotSpringWayPoint = ConfigDataLoader.Instance.GetConfigDataFestiveHotSpringWayPoint(item.WayPointId);
				ConfigDataFestiveHotSpringCharGroup configDataFestiveHotSpringCharGroup = ConfigDataLoader.Instance.GetConfigDataFestiveHotSpringCharGroup(item.PoolId);
				if (configDataFestiveHotSpringWayPoint == null || configDataFestiveHotSpringCharGroup == null)
				{
					Debug.LogError("in CreateActorWith, get conf error");
				}
				else
				{
					CreateSpActor(configDataFestiveHotSpringWayPoint, configDataFestiveHotSpringCharGroup, _1);
				}
			}
			return;
		}
		m_weightDic.Clear();
		for (int i = 0; i < _1.Count; i++)
		{
			int key = i;
			int value = 1;
			m_weightDic.set_Item(key, value);
		}
		foreach (int item2 in m_random.GetRandomNumbersByAccumulateWeight(m_weightDic, _1))
		{
			Id2Char id2Char = _1.get_Item(item2);
			ConfigDataFestiveHotSpringWayPoint configDataFestiveHotSpringWayPoint2 = ConfigDataLoader.Instance.GetConfigDataFestiveHotSpringWayPoint(id2Char.WayPointId);
			ConfigDataFestiveHotSpringCharGroup configDataFestiveHotSpringCharGroup2 = ConfigDataLoader.Instance.GetConfigDataFestiveHotSpringCharGroup(id2Char.PoolId);
			CreateSpActor(configDataFestiveHotSpringWayPoint2, configDataFestiveHotSpringCharGroup2, _1);
		}
	}

	private FestivalSpActor CreateSpActor(ConfigDataFestiveHotSpringWayPoint _1, ConfigDataFestiveHotSpringCharGroup _1, bool _1 = false)
	{
		int randomChar = GetRandomChar(_1, _1);
		GameObject gameObject = DummyParent;
		if (_1)
		{
			gameObject = SwimParent;
			GameObject gameObject2 = UIUtility.FindChildGameObject(gameObject, _1.WayPointName);
			if (gameObject2 != null)
			{
				gameObject = gameObject2;
			}
		}
		if (gameObject == null || randomChar == 0)
		{
			return null;
		}
		ConfigDataFestiveHotSpringCharId configDataFestiveHotSpringCharId = ConfigDataLoader.Instance.GetConfigDataFestiveHotSpringCharId(randomChar);
		ConfigDataCharacterShowInfo configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(configDataFestiveHotSpringCharId.CharId);
		if (configDataCharacterShowInfo == null)
		{
			Debug.LogError("in FestivalSpActor CreateSpActor, confShow error ~~~ ");
			return null;
		}
		FestivalSpActor festivalSpActor = HomeActorBase.Create<FestivalSpActor>(configDataCharacterShowInfo.OwnerCharId, gameObject, configDataFestiveHotSpringCharId.CharId);
		if (festivalSpActor != null)
		{
			festivalSpActor.InitData(configDataFestiveHotSpringCharId, _1, gameObject, _1, OnActorReachEnd);
			if (_1)
			{
				m_swimActor.Add(festivalSpActor);
			}
			else
			{
				m_actors.Add(festivalSpActor);
			}
			if (m_charIds.ContainsKey(configDataFestiveHotSpringCharId.ID))
			{
				m_charIds.set_Item(configDataFestiveHotSpringCharId.ID, _1.ID);
			}
			else
			{
				m_charIds.Add(configDataFestiveHotSpringCharId.ID, _1.ID);
			}
		}
		return null;
	}

	private void OnActorReachEnd(FestivalSpActor _1)
	{
		m_tmpReleaseActor.Add(_1);
	}

	private int GetRandomChar(ConfigDataFestiveHotSpringCharGroup _1, ConfigDataFestiveHotSpringWayPoint _1)
	{
		m_weightDic.Clear();
		for (int i = 0; i < _1.CharId.Count; i++)
		{
			int key = _1.CharId.get_Item(i);
			int value = _1.Radio.get_Item(i);
			m_weightDic.set_Item(key, value);
		}
		int num = 0;
		int randomBumberByAccumulateWeight = m_random.GetRandomBumberByAccumulateWeight(m_weightDic);
		ConfigDataFestiveHotSpringCharId configDataFestiveHotSpringCharId = ConfigDataLoader.Instance.GetConfigDataFestiveHotSpringCharId(randomBumberByAccumulateWeight);
		while ((m_charIds.ContainsKey(configDataFestiveHotSpringCharId.ID) || m_charIds.ContainsValue(_1.ID)) && num < 100)
		{
			randomBumberByAccumulateWeight = m_random.GetRandomBumberByAccumulateWeight(m_weightDic);
			num++;
		}
		if (m_charIds.ContainsKey(randomBumberByAccumulateWeight) || m_charIds.ContainsValue(_1.ID))
		{
			return 0;
		}
		return randomBumberByAccumulateWeight;
	}

	private void InitGameObject()
	{
		if (!(m_sceneLayer != null))
		{
			return;
		}
		foreach (GameObject unitySceneRootObj in m_sceneLayer.UnitySceneRootObjs)
		{
			if (unitySceneRootObj.name.Equals("CampMapCinemachineCamera"))
			{
				mCameraCtrlObj = unitySceneRootObj;
			}
			else if (unitySceneRootObj.name == "MainCamera")
			{
				CampCamera = unitySceneRootObj.GetComponent<Camera>();
				m_sceneOverlay = unitySceneRootObj.GetComponent<BattleSceneOverlay>();
				SceneUtility.IgnoreCameraCullMask(CampCamera);
			}
			else if (unitySceneRootObj.name == "GameFun")
			{
				UpdateGameFunObj(unitySceneRootObj);
			}
			else if (unitySceneRootObj.name == "WayPointRoot")
			{
				DummyParent = unitySceneRootObj;
			}
			else if (unitySceneRootObj.name == "SwimPointRoot")
			{
				SwimParent = unitySceneRootObj;
			}
		}
	}

	private void UpdateGameFunObj(GameObject _1)
	{
		IEnumerable<GameObject> children = _1.GetChildren();
		if (children == null)
		{
			return;
		}
		foreach (GameObject item in children)
		{
			FestivalSubEntryParam component = item.GetComponent<FestivalSubEntryParam>();
			if (null != component)
			{
				m_funDescs.Add(component);
			}
		}
	}

	private void IntHotSpringConf()
	{
		ILBSpringFestivalOperationalBase festivalInfo = FestivalUtility.GetFestivalInfo();
		if (festivalInfo == null)
		{
			Debug.LogError("================ IntHotSpringConf =================");
			return;
		}
		foreach (KeyValuePair<int, ConfigDataFestiveHotSpring> item in ConfigDataLoader.Instance.GetAllConfigDataFestiveHotSpring())
		{
			if (festivalInfo._0024gde() >= item.Value.NeedFestiveLevel)
			{
				m_hotSpringConf = item.Value;
				continue;
			}
			break;
		}
	}
}
