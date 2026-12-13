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

	public void Init(UnitySceneLayer _1, int _1)
	{
		foreach (GameObject unitySceneRootObj in _1.UnitySceneRootObjs)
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
		m_areaId = _1;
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
			SaveHeroPosition(_1: false);
		}
	}

	public void LoadActor(string _1)
	{
		GameObject gameObject = ResourceManager.Instance.LoadAssetSync<GameObject>(_1);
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

	public void SpawnHeroActor(bool _1)
	{
		if (Singleton<YunShanLocalDataManager>.Instance.GetPositionByAreaId(m_areaId, out var _2))
		{
			if (_1)
			{
				Vector3 vector = _2;
				float num = float.MaxValue;
				for (int i = 0; i < m_spawnPointRoot.childCount; i++)
				{
					Transform child = m_spawnPointRoot.GetChild(i);
					float num2 = YunShanUIUtility.Distance(vector, child.position);
					if (num2 < num)
					{
						num = num2;
						_2 = child.position;
					}
				}
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_YunShanRespawnTips);
			}
			m_heroCtrl.SetPosition(_2);
		}
		else
		{
			Vector3 position = m_actorDummy.position;
			m_heroCtrl.SetPosition(position);
		}
		SaveHeroPosition(_1: true);
	}

	public void StopMoveActor()
	{
		if (!(m_heroCtrl == null))
		{
			m_heroCtrl.StopMove();
		}
	}

	public void StartMoveActor(Vector2 _1)
	{
		if (!(m_heroCtrl == null))
		{
			m_heroCtrl.StartMove(_1);
		}
	}

	public void OnClickTerrain(Vector3 _1)
	{
		m_heroCtrl.StartNavigation(_1);
	}

	private void SaveHeroPosition(bool _1)
	{
		Singleton<YunShanLocalDataManager>.Instance.SavePositionByAreaId(m_areaId, m_heroCtrl.Position);
		if (_1)
		{
			Singleton<YunShanLocalDataManager>.Instance.Save(_1: true);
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
					yunShanMapEventDesc.SetActiveSafely(_1: false);
					continue;
				}
				yunShanMapEventDesc.SetActiveSafely(_1: true);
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
			if (!(eventController2 == null) && eventController2.IsActive && eventController2.IsEnable && eventController2.IsAutoTrigger && (m_lastHandleEventId != eventController2.EventId || m_lastResumeTime + eventController2.AutoTriggerCooldown < Time.realtimeSinceStartup) && HandleEvent(eventController2 as YunShanMapEventController, _1: true))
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
					yunShanMapEventControllerBase.SetActiveSafely(_1: true);
				}
				else
				{
					yunShanMapEventControllerBase.SetActiveSafely(_1: false);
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

	private bool CheckEventValid(int _1)
	{
		ConfigDataYunShanEventInfo configDataYunShanEventInfo = ConfigDataLoader.Instance.GetConfigDataYunShanEventInfo(_1);
		if (configDataYunShanEventInfo == null || configDataYunShanEventInfo.Area != m_areaId)
		{
			return false;
		}
		if (_1 == 0)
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
		else if (!YunShanUIUtility.CheckEventFinished(entryId, _1))
		{
			return true;
		}
		return false;
	}

	public bool HandleEvent(YunShanMapEventController _1, bool _1)
	{
		if (_1 == null || _1.TriggerType == YunShanEventTriggerType.YunShanEventTriggerType_None)
		{
			return false;
		}
		float num = YunShanUIUtility.Distance(_1.Position, m_heroCtrl.Position);
		if ((_1 && (_1.CheckHeroIsInAutoTriggerCollider(m_heroCtrl.Position) || num < AutoTriggerHandleDistance)) || (!_1 && num < ClickHandleDistance))
		{
			PauseAll("HandleEvent");
			SaveHeroPosition(_1: true);
			m_lastHandleEventId = _1.EventId;
			if (_1 && _1.TriggerType == YunShanEventTriggerType.YunShanEventTriggerType_Battle)
			{
				m_screenEffect.StartRotateOverlay();
				AudioPlayUtility.PlaySoundIndependently("UI_YunHeShan_JinZhanDou");
				UIManager.Instance.GlobalUIInputEnable("YunShanMapSceneController.HandleEvent", _1: false);
				Singleton<TimerManager>.Instance.Start(1f, () =>
				{
					UIManager.Instance.GlobalUIInputEnable("YunShanMapSceneController.HandleEvent", _1: true);
					if (EventOnHandleEvent != null)
					{
						EventOnHandleEvent(_1.EventId);
					}
				});
			}
			else if (EventOnHandleEvent != null)
			{
				EventOnHandleEvent(_1.EventId);
			}
			return true;
		}
		if (!_1)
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
