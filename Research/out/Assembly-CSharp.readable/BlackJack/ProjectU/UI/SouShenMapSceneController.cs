using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Guide;
using BlackJack.ProjectU.Tick;
using BlackJack.ProjectU.Utility;
using Cinemachine;
using Sirenix.Utilities;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class SouShenMapSceneController : YunShanMapSceneControllerBase
{
	private const string HeroPrefabPath = "Assets/GameProject/RuntimeAssets/Scenes/SouShenSeries/Common_ABS/Prefabs/HeroActor.prefab";

	private const string HeroSpawnEffectPath = "Assets/GameProject/RuntimeAssets/FX/SkillFX42_ABS/Fx_CardSkill/Prefab/FX_SouShen_transfer.prefab";

	public float AutoTriggerHandleDistance = 1.2f;

	public float ClickHandleDistance = 3f;

	public float AutoTriggerHandleInterval = 0.1f;

	public Transform m_actorDummy;

	public Transform m_eventRoot;

	public Transform m_areaPlaceRoot;

	public Transform m_spawnPointRoot;

	public Transform m_transferPointRoot;

	public CinemachineVirtualCamera m_virtualCamera;

	public SmoothChangeHandlerContainer m_smoothChangeContainer;

	public SmoothChangeMaterialHandler m_smoothChangeMaterialHandler;

	public Transform m_dayItemRoot;

	public Transform m_nightItemRoot;

	public Vector2 m_mapSize;

	public SouShenMapHeroController m_heroCtrl;

	private int m_areaId;

	private bool m_needPlayHeroSpawnEffect;

	private GameObject m_heroSpawnEffect;

	private int m_currentAreaPlaceId;

	private SouShenMapAreaPlaceDesc[] m_areaPlaceDescArray;

	private string HeroActorPrefabPath
	{
		get
		{
			ConfigDataSouShenExploreAreaInfo configDataSouShenExploreAreaInfo = ConfigDataLoader.Instance.GetConfigDataSouShenExploreAreaInfo(m_areaId);
			if (configDataSouShenExploreAreaInfo != null && !configDataSouShenExploreAreaInfo.PlayerPrefabPath.IsNullOrWhitespace())
			{
				return configDataSouShenExploreAreaInfo.PlayerPrefabPath;
			}
			return "Assets/GameProject/RuntimeAssets/Scenes/SouShenSeries/Actors/Hero1081/Hero1081_SouShen.prefab";
		}
	}

	public int CurrentAreaPlaceId => m_currentAreaPlaceId;

	public event Action<int> EventOnHandleEvent;

	public event Action<int> EventOnFinishEvent;

	public event Action EventOnResumeAll;

	public event Action<int> EventOnEnterAreaPlace;

	public void Init(UnitySceneLayer p1, int p2)
	{
		foreach (GameObject unitySceneRootObj in p1.UnitySceneRootObjs)
		{
			if (unitySceneRootObj.name.Equals("Root"))
			{
				m_smoothChangeContainer = unitySceneRootObj.GetComponent<SmoothChangeHandlerContainer>();
				m_smoothChangeMaterialHandler = unitySceneRootObj.GetComponent<SmoothChangeMaterialHandler>();
				m_actorDummy = unitySceneRootObj.transform.Find("MapContainer/ActorRoot");
				m_eventRoot = unitySceneRootObj.transform.Find("MapContainer/EventRoot");
				m_areaPlaceRoot = unitySceneRootObj.transform.Find("MapContainer/AreaPlaceRoot");
				m_spawnPointRoot = unitySceneRootObj.transform.Find("MapContainer/SpawnPointRoot");
				m_transferPointRoot = unitySceneRootObj.transform.Find("MapContainer/TransferPointRoot");
				m_virtualCamera = unitySceneRootObj.transform.Find("VirtualCamera/Camera").GetComponent<CinemachineVirtualCamera>();
				m_dayItemRoot = unitySceneRootObj.transform.Find("MapContainer/DayItemRoot");
				m_nightItemRoot = unitySceneRootObj.transform.Find("MapContainer/NightItemRoot");
				BoxCollider component = unitySceneRootObj.transform.Find("VirtualCamera/Confiner").GetComponent<BoxCollider>();
				m_mapSize.x = component.size.x;
				m_mapSize.y = component.size.z;
			}
		}
		m_areaId = p2;
		InitAllAreaPlace();
		InitAllEvent();
		UpdateAllEvent();
		PauseAll("Init");
		InitHeroActor();
	}

	public void Tick()
	{
		TickAllEvent();
		m_heroCtrl.Tick();
		if (m_heroCtrl != null && m_heroCtrl.IsMoving)
		{
			TickAreaPlaceCheck();
		}
		AudioPlayUtility.Set3DListener(m_heroCtrl.gameObject.transform.position, m_heroCtrl.gameObject.transform.rotation);
	}

	public void ClearCache()
	{
		foreach (YunShanMapEventControllerBase eventController in m_eventControllers)
		{
			SouShenMapEventController souShenMapEventController = eventController as SouShenMapEventController;
			if (!(souShenMapEventController == null) && souShenMapEventController.IsActive)
			{
				souShenMapEventController.Clear();
			}
		}
	}

	private void InitHeroActor()
	{
		GameObject gameObject = SouShenUIUtility.InstantiateByPath("Assets/GameProject/RuntimeAssets/Scenes/SouShenSeries/Common_ABS/Prefabs/HeroActor.prefab", m_actorDummy);
		m_heroCtrl = gameObject.GetComponent<SouShenMapHeroController>();
		Transform follow = gameObject.transform.Find("CameraDummy");
		m_virtualCamera.Follow = follow;
		GameObject gameObject2 = SouShenUIUtility.InstantiateByPath(HeroActorPrefabPath, m_heroCtrl.m_actorDummy);
		if (gameObject2 != null)
		{
			gameObject2.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
		}
		m_heroCtrl.SetActorRoot(gameObject2);
		m_heroCtrl.PauseInNextFrame();
	}

	private void PlayHeroSpawnEffect()
	{
		if (m_heroCtrl != null)
		{
			if (m_heroSpawnEffect == null)
			{
				m_heroSpawnEffect = SouShenUIUtility.InstantiateByPath("Assets/GameProject/RuntimeAssets/FX/SkillFX42_ABS/Fx_CardSkill/Prefab/FX_SouShen_transfer.prefab", m_heroCtrl.m_actorDummy);
				return;
			}
			m_heroSpawnEffect.SetActiveSafely(p2: false);
			m_heroSpawnEffect.SetActiveSafely(p2: true);
		}
	}

	public void SpawnHeroActor(bool p1)
	{
		m_needPlayHeroSpawnEffect = false;
		if (m_heroSpawnEffect != null)
		{
			m_heroSpawnEffect.SetActiveSafely(p2: false);
		}
		SouShenExploreClientData p2 = null;
		SouShenAreaSaveData p3 = null;
		bool positionByAreaId = Singleton<SouShenLocalDataManager>.Instance.GetPositionByAreaId(m_areaId, out p3);
		bool flag = GameStaticVar.gamePlayer._0024icD(m_areaId, out p2);
		if (positionByAreaId && (p1 || p2 == null || p3.m_time >= p2.Time))
		{
			Debug.Log("SouShenMapSceneController.SpawnHeroActor use localData");
			Vector3 position = p3.m_position;
			if (p1)
			{
				Vector3 position2 = p3.m_position;
				float num = float.MaxValue;
				for (int i = 0; i < m_spawnPointRoot.childCount; i++)
				{
					Transform child = m_spawnPointRoot.GetChild(i);
					float num2 = SouShenUIUtility.Distance(position2, child.position);
					if (num2 < num)
					{
						num = num2;
						position = child.position;
					}
				}
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_YunShanRespawnTips);
			}
			m_heroCtrl.SetPosition(position);
			m_currentAreaPlaceId = p3.m_placeId;
		}
		else if (flag && p2 != null)
		{
			Debug.Log("SouShenMapSceneController.SpawnHeroActor use serverData");
			m_heroCtrl.SetPosition(new Vector3(p2.X, p2.Y, p2.Z));
			m_currentAreaPlaceId = p2.PlaceId;
		}
		else
		{
			Vector3 position3 = m_actorDummy.position;
			m_heroCtrl.SetPosition(position3);
			m_needPlayHeroSpawnEffect = true;
		}
		SaveHeroPosition(p1: true);
		SaveHeroPositionToServer();
	}

	public void TransferHeroActor(int p1)
	{
		Transform transform = ((p1 < m_transferPointRoot.childCount) ? m_transferPointRoot.GetChild(p1) : null);
		if (transform == null)
		{
			Debug.LogError("SouShenMapSceneController.TransferHeroActor invalid transfer param");
			return;
		}
		m_heroCtrl.SetPosition(transform.position);
		m_needPlayHeroSpawnEffect = true;
		SaveHeroPosition(p1: true);
		SaveHeroPositionToServer();
	}

	public void StopMoveActor()
	{
		if (!(m_heroCtrl == null))
		{
			m_heroCtrl.StopMove();
		}
	}

	public void StartMoveActor(Vector2 p1)
	{
		if (!(m_heroCtrl == null))
		{
			m_heroCtrl.StartMove(p1);
		}
	}

	public void ChangeDayNight(bool p1, bool p2 = false)
	{
		m_smoothChangeContainer.ChangeTo(p1 ? 0f : 1f, p1 ? 1f : 0f, p2 ? 0f : 2f);
		AudioPlayUtility.PlayBackGroundMusic(p1 ? "BGM_Theme_SouShenMap_Night" : "BGM_Theme_SouShenMap_Light");
		m_dayItemRoot.SetActiveSafely(!p1);
		m_nightItemRoot.SetActiveSafely(p1);
	}

	public Vector2 GetMiniMapPosition()
	{
		Vector3 position = m_heroCtrl.Position;
		return new Vector2(Math.Max((position.x + m_mapSize.x / 2f) / m_mapSize.x, 0f), Math.Max((position.z + m_mapSize.y / 2f) / m_mapSize.y, 0f));
	}

	public void SaveHeroPosition(bool p1)
	{
		if (Singleton<SouShenLocalDataManager>.HasInstance)
		{
			Debug.Log("SouShenMapSceneController.SaveHeroPosition");
			Singleton<SouShenLocalDataManager>.Instance.SavePositionByAreaId(m_areaId, m_heroCtrl.Position, GameStaticVar.playerContext.GetCurrServerTime().Ticks, m_currentAreaPlaceId);
			if (p1)
			{
				Singleton<SouShenLocalDataManager>.Instance.Save(p1: true);
			}
		}
	}

	public void SaveHeroPositionToServer()
	{
		if (Singleton<SouShenLocalDataManager>.HasInstance && m_areaId > 0)
		{
			Debug.Log("SouShenMapSceneController.SaveHeroPositionToServer");
			new SouShenSaveExploreClientDataNetTask(m_areaId, m_heroCtrl.Position, GameStaticVar.playerContext.GetCurrServerTime().Ticks, m_currentAreaPlaceId).Send(null);
		}
	}

	private void InitAllEvent()
	{
		if (m_eventRoot == null)
		{
			return;
		}
		SouShenMapEventDesc[] componentsInChildren = m_eventRoot.GetComponentsInChildren<SouShenMapEventDesc>(includeInactive: true);
		Dictionary<int, int> dictionary = new Dictionary<int, int>(componentsInChildren.Length);
		SouShenMapEventDesc[] array = componentsInChildren;
		foreach (SouShenMapEventDesc souShenMapEventDesc in array)
		{
			if (souShenMapEventDesc.ConfigId > 0)
			{
				if (!CheckEventValid(souShenMapEventDesc.ConfigId))
				{
					souShenMapEventDesc.SetActiveSafely(p2: false);
					continue;
				}
				int value = ((!dictionary.TryGetValue(souShenMapEventDesc.ConfigId, out value)) ? 1 : (value + 1));
				dictionary.set_Item(souShenMapEventDesc.ConfigId, value);
				souShenMapEventDesc.SetActiveSafely(p2: true);
				SouShenMapEventController souShenMapEventController = SouShenMapEventController.CreateEventController(souShenMapEventDesc, this, value);
				souShenMapEventController.EventOnLoadActorChange += OnEventLoadActorChange;
				m_eventControllers.Add(souShenMapEventController);
			}
			else if (souShenMapEventDesc.gameObject.activeSelf)
			{
				SouShenMapEventController souShenMapEventController2 = SouShenMapEventController.CreateEventController(souShenMapEventDesc, this, -1);
				souShenMapEventController2.EventOnLoadActorChange += OnEventLoadActorChange;
				m_eventControllers.Add(souShenMapEventController2);
			}
		}
		foreach (KeyValuePair<int, int> item in dictionary)
		{
			if (item.Value > 1)
			{
				if (!Singleton<SouShenLocalDataManager>.Instance.GetRandomValueByEventId(item.Key, out var p, out var p2))
				{
					Singleton<SouShenLocalDataManager>.Instance.SaveRandomValueByEventId(item.Key, item.Value, UnityEngine.Random.Range(0, item.Value));
				}
				else if (p != item.Value)
				{
					Singleton<SouShenLocalDataManager>.Instance.SaveRandomValueByEventId(item.Key, item.Value, p2 % item.Value);
				}
			}
			else
			{
				Singleton<SouShenLocalDataManager>.Instance.RemoveRandomValueByEventId(item.Key);
			}
		}
		Singleton<SouShenLocalDataManager>.Instance.FlushSave();
	}

	private void TickAllEvent()
	{
		if (!m_isRunning)
		{
			return;
		}
		foreach (YunShanMapEventControllerBase eventController in m_eventControllers)
		{
			if (!(eventController == null) && eventController.IsActive)
			{
				eventController.TryChaseTarget(m_heroCtrl.m_navMeshAgent.transform);
				eventController.TryEnableEvent(m_heroCtrl.m_navMeshAgent.transform);
				eventController.Tick();
			}
		}
		if (!(m_lastResumeTime + AutoTriggerHandleInterval < Time.realtimeSinceStartup))
		{
			return;
		}
		foreach (YunShanMapEventControllerBase eventController2 in m_eventControllers)
		{
			if (!(eventController2 == null) && eventController2.IsActive && eventController2.IsEnable && eventController2.IsAutoTrigger && (m_lastHandleEventId != eventController2.EventId || m_lastResumeTime + eventController2.AutoTriggerCooldown < Time.realtimeSinceStartup) && HandleEvent(eventController2 as SouShenMapEventController, p2: true))
			{
				break;
			}
		}
	}

	public void UpdateAllEvent()
	{
		for (int num = m_eventControllers.Count - 1; num >= 0; num--)
		{
			SouShenMapEventController souShenMapEventController = m_eventControllers.get_Item(num) as SouShenMapEventController;
			if (!(souShenMapEventController == null))
			{
				souShenMapEventController.IsActive = souShenMapEventController.CheckIsActive();
				if (souShenMapEventController.IsActive)
				{
					souShenMapEventController.SetActiveSafely(p2: true);
				}
				else
				{
					souShenMapEventController.SetActiveSafely(p2: false);
					souShenMapEventController.Clear();
					if (!CheckEventValid(souShenMapEventController.EventId))
					{
						m_eventControllers.RemoveAt(num);
					}
				}
			}
		}
	}

	private bool CheckEventValid(int p1)
	{
		ConfigDataSouShenExploreEventInfo configDataSouShenExploreEventInfo = ConfigDataLoader.Instance.GetConfigDataSouShenExploreEventInfo(p1);
		if (configDataSouShenExploreEventInfo == null || configDataSouShenExploreEventInfo.Area != m_areaId)
		{
			return false;
		}
		if (p1 == 0)
		{
			return true;
		}
		if (configDataSouShenExploreEventInfo.DisapperEventIds.Count > 0)
		{
			foreach (int disapperEventId in configDataSouShenExploreEventInfo.DisapperEventIds)
			{
				if (!SouShenUIUtility.CheckEventFinished(disapperEventId))
				{
					return true;
				}
			}
		}
		else if (!SouShenUIUtility.CheckEventFinished(p1))
		{
			return true;
		}
		return false;
	}

	public bool HandleEvent(SouShenMapEventController p1, bool p2)
	{
		if (p1 == null || p1.TriggerType == SouShenExploreEventTriggerType.SouShenExploreEventTriggerType_None)
		{
			return false;
		}
		if (Singleton<GuideManager>.Instance.isGuiding)
		{
			return false;
		}
		float num = YunShanUIUtility.Distance(p1.Position, m_heroCtrl.Position);
		if ((p2 && (p1.CheckHeroIsInAutoTriggerCollider(m_heroCtrl.Position) || num < AutoTriggerHandleDistance)) || (!p2 && num < ClickHandleDistance))
		{
			PauseAll("HandleEvent");
			SaveHeroPosition(p1: true);
			SaveHeroPositionToServer();
			m_lastHandleEventId = p1.EventId;
			if (p2 && p1.IsBattleEvent)
			{
				AudioPlayUtility.PlaySoundIndependently("UI_YunHeShan_JinZhanDou");
				UIManager.Instance.GlobalUIInputEnable("YunShanMapSceneController.HandleEvent", p2: false);
				Singleton<TimerManager>.Instance.Start(1f, () =>
				{
					UIManager.Instance.GlobalUIInputEnable("YunShanMapSceneController.HandleEvent", p2: true);
					if (EventOnHandleEvent != null)
					{
						EventOnHandleEvent(p1.EventId);
					}
				});
			}
			else if (EventOnHandleEvent != null)
			{
				EventOnHandleEvent(p1.EventId);
			}
			return true;
		}
		if (!p2)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_YunShanDistanceTooFar);
		}
		return false;
	}

	public void FinishEvent(SouShenMapEventController p1)
	{
		if (EventOnFinishEvent != null)
		{
			EventOnFinishEvent(p1.EventId);
		}
	}

	protected override void OnPause()
	{
		if (m_heroCtrl != null)
		{
			m_heroCtrl.Pause();
		}
	}

	protected override void OnResume()
	{
		if (m_heroCtrl != null)
		{
			m_heroCtrl.Resume();
		}
		if (EventOnResumeAll != null)
		{
			EventOnResumeAll();
		}
		if (m_needPlayHeroSpawnEffect)
		{
			PlayHeroSpawnEffect();
			m_needPlayHeroSpawnEffect = false;
		}
	}

	private void OnEventLoadActorChange(GameObject p1, bool p2)
	{
		if (!(p1 == null) && !(m_smoothChangeMaterialHandler == null))
		{
			if (p2)
			{
				m_smoothChangeMaterialHandler.AddRendererFromObj(p1);
			}
			else
			{
				m_smoothChangeMaterialHandler.RemoveRendererFromObj(p1);
			}
		}
	}

	private void InitAllAreaPlace()
	{
		if (m_areaPlaceRoot == null)
		{
			return;
		}
		m_areaPlaceDescArray = m_areaPlaceRoot.GetComponentsInChildren<SouShenMapAreaPlaceDesc>();
		if (m_areaPlaceDescArray != null)
		{
			SouShenMapAreaPlaceDesc[] areaPlaceDescArray = m_areaPlaceDescArray;
			for (int i = 0; i < areaPlaceDescArray.Length; i++)
			{
				areaPlaceDescArray[i].Init();
			}
		}
	}

	public void TickAreaPlaceCheck()
	{
		if (m_areaPlaceDescArray == null)
		{
			return;
		}
		Vector3 position = m_heroCtrl.Position;
		SouShenMapAreaPlaceDesc[] areaPlaceDescArray = m_areaPlaceDescArray;
		foreach (SouShenMapAreaPlaceDesc souShenMapAreaPlaceDesc in areaPlaceDescArray)
		{
			if (souShenMapAreaPlaceDesc.CheckHeroIsInBox(position))
			{
				OnAreaPlaceEnter(souShenMapAreaPlaceDesc.ConfigId);
				break;
			}
		}
	}

	public void OnAreaPlaceEnter(int p1)
	{
		if (p1 != m_currentAreaPlaceId)
		{
			m_currentAreaPlaceId = p1;
			if (EventOnEnterAreaPlace != null)
			{
				EventOnEnterAreaPlace(p1);
			}
		}
	}
}
