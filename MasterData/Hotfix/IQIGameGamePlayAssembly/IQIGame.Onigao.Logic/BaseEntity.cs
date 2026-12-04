using System;
using System.Collections.Generic;
using System.Text;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using NetProtocol.Enum;

namespace IQIGame.Onigao.Logic;

public abstract class BaseEntity : BaseLevelFunctionHost, IBehaviourSubject, IFixedQuadTreeObject, IFixedBVHObject2D, ICFSMEntity
{
	protected LgLevelNavigator _navigator;

	protected Dictionary<EntityOccupationStatus, BaseEntity> _interactingEntityMap;

	protected Dictionary<EntityDynamicPropertyType, IEntityDynamicProperty> _dynamicProps;

	private Dictionary<EntityOccupationStatus, int> _occupationStatus;

	private Dictionary<EntityOccupationStatus, object> _occupationStatusObj;

	private Dictionary<Type, LogicBaseEntityComponent> _components = new Dictionary<Type, LogicBaseEntityComponent>();

	private List<LogicBaseEntityComponent> _tempComponents = new List<LogicBaseEntityComponent>();

	protected LevelRegion _region;

	protected bool _isSystemPauseBehav;

	public int id { get; protected set; }

	public Vector3Logic position { get; protected set; }

	public bool isActive { get; protected set; }

	public virtual bool isAvailable
	{
		get
		{
			if (!isRemoved)
			{
				return isActive;
			}
			return false;
		}
	}

	public virtual bool isBehavTreeActive => isAvailable;

	public virtual bool isFsmAvailable => isAvailable;

	public Vector3Logic dir
	{
		get
		{
			if (!(dirUnnormalized == Vector3Logic.zero))
			{
				return dirUnnormalized.normalized;
			}
			return Vector3Logic.forward;
		}
	}

	public Vector3Logic dirUnnormalized { get; set; }

	public Vector2Logic quadTreePos { get; set; }

	public FixedBVHBounds2D bvhBounds { get; set; }

	public uint bvhQueryId { get; set; }

	public IBehaviourAgent agent { get; set; }

	public bool isOccupied
	{
		get
		{
			if (_occupationStatus != null)
			{
				return _occupationStatus.Count > 0;
			}
			return false;
		}
	}

	public uint ObstacleId { get; set; }

	public LgLevelNavigator navigator
	{
		get
		{
			if (_navigator == null)
			{
				_navigator = AddComponent<LgLevelNavigator>();
			}
			return _navigator;
		}
	}

	public bool isRemoved { get; set; }

	public string behaviourName { get; protected set; }

	public string stateMachineName { get; protected set; }

	public string behavScriptName { get; protected set; }

	public int defaultMoveSpeed { get; protected set; }

	public int defaultChaseSpeed { get; protected set; }

	public float buffSpeedRatio
	{
		get
		{
			if (_buffManager != null)
			{
				return _buffManager.CalcSpeedRatio();
			}
			return 1f;
		}
	}

	public int moveSpeed => (int)((float)defaultMoveSpeed * buffSpeedRatio);

	public int chaseSpeed => (int)((float)defaultChaseSpeed * buffSpeedRatio);

	public abstract bool isNavAgent { get; }

	public override LevelRegion region => _region;

	protected void InnerInit(int id, LevelRegion region, Vector3Int position, bool isActive, bool isRemoved, Vector3Int initDirEuler)
	{
		this.id = id;
		_region = region;
		this.position = position;
		this.isActive = isActive;
		this.isRemoved = isRemoved;
		dirUnnormalized = Vector3Logic.EulerXyToDirection(initDirEuler);
		defaultMoveSpeed = 150;
		defaultChaseSpeed = defaultMoveSpeed;
	}

	public virtual void LogicOnUpdate()
	{
		if (!isAvailable)
		{
			return;
		}
		if (_components.Count > 0)
		{
			try
			{
				foreach (KeyValuePair<Type, LogicBaseEntityComponent> component in _components)
				{
					_tempComponents.Add(component.Value);
				}
				foreach (LogicBaseEntityComponent tempComponent in _tempComponents)
				{
					if (!tempComponent.isReleased)
					{
						tempComponent.LogicOnUpdate();
					}
				}
			}
			catch (Exception e)
			{
				LogicLog.LogException(e);
			}
			finally
			{
				_tempComponents.Clear();
			}
		}
		_buffManager?.LogicOnUpdate();
	}

