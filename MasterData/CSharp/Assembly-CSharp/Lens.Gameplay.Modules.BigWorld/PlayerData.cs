using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Gameplay.Modules.BigWorld.Core.Enum;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class PlayerData : AliveData
{
	private struct WalkModeOverride
	{
		public int handle;

		public bool onWalk;
	}

	private int m_controllingEntity = -1;

	public bool isMainPlayer;

	public int playerIndex;

	public bool doubleJump;

	public bool CatchCDBreakUpdate;

	private float m_catchCoolDown;

	private int m_maxSwitchEnergyPoint;

	private int m_extraSwitchEnergyPoint;

	private float m_switchEnergyRecoverTime;

	private float m_extraSwitchEnergyRecoverTimePercent;

	private Dictionary<int, HashSet<int>> playerSkillInputIgnores;

	private int playerSkillIgnoreHandle;

	private Dictionary<int, EventListHandler<bool>> m_playerSkillInputIgnoreCallbacks;

	private readonly List<WalkModeOverride> m_walkModeOverrides = new List<WalkModeOverride>();

	private int m_walkModeOverrideHandle = 1;

	private bool m_walkModeBeforeOverride;

	private bool m_playerWalkMoveLock;

	private Vector3 m_ridePosition = Vector3.zero;

	private List<int> m_DecryptPetEntityIDList;

	private List<long> m_tempAiPathList;

	private Action<Vector2> m_actionIgnoreCallback;

	private Vector2 m_axisIgnoreCallback;

	public EntityHandle controllingEntity
	{
		get
		{
			return EntityManager.GetEntity(m_controllingEntity);
		}
		set
		{
			EntityHandle entity = EntityManager.GetEntity(m_controllingEntity);
			if (entity != value)
			{
				if (m_walkModeOverrides.Count > 0)
				{
					ApplyWalkMode(entity, m_walkModeBeforeOverride);
				}
				if (value == null)
				{
					m_controllingEntity = -1;
				}
				else
				{
					m_controllingEntity = value.entity.data.entityId;
				}
				if (m_walkModeOverrides.Count > 0)
				{
					m_walkModeBeforeOverride = GetWalkMode(value);
					ApplyCurrentWalkModeOverride();
				}
			}
		}
	}

	public bool setDefaultListenerTransformation { get; set; }

	public List<EntityHandle> childEntities { get; set; } = new List<EntityHandle>();

	public EntityHandle mountEntity { get; private set; }

	public override TDUnit unitConfig
	{
		get
		{
			if (controllingEntity != null && controllingEntity.IsValid())
			{
				return ((AliveEntity)controllingEntity.entity).data.unitConfig;
			}
			return default;
		}
	}

	public int switchEnergyPoint { get; private set; }

	public bool isInSwitchCD { get; private set; }

	public float catchCdTime { get; private set; }

	public bool petIsShow { get; set; } = true;

	public float catchCoolDown => m_catchCoolDown;

	public float catchCd => BattleConfigManager.Data.catchCD / 10000;

	public float switchCDRemainTime { get; private set; }

	public MyVector2 playerMoveAxis { get; private set; }

	public Vector2 playerOriginMoveAxis { get; private set; }

	public int maxSwitchEnergyPoint => m_maxSwitchEnergyPoint + m_extraSwitchEnergyPoint;

	public float lastEnergyPointRecoverTime { get; private set; }

	public bool isInBattleSwtichState { get; private set; }

	public float lastEnterBattleTime { get; private set; }

	public float kiBoCostRecoverPer { get; set; }

	public int kiBoCostRecoverState { get; set; }

	public new bool onWalk
	{
		get
		{
			if (controllingEntity != null)
			{
				return ((AliveEntity)controllingEntity.entity).data.onWalk;
			}
			return false;
		}
	}

	public bool playerControl { get; private set; }

	public float switchEnergyRecoverTime => m_switchEnergyRecoverTime * (1f + m_extraSwitchEnergyRecoverTimePercent);

	public bool playerInStory { get; private set; }

	public bool playerMouseLock { get; private set; }

	public bool playerWalkMoveLock
	{
		get
		{
			if (!m_playerWalkMoveLock)
			{
				return m_walkModeOverrides.Count > 0;
			}
			return true;
		}
	}

	public bool playerWalkMoveManualLock => m_playerWalkMoveLock;

	public bool isAFK { get; private set; }

	public bool replaying { get; private set; }

	public Vector2 recordSkillDirection { get; private set; }

	public int obstacleCrossingCount { get; set; }

	public void UpdateCatchCoolDown(float _deltaTime)
	{
		if (!CatchCDBreakUpdate)
		{
			m_catchCoolDown -= _deltaTime;
			m_catchCoolDown = Mathf.Clamp(m_catchCoolDown, 0f, catchCd);
		}
	}

	public void SetSetCDTime()
	{
		m_catchCoolDown = catchCd;
	}

	public void SetReplaying(bool isReplaying)
	{
		replaying = isReplaying;
	}

	public void SetObstacleCrossingCount(int count)
	{
		obstacleCrossingCount = count;
	}

	public void AddDecryptPetEntityID(int entityID)
	{
		if (!m_DecryptPetEntityIDList.Contains(entityID))
		{
			m_DecryptPetEntityIDList.Add(entityID);
		}
	}

	public void RemoveDecryptPetEntityID(int entityID)
	{
		if (m_DecryptPetEntityIDList.Contains(entityID))
		{
			m_DecryptPetEntityIDList.Remove(entityID);
		}
	}

	public bool HaveDecryptPetEntity()
	{
		if (m_DecryptPetEntityIDList != null)
		{
			return m_DecryptPetEntityIDList.Count > 0;
		}
		return false;
	}

	public IEnumerable<int> GetDecryptPetEntityIDList()
	{
		return m_DecryptPetEntityIDList;
	}

	public PlayerData()
	{
		isInSwitchCD = false;
		isMainPlayer = false;
		m_maxSwitchEnergyPoint = 0;
		switchCDRemainTime = 0f;
		playerControl = true;
		playerInStory = false;
		playerSkillInputIgnores = new Dictionary<int, HashSet<int>>();
		m_playerSkillInputIgnoreCallbacks = new Dictionary<int, EventListHandler<bool>>();
		playerSkillIgnoreHandle = 1;
		playerMouseLock = false;
		m_playerWalkMoveLock = false;
		m_axisIgnoreCallback = Vector2.zero;
		m_DecryptPetEntityIDList = new List<int>();
		m_tempAiPathList = new List<long>();
		replaying = false;
		recordSkillDirection = Vector2.zero;
		isAFK = false;
	}

	public int AddPlayerSkillInputIgnore(EPlayerInputType type)
	{
		if (playerSkillInputIgnores.TryGetValue((int)type, out var value))
		{
			value.Add(playerSkillIgnoreHandle);
			if (value.Count == 1 && m_playerSkillInputIgnoreCallbacks.TryGetValue((int)type, out var value2))
			{
				value2.Invoke(value: true);
			}
		}
		else
		{
			playerSkillInputIgnores.Add((int)type, new HashSet<int> { playerSkillIgnoreHandle });
			if (m_playerSkillInputIgnoreCallbacks.TryGetValue((int)type, out var value3))
			{
				value3.Invoke(value: true);
			}
		}
		return playerSkillIgnoreHandle++;
	}

	public void RemovePlayerSkillInputIgnore(EPlayerInputType type, int handle)
	{
		if (!playerSkillInputIgnores.TryGetValue((int)type, out var value))
		{
			return;
		}
		value.Remove(handle);
		if (value.Count <= 0 && m_playerSkillInputIgnoreCallbacks.TryGetValue((int)type, out var value2))
		{
			value2.Invoke(value: false);
		}
		if (type == EPlayerInputType.ignoreMove)
		{
			if (playerOriginMoveAxis == Vector2.zero)
			{
				SetRemovePlayerSkillInputIgnoreCallback(null, Vector2.zero);
			}
			else
			{
				m_actionIgnoreCallback?.Invoke(m_axisIgnoreCallback);
			}
		}
	}

	public bool CanPlayerSkillInput(EPlayerInputType type)
	{
		if (playerSkillInputIgnores.TryGetValue((int)type, out var value))
		{
			return value.Count <= 0;
		}
		return true;
	}

	public List<string> GetSkillInputIgnoreDebugLines()
	{
		List<string> list = new List<string>();
		foreach (KeyValuePair<int, HashSet<int>> playerSkillInputIgnore in playerSkillInputIgnores)
		{
			if (playerSkillInputIgnore.Value.Count > 0)
			{
				list.Add($"{(EPlayerInputType)playerSkillInputIgnore.Key}x{playerSkillInputIgnore.Value.Count}");
			}
		}
		return list;
	}

	public void AddPlayerSkillInputIgnoreCallback(EPlayerInputType type, Action<bool> callback)
	{
		if (m_playerSkillInputIgnoreCallbacks.TryGetValue((int)type, out var value))
		{
			value.Add(callback);
			return;
		}
		EventListHandler<bool> eventListHandler = new EventListHandler<bool>();
		eventListHandler.Add(callback);
		m_playerSkillInputIgnoreCallbacks.Add((int)type, eventListHandler);
	}

	public void RemovePlayerSkillInputIgnoreCallback(EPlayerInputType type, Action<bool> callback)
	{
		if (m_playerSkillInputIgnoreCallbacks.TryGetValue((int)type, out var value))
		{
			value.Remove(callback);
		}
	}

	public void SetRemovePlayerSkillInputIgnoreCallback(Action<Vector2> callback, Vector2 axis)
	{
		m_actionIgnoreCallback = callback;
		m_axisIgnoreCallback = axis;
	}

	public void SetRemovePlayerSkillInputAxis(Vector2 axis)
	{
		m_axisIgnoreCallback = axis;
	}

	public void SetControllingEntity(EntityHandle handle)
	{
		controllingEntity = handle;
	}

	public void SetMountEntity(EntityHandle entity)
	{
		mountEntity = entity;
	}

	public void AddChildEntity(EntityHandle handle)
	{
		handle.entity.data.SetPlayerId(entityId);
		childEntities.Add(handle);
	}

	public void RemoveChildEntity(EntityHandle handle)
	{
		if (controllingEntity == handle)
		{
			controllingEntity = null;
		}
		childEntities.Remove(handle);
	}

	public void SetMaxSwitchEnergyPoint(int _maxSwitchEnergyPoint)
	{
		m_maxSwitchEnergyPoint = _maxSwitchEnergyPoint;
	}

	public void SetExtraSwitchEnergyPoint(int _extraSwitchEnergyPoint)
	{
		m_extraSwitchEnergyPoint = _extraSwitchEnergyPoint;
	}

	public void AddExtraSwitchEnergyPoint(int delta)
	{
		m_extraSwitchEnergyPoint += delta;
		ModifySwitchEnergyPoint(0);
	}

	public void SetSwitchEnergyRecoverTime(MyFloat _switchEnergyRecoverTime)
	{
		m_switchEnergyRecoverTime = _switchEnergyRecoverTime;
	}

	public void SetSwitchCDRemainTime(float time)
	{
		switchCDRemainTime = time;
	}

	public void SetIsInSwitchStateCD(bool isInCD)
	{
		if (isInSwitchCD != isInCD)
		{
			isInSwitchCD = isInCD;
			if (isInCD)
			{
				switchCDRemainTime = (float)BattleConfigManager.Data.switchStateTime * 0.001f;
			}
			SwitchHeroCDArgs switchHeroCDArgs = ClassManager.Get<SwitchHeroCDArgs>();
			switchHeroCDArgs.canSwitch = !isInSwitchCD;
			switchHeroCDArgs.controlEntityId = EntityManager.ControllingEntity.entity.data.entityId;
			EntityManager.MainPlayer.entity.DispatchUIEvent(EUIEventType.SwitchCD, switchHeroCDArgs);
		}
	}

	public void SetPlayerOriginMoveAxis(Vector2 value)
	{
		playerOriginMoveAxis = value;
	}

	public void SetPlayerMoveAxis(Vector2 value)
	{
		playerMoveAxis = new MyVector2(value.x, value.y);
		for (int i = 0; i < childEntities.Count; i++)
		{
			if (childEntities.get_Item(i) != null && childEntities.get_Item(i).IsValid())
			{
				if (m_controllingEntity == childEntities.get_Item(i).entity.data.entityId)
				{
					((AliveData)childEntities.get_Item(i).entity.data).characterControlProperty.SetMoveAxis(value);
				}
				else
				{
					((AliveData)childEntities.get_Item(i).entity.data).characterControlProperty.SetMoveAxis(Vector2.zero);
				}
			}
		}
	}

	public void SetExtraSwitchEnergyRecoverTimePrecent(MyFloat _extraSwitchEnergyRecoverTimePrecent)
	{
		m_extraSwitchEnergyRecoverTimePercent = _extraSwitchEnergyRecoverTimePrecent;
	}

	public void AddExtraSwitchEnergyRecoverTimePrecent(MyFloat delta)
	{
		m_extraSwitchEnergyRecoverTimePercent += delta;
	}

	public void ModifySwitchEnergyPoint(int delta)
	{
		int num = switchEnergyPoint;
		switchEnergyPoint = Mathf.Clamp(switchEnergyPoint + delta, 0, maxSwitchEnergyPoint);
		if (switchEnergyPoint != num)
		{
			EntityManager.GetEntity(entityId).entity.DispatchUIEvent(EUIEventType.SwitchEnergyChange, null);
		}
	}

	public void SetSwitchEnergyPoint(int _switchEnergyPoint)
	{
		switchEnergyPoint = _switchEnergyPoint;
	}

	public void SetLastEnergyPointRecoverTime(MyFloat _lastEnergyPointRecoverTime)
	{
		lastEnergyPointRecoverTime = _lastEnergyPointRecoverTime;
	}

	public void SetIsInBattleState(bool _isInBattleState)
	{
		isInBattleSwtichState = _isInBattleState;
	}

	public void SetLastEnterBattleTime(MyFloat _lastEnterBattleTime)
	{
		lastEnterBattleTime = _lastEnterBattleTime;
	}

	public void SetPlayerControl(bool isControl)
	{
		if (playerControl != isControl)
		{
			playerControl = isControl;
			playerMoveAxis = Vector2.zero;
		}
	}

	public void SetPlayerIndex(int id)
	{
		playerIndex = id;
	}

	public void SetPlayerInStory(bool inStory)
	{
		playerInStory = inStory;
	}

	public void SetRidePos(Vector3 pos)
	{
		m_ridePosition = pos;
	}

	public Vector3 GetRidePos()
	{
		return m_ridePosition;
	}

	public void SetPlayerMouseLock(bool isLock)
	{
		playerMouseLock = isLock;
	}

	public void SetPlayerWalkMoveLock(bool isLock)
	{
		m_playerWalkMoveLock = isLock;
	}

	public int AddWalkModeOverride(bool onWalk)
	{
		if (m_walkModeOverrides.Count == 0)
		{
			m_walkModeBeforeOverride = GetWalkMode(controllingEntity);
		}
		int num = m_walkModeOverrideHandle++;
		m_walkModeOverrides.Add(new WalkModeOverride
		{
			handle = num,
			onWalk = onWalk
		});
		ApplyCurrentWalkModeOverride();
		return num;
	}

	public void RemoveWalkModeOverride(int handle)
	{
		int num = -1;
		for (int i = 0; i < m_walkModeOverrides.Count; i++)
		{
			if (m_walkModeOverrides.get_Item(i).handle == handle)
			{
				num = i;
				break;
			}
		}
		if (num >= 0)
		{
			m_walkModeOverrides.RemoveAt(num);
			if (m_walkModeOverrides.Count == 0)
			{
				ApplyWalkMode(controllingEntity, m_walkModeBeforeOverride);
			}
			else
			{
				ApplyCurrentWalkModeOverride();
			}
		}
	}

	public bool HasWalkModeOverride(int handle)
	{
		for (int i = 0; i < m_walkModeOverrides.Count; i++)
		{
			if (m_walkModeOverrides.get_Item(i).handle == handle)
			{
				return true;
			}
		}
		return false;
	}

	private void ApplyCurrentWalkModeOverride()
	{
		if (m_walkModeOverrides.Count != 0)
		{
			ApplyWalkMode(controllingEntity, m_walkModeOverrides.get_Item(m_walkModeOverrides.Count - 1).onWalk);
		}
	}

	private static void ApplyWalkMode(EntityHandle handle, bool onWalk)
	{
		if (handle != null && handle.IsValid() && handle.entity is AliveEntity { data: not null } aliveEntity && aliveEntity.data.entityType != EEntityType.Mount)
		{
			if (aliveEntity.data.onWalk != onWalk)
			{
				aliveEntity.data.onWalk = onWalk;
				ExternalManager.DispatchEvent(EExternalEventType.PlayerWalkRunStatusChange);
			}
			aliveEntity.data.animator?.SetBool(AnimParamHash.Walk, onWalk);
		}
	}

	private static bool GetWalkMode(EntityHandle handle)
	{
		if (handle == null || !handle.IsValid())
		{
			return false;
		}
		if (handle.entity is AliveEntity { data: not null } aliveEntity)
		{
			return aliveEntity.data.onWalk;
		}
		return false;
	}

	public void SetOnWalk(bool onWalk)
	{
		if (m_walkModeOverrides.Count > 0)
		{
			AliveEntity obj = controllingEntity?.entity as AliveEntity;
			if (obj != null && obj.data?.entityType == EEntityType.Mount)
			{
				return;
			}
			onWalk = m_walkModeOverrides.get_Item(m_walkModeOverrides.Count - 1).onWalk;
		}
		if (controllingEntity?.entity?.data != null && ((AliveData)controllingEntity.entity.data).onWalk != onWalk)
		{
			((AliveData)controllingEntity.entity.data).onWalk = onWalk;
			ExternalManager.DispatchEvent(EExternalEventType.PlayerWalkRunStatusChange);
		}
	}

	public void SetPlayerCamp(ECampType type)
	{
		SetCampType(type);
		for (int i = 0; i < childEntities.Count; i++)
		{
			childEntities.get_Item(i).entity.data.SetCampType(type);
		}
	}

	public override void SetPlayerNetworkState(EPlayerNetworkState state)
	{
		for (int i = 0; i < childEntities.Count; i++)
		{
			((AliveData)controllingEntity.entity.data).SetPlayerNetworkState(state);
		}
		base.SetPlayerNetworkState(state);
	}

	public void AddTempAiPath(long hashCode)
	{
		if (!m_tempAiPathList.Contains(hashCode))
		{
			m_tempAiPathList.Add(hashCode);
		}
	}

	public List<long> GetTempAiPathList()
	{
		return m_tempAiPathList;
	}

	public void SetRecordSkillDirections(Vector2 dir)
	{
		recordSkillDirection = dir;
	}

	public Vector2 GetRecordSkillDirections()
	{
		return recordSkillDirection;
	}

	public void SetIsAFK(bool value)
	{
		isAFK = value;
		if (!value)
		{
			SetPlayerMoveAxis(Vector2.zero);
		}
	}

	public override void OnReset()
	{
		m_switchEnergyRecoverTime = 0f;
		m_extraSwitchEnergyRecoverTimePercent = 0f;
		m_maxSwitchEnergyPoint = 0;
		switchCDRemainTime = 0f;
		isMainPlayer = false;
		isInBattleSwtichState = false;
		lastEnterBattleTime = 0f;
		playerIndex = 0;
		switchEnergyPoint = 0;
		lastEnergyPointRecoverTime = MyFloat.Zero;
		playerControl = false;
		playerInStory = false;
		isInSwitchCD = false;
		replaying = false;
		playerSkillInputIgnores.Clear();
		m_playerSkillInputIgnoreCallbacks.Clear();
		playerMouseLock = false;
		m_playerWalkMoveLock = false;
		if (m_walkModeOverrides.Count > 0)
		{
			ApplyWalkMode(controllingEntity, m_walkModeBeforeOverride);
		}
		m_walkModeOverrides.Clear();
		m_walkModeBeforeOverride = false;
		m_axisIgnoreCallback = Vector2.zero;
		m_DecryptPetEntityIDList?.Clear();
		m_tempAiPathList?.Clear();
		recordSkillDirection = Vector2.zero;
		isAFK = false;
		m_controllingEntity = -1;
		childEntities.Clear();
		mountEntity = null;
		doubleJump = false;
		setDefaultListenerTransformation = false;
		CatchCDBreakUpdate = false;
		m_catchCoolDown = 0f;
		petIsShow = true;
		m_extraSwitchEnergyPoint = 0;
		catchCdTime = 0f;
		playerMoveAxis = MyVector2.zero;
		playerOriginMoveAxis = Vector2.zero;
		m_ridePosition = Vector3.zero;
		m_actionIgnoreCallback = null;
		playerSkillIgnoreHandle = 0;
		obstacleCrossingCount = 0;
		kiBoCostRecoverPer = 0f;
		kiBoCostRecoverState = 0;
		base.OnReset();
	}
}
