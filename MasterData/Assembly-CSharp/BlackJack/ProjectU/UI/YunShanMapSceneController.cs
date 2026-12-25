using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Tick;
using BlackJack.ProjectU.Utility;
using Cinemachine;
using UnityEngine;
using UnityStandardAssets.ImageEffects;

namespace BlackJack.ProjectU.UI;

public class YunShanMapSceneController : YunShanMapSceneControllerBase
{
	public float AutoTriggerHandleDistance = 1.2f;

	public float ClickHandleDistance = 3f;

	public float AutoTriggerHandleInterval = 0.1f;

	public Transform m_actorDummy;

	public Transform m_eventRoot;

	public Transform m_spawnPointRoot;

	public CinemachineVirtualCamera m_virtualCamera;

	public Camera m_mainCamera;

	public ScreenRotateOverlay m_screenEffect;

	public YunShanMapHeroController m_heroCtrl;

	private int m_areaId;

	public event Action<int> EventOnHandleEvent;

	public event Action EventOnResumeAll;

	public void Init(UnitySceneLayer p1, int p2)
	{
		foreach (GameObject unitySceneRootObj in p1.UnitySceneRootObjs)
		{
			if (unitySceneRootObj.name.Equals("Root"))
			{
				m_actorDummy = unitySceneRootObj.transform.Find("MapContainer/ActorRoot");
				m_eventRoot = unitySceneRootObj.transform.Find("MapContainer/EventRoot");
				m_spawnPointRoot = unitySceneRootObj.transform.Find("MapContainer/SpawnPointRoot");
				m_virtualCamera = unitySceneRootObj.transform.Find("VirtualCamera/Camera").GetComponent<CinemachineVirtualCamera>();
				m_mainCamera = unitySceneRootObj.transform.Find("Main Camera").GetComponent<Camera>();
				m_screenEffect = m_mainCamera.GetComponent<ScreenRotateOverlay>();
			}
		}
		m_areaId = p2;
		InitAllEvent();
		UpdateAllEvent();
		LoadActor("Assets/GameProject/RuntimeAssets/Scenes/YunShanSeries/Actor/Hero_ABS/HeroActor.prefab");
		PauseAll("Init");
	}

	public void Tick()
	{
		TickAllEvent();
		if (m_heroCtrl != null && m_heroCtrl.IsMoving)
		{
			SaveHeroPosition(p1: false);
		}
	}

	public void LoadActor(string p1)
	{
		GameObject gameObject = ResourceManager.Instance.LoadAssetSync<GameObject>(p1);
		if (!(gameObject == null))
		{
			GameObject gameObject2 = GameObjectInstanteUtil.Instantiate(gameObject, m_actorDummy);
			gameObject2.transform.localPosition = Vector3.zero;
			gameObject2.transform.localRotation = Quaternion.identity;
			gameObject2.transform.localScale = Vector3.one;
			Util.RemoveCloneFromGameObjectName(gameObject2);
			m_heroCtrl = gameObject2.GetComponent<YunShanMapHeroController>();
			Transform follow = gameObject2.transform.Find("CameraDummy");
			m_virtualCamera.Follow = follow;
		}
	}

	public void SpawnHeroActor(bool p1)
	{
		if (Singleton<YunShanLocalDataManager>.Instance.GetPositionByAreaId(m_areaId, out var p2))
		{
			if (p1)
			{
				Vector3 p3 = p2;
				float num = float.MaxValue;
				for (int i = 0; i < m_spawnPointRoot.childCount; i++)
				{
					Transform child = m_spawnPointRoot.GetChild(i);
					float num2 = YunShanUIUtility.Distance(p3, child.position);
					if (num2 < num)
					{
						num = num2;
						p2 = child.position;
					}
				}
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_YunShanRespawnTips);
			}
			m_heroCtrl.SetPosition(p2);
		}
		else
		{
			Vector3 position = m_actorDummy.position;
			m_heroCtrl.SetPosition(position);
		}
		SaveHeroPosition(p1: true);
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

	public void OnClickTerrain(Vector3 p1)
	{
		m_heroCtrl.StartNavigation(p1);
	}

	private void SaveHeroPosition(bool p1)
	{
		Singleton<YunShanLocalDataManager>.Instance.SavePositionByAreaId(m_areaId, m_heroCtrl.Position);
		if (p1)
		{
			Singleton<YunShanLocalDataManager>.Instance.Save(p1: true);
		}
	}