	public T AddComponent<T>() where T : LogicBaseEntityComponent, new()
	{
		Type typeFromHandle = typeof(T);
		if (_components.ContainsKey(typeFromHandle))
		{
			LogicLog.LogError("不允许重复添加组件：" + typeFromHandle.Name);
			return null;
		}
		T val = ClassPool.Get<T>();
		val.OnInit(this);
		_components.Add(typeFromHandle, val);
		return val;
	}

	public void RemoveComponent<T>() where T : LogicBaseEntityComponent
	{
		Type typeFromHandle = typeof(T);
		if (_components.Remove(typeFromHandle, out var value))
		{
			value.StopComponentBehav();
			ClassPool.PutAutoType(value);
		}
		if (typeFromHandle == typeof(LgLevelNavigator))
		{
			_navigator = null;
		}
	}

	public T GetComponent<T>() where T : LogicBaseEntityComponent
	{
		if (_components.TryGetValue(typeof(T), out var value))
		{
			return (T)value;
		}
		return null;
	}

	public void GetInterruptibleComponents(List<IInterruptibleComponent> result)
	{
		foreach (KeyValuePair<Type, LogicBaseEntityComponent> component in _components)
		{
			LogicBaseEntityComponent value = component.Value;
			if (value is IInterruptibleComponent)
			{
				result.Add((IInterruptibleComponent)value);
			}
		}
	}

	public virtual bool SetActive(bool isActive)
	{
		if (this.isActive == isActive)
		{
			return false;
		}
		this.isActive = isActive;
		return true;
	}

	public virtual bool MoveInNavMeshAndSync(Vector3Logic position, Vector3Logic? predictedPos, float speedRatio, EntityMoveDirType dirType = EntityMoveDirType.KeepVertical)
	{
		return MoveInNavMeshAndSync(null, position, predictedPos, speedRatio, dirType);
	}

	public virtual bool MoveInNavMeshAndSync(LevelPlayer player, Vector3Logic position, Vector3Logic? predictedPos, float speedRatio, EntityMoveDirType dirType = EntityMoveDirType.KeepVertical)
	{
		bool flag = InnerMoveInNavMesh(position, dirType);
		if (flag)
		{
			Vector3Logic pathPoint = ((!predictedPos.HasValue) ? this.position : predictedPos.Value);
			region.NotifySyncMove(player, LevelMoveReason.Move, LevelEntityType.Normal, this, this.position, pathPoint, null, speedRatio, dirType);
		}
		return flag;
	}

	protected bool InnerMoveInNavMesh(Vector3Logic position, EntityMoveDirType dirType)
	{
		bool flag = false;
		if (region.terrain.TryMove(this.position, position, out var realEndPos))
		{
			if (isNavAgent)
			{
				if (region.terrain.SetAgentPos(ObstacleId, realEndPos))
				{
					flag = true;
				}
			}
			else
			{
				flag = true;
			}
		}
		if (flag)
		{
			UpdateMove(realEndPos, dirType);
		}
		return flag;
	}

	protected virtual bool TeleportInNavMesh(Vector3Logic targetPoint)
	{
		bool flag = false;
		int num = 1;
		if (region.terrain.FindNearestPoint(targetPoint, out var realEndPos))
		{
			num = 2;
			if (isNavAgent)
			{
				if (region.terrain.SetAgentPos(ObstacleId, realEndPos))
				{
					flag = true;
					num = 0;
				}
			}
			else
			{
				flag = true;
				num = 0;
			}
		}
		if (flag)
		{
			UpdateMove(realEndPos, EntityMoveDirType.KeepRotation);
			Vector3Logic vector3Logic = targetPoint;
			string text = vector3Logic.ToString();
			vector3Logic = realEndPos;
			LogicLog.Log("传送成功，需求目标点：" + text + "实际目标点：" + vector3Logic.ToString());
		}
		else
		{
			LogicLog.LogError(string.Format("CfgRegionInstance={0}, 传送失败，目标点：{1}，{2}", region.CfgRegionInstance.Id, targetPoint, num switch
			{
				2 => (object)"移动阻挡Agent失败", 
				1 => "目标点附近没有找到可行走区域", 
				_ => "Unknown", 
			}));
		}
		return flag;
	}

	public virtual bool UpdateMove(Vector3Logic position, EntityMoveDirType dirType = EntityMoveDirType.KeepVertical)
	{
		if (this.position == position)
		{
			return false;
		}
		switch (dirType)
		{
		case EntityMoveDirType.KeepVertical:
		{
			Vector3Logic vector3Logic = position - this.position;
			vector3Logic.y = 0f;
			dirUnnormalized = vector3Logic;
			break;
		}
		case EntityMoveDirType.Free:
			dirUnnormalized = position - this.position;
			break;
		}
		this.position = position;
		return true;
	}

