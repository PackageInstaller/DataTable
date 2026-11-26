using System;
using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Graph.Blueprint;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.World.WorldInteract;
using Lens.Framework;
using Lens.Framework.Extension;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.WorldPlayable.Charmdoor;

public class CharmdoorModule : IPlayableModule, IClass
{
	private PlayableUnit _playableUnit;

	private Dictionary<int, ECharmState> m_CharmStates;

	private int m_DoorId;

	private EDoorState m_DoorState;

	private bool m_IsActive;

	private InteractData m_PickupCharmInteractData;

	private InteractData m_DeliverCharmInteractData;

	private List<Vector3> m_CharmFollowOffsets;

	private int m_FlyCompleteCount;

	private static readonly Vector3[] DefaultCharmFollowOffsets = new Vector3[2]
	{
		new Vector3(-0.4f, 1.2f, -0.5f),
		new Vector3(0.4f, 1.2f, -0.5f)
	};

	private List<int> m_HoldOrder = new List<int>();

	public bool isUnique { get; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	PlayableUnit IPlayableModule.playableUnit
	{
		get
		{
			return _playableUnit;
		}
		set
		{
			_playableUnit = value;
		}
	}

	public event Action<CharmdoorOpResult> OnPickupCharm;

	public event Action<CharmdoorOpResult> OnDeliverCharm;

	public event Action<CharmdoorOpResult> OnDoorOpen;

	public void RegisterOnStartEvent(Action<IPlayableModule> cb)
	{
	}

	public void UnregisterOnStartEvent(Action<IPlayableModule> cb)
	{
	}

	public void RegisterOnStopEvent(Action<IPlayableModule, bool> cb)
	{
	}

	public void UnregisterOnStopEvent(Action<IPlayableModule, bool> cb)
	{
	}

	public void OnCreate()
	{
		m_CharmStates = new Dictionary<int, ECharmState>();
	}

	public void OnPlayableStart()
	{
	}

	public void OnPlayableStop()
	{
	}

	public void OnReset()
	{
		m_IsActive = false;
		if (m_CharmStates != null)
		{
			foreach (int item in m_CharmStates.Keys.ToList())
			{
				CleanupCharmComponents(item);
			}
		}
		m_CharmStates = null;
		m_DoorId = 0;
		m_DoorState = EDoorState.Locked;
		m_HoldOrder.Clear();
		EventAdapter<EBattleEvents>.instance.Cancel(EBattleEvents.BattleStateChange, OnBattleStateChanged);
		OnPickupCharm = null;
		OnDeliverCharm = null;
		OnDoorOpen = null;
	}

	private void CleanupCharmComponents(int charmId)
	{
		if (TryGetEntity(charmId, out var entity))
		{
			FollowTargetObject component = entity.entity.data.transform.gameObject.GetComponent<FollowTargetObject>();
			if (component != null)
			{
				component.Reset();
				UnityEngine.Object.Destroy(component);
			}
		}
	}

	public void Init(List<Vector3> charmFollowOffsets = null)
	{
		m_CharmFollowOffsets = charmFollowOffsets;
		foreach (KeyValuePair<int, PlayableObjectBase> item in _playableUnit.playableObjectDic)
		{
			string tag = item.Value.tag;
			if (!(tag == "fz"))
			{
				if (tag == "door")
				{
					m_DoorId = item.Key;
					m_DoorState = EDoorState.Locked;
				}
			}
			else
			{
				m_CharmStates.set_Item(item.Key, ECharmState.Idle);
			}
		}
		RegisterAllObjectInstanceCallbacks();
		EventAdapter<EBattleEvents>.instance.Cancel(EBattleEvents.BattleStateChange, OnBattleStateChanged);
		EventAdapter<EBattleEvents>.instance.Listen(EBattleEvents.BattleStateChange, OnBattleStateChanged);
		m_IsActive = true;
	}

	public void InitInteractData(InteractData pickupCharm, InteractData deliverCharm)
	{
		m_PickupCharmInteractData = pickupCharm;
		m_DeliverCharmInteractData = deliverCharm;
		RefreshAllInteracts();
	}

	public int GetDeliveredCount()
	{
		if (m_CharmStates == null)
		{
			return 0;
		}
		int num = 0;
		foreach (KeyValuePair<int, ECharmState> charmState in m_CharmStates)
		{
			if (charmState.Value == ECharmState.Delivered)
			{
				num++;
			}
		}
		return num;
	}

	public int GetTotalCharmCount()
	{
		return m_CharmStates?.Count ?? 0;
	}

	public bool AnyCharmHold()
	{
		if (m_CharmStates == null)
		{
			return false;
		}
		foreach (KeyValuePair<int, ECharmState> charmState in m_CharmStates)
		{
			if (charmState.Value == ECharmState.Hold)
			{
				return true;
			}
		}
		return false;
	}

	public bool AllCharmsDelivered()
	{
		if (m_CharmStates == null)
		{
			return false;
		}
		foreach (KeyValuePair<int, ECharmState> charmState in m_CharmStates)
		{
			if (charmState.Value != ECharmState.Delivered)
			{
				return false;
			}
		}
		return true;
	}

	public void ExecPickupCharm(int charmId)
	{
		if (!m_CharmStates.ContainsKey(charmId))
		{
			MJLog.LogError("符咒机关获取符咒错误，charmId: {0}", charmId, ELogModule.Playable);
			return;
		}
		m_CharmStates.set_Item(charmId, ECharmState.Hold);
		RefreshAllInteracts();
		if (!TryGetEntity(charmId, out var entity))
		{
			return;
		}
		CharmdoorOpResult obj = new CharmdoorOpResult
		{
			entityId = entity.GetData<AliveData>().entityId,
			charmId = charmId,
			doorId = m_DoorId,
			deliveredCount = GetDeliveredCount(),
			totalCount = GetTotalCharmCount(),
			allDelivered = false
		};
		OnPickupCharm?.Invoke(obj);
		GameObject gameObject = entity.entity.data.transform.gameObject;
		EntityHandle playerEntity = EntityManager.ControllingEntity;
		int holdCharmIndex = GetHoldCharmIndex(charmId);
		Vector3 offset = GetCharmFollowOffset(holdCharmIndex);
		FollowTargetObject follow = gameObject.GetOrAddComponent<FollowTargetObject>();
		follow.StartFlyAndFollow(playerEntity, offset, 0.5f, 0.4f, () =>
		{
			if (m_IsActive)
			{
				follow.InitFollowTargetObject(playerEntity, "", useDoTweenFloat: true, offset, Vector3.zero, 0f, usingMainControlEntity: true);
			}
		}, 0f, usingMainControlEntity: true);
	}

	public void ExecDeliverCharm(int doorId)
	{
		List<int> list = FindAllHoldCharmIds();
		if (list.Count == 0)
		{
			MJLog.LogError("符咒机关交付符咒失败，没有持有中的符咒", ELogModule.Playable);
			return;
		}
		m_FlyCompleteCount = 0;
		Vector3 doorWorldPos = Vector3.zero;
		int entityId = 0;
		if (TryGetEntity(doorId, out var entity))
		{
			entityId = entity.GetData<AliveData>().entityId;
			Transform transform = entity.entity.data.transform.gameObject.transform;
			doorWorldPos = transform.position + transform.forward * 1f;
		}
		foreach (int item in list)
		{
			m_CharmStates.set_Item(item, ECharmState.Delivered);
			ResetCharmFollowTarget(item);
		}
		int deliveredCount = GetDeliveredCount();
		int totalCharmCount = GetTotalCharmCount();
		bool flag = deliveredCount >= totalCharmCount;
		foreach (int item2 in list)
		{
			FlyCharmToDoor(item2, doorWorldPos, flag, doorId, deliveredCount, totalCharmCount, entityId, list.Count);
		}
		RefreshAllInteracts();
		if (flag)
		{
			m_DoorState = EDoorState.Opened;
		}
	}

	private void FlyCharmToDoor(int charmId, Vector3 doorWorldPos, bool allDone, int doorId, int delivered, int total, int entityId, int flyCount)
	{
		if (!TryGetEntity(charmId, out var entity))
		{
			SetCharmVisible(charmId, visible: false);
			OnFlyToDoorComplete(allDone, doorId, delivered, total, entityId, flyCount);
			return;
		}
		FollowTargetObject orAddComponent = entity.entity.data.transform.gameObject.GetOrAddComponent<FollowTargetObject>();
		orAddComponent.Reset();
		orAddComponent.StartFly(doorWorldPos, 0.8f, 1f, () =>
		{
			if (m_IsActive)
			{
				SetCharmVisible(charmId, visible: false);
				CharmdoorOpResult obj = new CharmdoorOpResult
				{
					entityId = entityId,
					charmId = charmId,
					doorId = doorId,
					deliveredCount = delivered,
					totalCount = total,
					allDelivered = allDone
				};
				OnDeliverCharm?.Invoke(obj);
				OnFlyToDoorComplete(allDone, doorId, delivered, total, entityId, flyCount);
			}
		});
	}

	private void OnFlyToDoorComplete(bool allDone, int doorId, int delivered, int total, int entityId, int flyCount)
	{
		m_FlyCompleteCount++;
		if (allDone && m_FlyCompleteCount >= flyCount)
		{
			m_FlyCompleteCount = 0;
			SetDoorVisible(visible: false);
			CharmdoorOpResult obj = new CharmdoorOpResult
			{
				entityId = entityId,
				charmId = 0,
				doorId = doorId,
				deliveredCount = delivered,
				totalCount = total,
				allDelivered = true
			};
			OnDoorOpen?.Invoke(obj);
		}
	}

	private List<int> FindAllHoldCharmIds()
	{
		List<int> list = new List<int>();
		if (m_CharmStates == null)
		{
			return list;
		}
		foreach (KeyValuePair<int, ECharmState> charmState in m_CharmStates)
		{
			if (charmState.Value == ECharmState.Hold)
			{
				list.Add(charmState.Key);
			}
		}
		return list;
	}

	private int GetHoldCharmIndex(int charmId)
	{
		if (!m_HoldOrder.Contains(charmId))
		{
			m_HoldOrder.Add(charmId);
		}
		return m_HoldOrder.IndexOf(charmId);
	}

	private Vector3 GetCharmFollowOffset(int holdIndex)
	{
		if (m_CharmFollowOffsets != null && holdIndex >= 0 && holdIndex < m_CharmFollowOffsets.Count)
		{
			return m_CharmFollowOffsets.get_Item(holdIndex);
		}
		if (holdIndex >= 0 && holdIndex < DefaultCharmFollowOffsets.Length)
		{
			return DefaultCharmFollowOffsets[holdIndex];
		}
		return new Vector3(0.4f * (float)((holdIndex % 2 != 0) ? 1 : (-1)), 1.2f, -0.5f);
	}

	private void SetCharmVisible(int charmId, bool visible)
	{
		if (TryGetEntity(charmId, out var entity))
		{
			entity.entity.SetVisible(visible);
		}
	}

	private void SetDoorVisible(bool visible)
	{
		if (m_DoorId != 0 && TryGetEntity(m_DoorId, out var entity))
		{
			entity.entity.SetVisible(visible);
		}
	}

	public void ResetCharmFollowTarget(int charmId)
	{
		if (TryGetEntity(charmId, out var entity))
		{
			FollowTargetObject component = entity.entity.data.transform.gameObject.GetComponent<FollowTargetObject>();
			if (component != null)
			{
				component.Reset();
				UnityEngine.Object.Destroy(component);
			}
		}
	}

	private void OnBattleStateChanged(EBattleEvents id, VarList args)
	{
		if (id == EBattleEvents.BattleStateChange && args != null && args.GetInt(3) == 0)
		{
			switch ((EBattleFieldState)args.GetInt(1))
			{
			case EBattleFieldState.EnterState:
			case EBattleFieldState.StartState:
				SetAllHoldCharmsVisible(visible: false);
				break;
			case EBattleFieldState.ForceOutState:
			case EBattleFieldState.FinishState:
				SetAllHoldCharmsVisible(visible: true);
				break;
			}
		}
	}

	private void SetAllHoldCharmsVisible(bool visible)
	{
		if (m_CharmStates == null)
		{
			return;
		}
		foreach (KeyValuePair<int, ECharmState> charmState in m_CharmStates)
		{
			if (charmState.Value == ECharmState.Hold)
			{
				SetCharmVisible(charmState.Key, visible);
			}
		}
	}

	public bool TryGetEntity(int objId, out EntityHandle entity)
	{
		if (!_playableUnit.TryGetPlayableObject(objId, out var target))
		{
			entity = null;
			MJLog.LogError("符咒机关获取对象错误，objId: {0}", objId, ELogModule.Playable);
			return false;
		}
		return target.TryGetWorldEntity(out entity);
	}

	public void RegisterAllObjectInstanceCallbacks()
	{
		foreach (KeyValuePair<int, PlayableObjectBase> item in _playableUnit.playableObjectDic)
		{
			item.Value.RegisterInstanceCreateCallback(OnObjectInstanceCreated, invokeCallbackIfCreated: true);
		}
	}

	private void OnObjectInstanceCreated(AzurUnitInstanceComponentBase instanceComp)
	{
		if (!m_IsActive)
		{
			return;
		}
		PlayableObjectSpawner belongObject = instanceComp.belongObject;
		if (belongObject != null)
		{
			int id = belongObject.id;
			if (!belongObject.TryGetWorldEntity(out var _))
			{
				MJLog.LogError("符咒机关实体创建错误，找不到对应entity，objId: {0}", id, ELogModule.Playable);
			}
			else if (belongObject.tag == "fz" || belongObject.tag == "door")
			{
				RefreshInteract(id);
			}
		}
	}

	public void RefreshInteract(int objId)
	{
		if (!_playableUnit.TryGetPlayableObject(objId, out var target) || target == null)
		{
			return;
		}
		if (target.TryGetWorldEntity(out var entityHandle))
		{
			GameObject gameObject = entityHandle.GetEntity<AliveEntity>().transform.gameObject;
			AzurWorld.InteractMgr.RemoveMonoInteractComponent(gameObject);
		}
		string tag = target.tag;
		if (!(tag == "fz"))
		{
			if (tag == "door")
			{
				RefreshDoorInteract(objId, target);
			}
		}
		else
		{
			RefreshCharmInteract(objId, target);
		}
	}

	public void RefreshAllInteracts()
	{
		foreach (KeyValuePair<int, PlayableObjectBase> item in _playableUnit.playableObjectDic)
		{
			if (item.Value.tag == "fz" || item.Value.tag == "door")
			{
				RefreshInteract(item.Key);
			}
		}
	}

	private void RefreshCharmInteract(int objId, PlayableObjectBase obj)
	{
		if (m_PickupCharmInteractData != null && m_CharmStates.TryGetValue(objId, out var value) && value == ECharmState.Idle && obj.TryGetWorldEntity(out var entityHandle))
		{
			GameObject gameObject = entityHandle.GetEntity<AliveEntity>().transform.gameObject;
			AddInteractByData(gameObject, entityHandle, m_PickupCharmInteractData)?.SetInteractionAction(() =>
			{
				ExecPickupCharm(objId);
			});
		}
	}

	private void RefreshDoorInteract(int objId, PlayableObjectBase obj)
	{
		if (m_DeliverCharmInteractData != null && m_DoorState != EDoorState.Opened && AnyCharmHold() && obj.TryGetWorldEntity(out var entityHandle))
		{
			GameObject gameObject = entityHandle.GetEntity<AliveEntity>().transform.gameObject;
			AddInteractByData(gameObject, entityHandle, m_DeliverCharmInteractData)?.SetInteractionAction(() =>
			{
				ExecDeliverCharm(objId);
			});
		}
	}

	private WorldInteractObject AddInteractByData(GameObject go, EntityHandle entityHandle, InteractData data)
	{
		if (data == null)
		{
			return null;
		}
		int value = data.id.value;
		if (value <= 0)
		{
			return null;
		}
		string param = string.Empty;
		List<List<string>> overrideParams = data.overrideParams;
		if (overrideParams != null && overrideParams.Count > 0)
		{
			param = overrideParams.get_Item(0).SafeGetDataSlient(0);
		}
		WorldInteractObject worldInteractObject = AzurWorld.InteractMgr.AddMonoInteractByConfigId(go, value, entityHandle, param);
		if (worldInteractObject == null)
		{
			return null;
		}
		WorldInteractData data2 = worldInteractObject.GetData();
		if (!string.IsNullOrEmpty(data.btnName.value))
		{
			TDWords data3 = TDWordsTable.GetData(data.btnName.value);
			if (data3 != null)
			{
				data2.SetLangString(data3.words);
			}
			else
			{
				data2.SetCustomBtnName(data.btnName.value);
			}
		}
		if (!string.IsNullOrEmpty(data.btnIcon.value))
		{
			data2.OverrideBtnIcon = data.btnIcon.value;
		}
		data2.playAnimation = data.playAnim.value;
		AzurWorld.InteractHudMgr.RemoveRelatedHUD(worldInteractObject.GetSID());
		if (data.range.value > 0.01f)
		{
			worldInteractObject.UpdateCheckRange(data.range.value);
		}
		return worldInteractObject;
	}
}