	private void InitAllEvent()
	{
		if (m_eventRoot == null)
		{
			return;
		}
		YunShanMapEventDesc[] componentsInChildren = m_eventRoot.GetComponentsInChildren<YunShanMapEventDesc>(includeInactive: true);
		foreach (YunShanMapEventDesc yunShanMapEventDesc in componentsInChildren)
		{
			if (yunShanMapEventDesc.ConfigId > 0)
			{
				if (!CheckEventValid(yunShanMapEventDesc.ConfigId))
				{
					yunShanMapEventDesc.SetActiveSafely(p2: false);
					continue;
				}
				yunShanMapEventDesc.SetActiveSafely(p2: true);
				m_eventControllers.Add(YunShanMapEventController.CreateEventController(yunShanMapEventDesc, this));
			}
			else if (yunShanMapEventDesc.gameObject.activeSelf)
			{
				m_eventControllers.Add(YunShanMapEventController.CreateEventController(yunShanMapEventDesc, this));
			}
		}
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
			if (!(eventController2 == null) && eventController2.IsActive && eventController2.IsEnable && eventController2.IsAutoTrigger && (m_lastHandleEventId != eventController2.EventId || m_lastResumeTime + eventController2.AutoTriggerCooldown < Time.realtimeSinceStartup) && HandleEvent(eventController2 as YunShanMapEventController, p2: true))
			{
				break;
			}
		}
	}

	public void UpdateAllEvent()
	{
		int entryId = GetEntryId();
		for (int num = m_eventControllers.Count - 1; num >= 0; num--)
		{
			YunShanMapEventControllerBase yunShanMapEventControllerBase = m_eventControllers.get_Item(num);
			if (!(yunShanMapEventControllerBase == null))
			{
				yunShanMapEventControllerBase.IsActive = yunShanMapEventControllerBase.CheckIsActive();
				if (yunShanMapEventControllerBase.IsActive)
				{
					yunShanMapEventControllerBase.SetActiveSafely(p2: true);
				}
				else
				{
					yunShanMapEventControllerBase.SetActiveSafely(p2: false);
					if (yunShanMapEventControllerBase.EventId != 0 && YunShanUIUtility.CheckEventFinished(entryId, yunShanMapEventControllerBase.EventId))
					{
						m_eventControllers.RemoveAt(num);
					}
				}
			}
		}
	}

	private int GetEntryId()
	{
		return ConfigDataLoader.Instance.GetConfigDataYunShanAreaInfo(m_areaId)?.EntryId ?? 0;
	}

	private bool CheckEventValid(int p1)
	{
		ConfigDataYunShanEventInfo configDataYunShanEventInfo = ConfigDataLoader.Instance.GetConfigDataYunShanEventInfo(p1);
		if (configDataYunShanEventInfo == null || configDataYunShanEventInfo.Area != m_areaId)
		{
			return false;
		}
		if (p1 == 0)
		{
			return true;
		}
		int entryId = GetEntryId();
		if (configDataYunShanEventInfo.DisapperEventIds.Count > 0)
		{
			foreach (int disapperEventId in configDataYunShanEventInfo.DisapperEventIds)
			{
				if (!YunShanUIUtility.CheckEventFinished(entryId, disapperEventId))
				{
					return true;
				}
			}
		}
		else if (!YunShanUIUtility.CheckEventFinished(entryId, p1))
		{
			return true;
		}
		return false;
	}

	public bool HandleEvent(YunShanMapEventController p1, bool p2)
	{
		if (p1 == null || p1.TriggerType == YunShanEventTriggerType.YunShanEventTriggerType_None)
		{
			return false;
		}
		float num = YunShanUIUtility.Distance(p1.Position, m_heroCtrl.Position);
		if ((p2 && (p1.CheckHeroIsInAutoTriggerCollider(m_heroCtrl.Position) || num < AutoTriggerHandleDistance)) || (!p2 && num < ClickHandleDistance))
		{
			PauseAll("HandleEvent");
			SaveHeroPosition(p1: true);
			m_lastHandleEventId = p1.EventId;
			if (p2 && p1.TriggerType == YunShanEventTriggerType.YunShanEventTriggerType_Battle)
			{
				m_screenEffect.StartRotateOverlay();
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

	protected override void OnPause()
	{
		m_heroCtrl.Pause();
	}

	protected override void OnResume()
	{
		m_heroCtrl.Resume();
		m_screenEffect.StopRotateOverlay();
		if (EventOnResumeAll != null)
		{
			EventOnResumeAll();
		}
	}
}