	public virtual void OccupiedBy(EntityOccupationStatus status, int param, object objParam, BaseEntity interactingEntity, bool pauseOtherActionIfCan)
	{
		_occupationStatus = _occupationStatus ?? new Dictionary<EntityOccupationStatus, int>();
		_occupationStatus.set_Item(status, param);
		if (objParam != null)
		{
			_occupationStatusObj = _occupationStatusObj ?? new Dictionary<EntityOccupationStatus, object>();
			_occupationStatusObj.set_Item(status, objParam);
		}
		_interactingEntityMap = _interactingEntityMap ?? new Dictionary<EntityOccupationStatus, BaseEntity>();
		_interactingEntityMap.set_Item(status, interactingEntity);
		if (pauseOtherActionIfCan && IsSoloOccupationStatus(status))
		{
			PauseOrResumeInterruptibleActions(isPause: true);
		}
	}

	public void OccupiedBy(EntityOccupationStatus status, object objParam, BaseEntity interactingEntity, bool pauseOtherActionIfCan)
	{
		OccupiedBy(status, 0, objParam, interactingEntity, pauseOtherActionIfCan);
	}

	public void OccupiedBy(EntityOccupationStatus status, int param, BaseEntity interactingEntity, bool pauseOtherActionIfCan)
	{
		OccupiedBy(status, param, null, interactingEntity, pauseOtherActionIfCan);
	}

	public void OccupiedBy(EntityOccupationStatus status, object objParam, BaseEntity interactingEntity)
	{
		OccupiedBy(status, 0, objParam, interactingEntity, pauseOtherActionIfCan: true);
	}

	public void OccupiedBy(EntityOccupationStatus status, int param, BaseEntity interactingEntity)
	{
		OccupiedBy(status, param, null, interactingEntity, pauseOtherActionIfCan: true);
	}

	public void OccupiedBy(EntityOccupationStatus status, object objParam)
	{
		OccupiedBy(status, 0, objParam, null, pauseOtherActionIfCan: true);
	}

	public void OccupiedBy(EntityOccupationStatus status, int param)
	{
		OccupiedBy(status, param, null, null, pauseOtherActionIfCan: true);
	}

	public void OccupiedBy(EntityOccupationStatus status)
	{
		OccupiedBy(status, 0, null, null, pauseOtherActionIfCan: true);
	}

	private bool IsSoloOccupationStatus(EntityOccupationStatus status)
	{
		return status == EntityOccupationStatus.SpeechBubble;
	}

	private void PauseOrResumeInterruptibleActions(bool isPause)
	{
		List<IInterruptibleComponent> list = ListPool<IInterruptibleComponent>.Get();
		GetInterruptibleComponents(list);
		for (int i = 0; i < list.Count; i++)
		{
			if (isPause)
			{
				list.get_Item(i).Pause();
			}
			else
			{
				list.get_Item(i).Resume();
			}
		}
		ListPool<IInterruptibleComponent>.Put(list);
	}

	public virtual void ReleaseOccupation(EntityOccupationStatus status)
	{
		if (_occupationStatus != null)
		{
			bool flag = _occupationStatus.Remove(status);
			_occupationStatusObj?.Remove(status);
			_interactingEntityMap.Remove(status);
			if (flag && IsSoloOccupationStatus(status))
			{
				PauseOrResumeInterruptibleActions(isPause: false);
			}
		}
	}

	public bool TryGetOccupation(EntityOccupationStatus status, out int value)
	{
		if (!isOccupied)
		{
			value = 0;
			return false;
		}
		return _occupationStatus.TryGetValue(status, out value);
	}

	public bool TryGetOccupation(EntityOccupationStatus status, out object value)
	{
		if (!isOccupied)
		{
			value = null;
			return false;
		}
		if (_occupationStatusObj == null)
		{
			value = null;
			return true;
		}
		return _occupationStatusObj.TryGetValue(status, out value);
	}

	public bool IsInOccupation(EntityOccupationStatus status)
	{
		if (!isOccupied)
		{
			return false;
		}
		return _occupationStatus.ContainsKey(status);
	}

	public BaseEntity GetInteractingEntity(EntityOccupationStatus status)
	{
		if (_interactingEntityMap == null)
		{
			return null;
		}
		if (_interactingEntityMap.TryGetValue(status, out var value))
		{
			return value;
		}
		return null;
	}

	public BaseEntity GetAnyInteractingEntity()
	{
		if (_interactingEntityMap == null)
		{
			return null;
		}
		foreach (KeyValuePair<EntityOccupationStatus, BaseEntity> item in _interactingEntityMap)
		{
			if (item.Value != null)
			{
				return item.Value;
			}
		}
		return null;
	}

	public bool IsInteractEntity(LevelEntity entity)
	{
		if (_interactingEntityMap == null)
		{
			return false;
		}
		foreach (KeyValuePair<EntityOccupationStatus, BaseEntity> item in _interactingEntityMap)
		{
			if (item.Value == entity)
			{
				return true;
			}
		}
		return false;
	}

	public virtual void ClearOccupation(bool mutually)
	{
		if (!isOccupied)
		{
			return;
		}
		if (mutually)
		{
			foreach (KeyValuePair<EntityOccupationStatus, BaseEntity> item in _interactingEntityMap)
			{
				item.Value?.ReleaseOccupation(item.Key);
			}
		}
		_occupationStatus.Clear();
		_occupationStatusObj?.Clear();
		_interactingEntityMap.Clear();
	}

	public virtual void EndOccupationAction(LevelPlayer player, EntityOccupationStatus status)
	{
		ReleaseOccupation(status);
	}

	public long Occupations2Long()
	{
		if (_occupationStatus == null)
		{
			return 0L;
		}
		long num = 0L;
		foreach (var (entityOccupationStatus2, _) in _occupationStatus)
		{
			num |= 1L << (int)entityOccupationStatus2;
		}
		return num;
	}

	public void ReleaseComponents()
	{
		Dictionary<Type, LogicBaseEntityComponent> dictionary = DictionaryPool<Type, LogicBaseEntityComponent>.Get();
		dictionary.AddRange(_components);
		foreach (KeyValuePair<Type, LogicBaseEntityComponent> item in dictionary)
		{
			item.Value.StopComponentBehav();
		}
		DictionaryPool<Type, LogicBaseEntityComponent>.Put(dictionary);
		foreach (KeyValuePair<Type, LogicBaseEntityComponent> component in _components)
		{
			ClassPool.PutAutoType(component.Value);
		}
		_components.Clear();
		_navigator = null;
	}

	public void AddDynamicProperty(IEntityDynamicProperty property)
	{
		_dynamicProps = _dynamicProps ?? new Dictionary<EntityDynamicPropertyType, IEntityDynamicProperty>();
		_dynamicProps.set_Item(property.type, property);
	}

	public IEntityDynamicProperty GetDynamicProperty(EntityDynamicPropertyType type)
	{
		if (_dynamicProps == null)
		{
			return null;
		}
		if (_dynamicProps.TryGetValue(type, out var value))
		{
			return value;
		}
		return null;
	}

	public bool HasDynamicProperty(EntityDynamicPropertyType type)
	{
		if (_dynamicProps == null)
		{
			return false;
		}
		return _dynamicProps.ContainsKey(type);
	}

	public T GetOrAddDynProperty<T>(EntityDynamicPropertyType type) where T : class, IEntityDynamicProperty, new()
	{
		if (_dynamicProps != null && _dynamicProps.TryGetValue(type, out var value))
		{
			return value as T;
		}
		T val = new T();
		AddDynamicProperty(val);
		return val;
	}

	public string DebugOccupationLog()
	{
		try
		{
			if (!isOccupied)
			{
				return string.Empty;
			}
			StringBuilder stringBuilder = new StringBuilder();
			foreach (KeyValuePair<EntityOccupationStatus, int> item in _occupationStatus)
			{
				stringBuilder.Append(item.Key.ToString());
			}
			return stringBuilder.ToString();
		}
		catch (Exception e)
		{
			LogicLog.LogException(e);
		}
		return "Exception";
	}

	public override void OnReset()
	{
		base.OnReset();
		ReleaseComponents();
		_tempComponents.Clear();
		_dynamicProps?.Clear();
		_dynamicProps = null;
		id = 0;
		position = default;
		isActive = false;
		dirUnnormalized = default;
		ObstacleId = 0u;
		defaultMoveSpeed = 0;
		quadTreePos = default;
		bvhBounds = default;
		behaviourName = null;
		stateMachineName = null;
		behavScriptName = null;
		_region = null;
		isRemoved = false;
		_interactingEntityMap = null;
		_occupationStatus = null;
		_isSystemPauseBehav = false;
		_occupationStatusObj = null;
		defaultChaseSpeed = 0;
		bvhQueryId = 0u;
		agent = null;
	}
}
