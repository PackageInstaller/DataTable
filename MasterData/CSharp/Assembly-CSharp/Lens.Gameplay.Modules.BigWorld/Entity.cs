using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Log;
using Cysharp.Threading.Tasks;
using Gameplay.Modules.BigWorld;
using Gameplay.Utility;
using Gameplay.World.MonoUpdateHostManager;
using Lens.Framework;
using Lens.Framework.Avatar;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.Modules.BigWorld;

public class Entity : IClass, IServerSync, IBattleDebugRollBack
{
	public delegate void DGEntityPriority(EntityHandle entity, EFrameUpdatePriority priority);

	public delegate void DGModUpdatePriority(EntityHandle entity, EModUpdatePriority oldPriority);

	[NonSerialized]
	public BaseData data;

	[NonSerialized]
	public BaseHandler handler;

	protected EntityHandle _bindHandle;

	private int m_DegradeParam = 100;

	private EFrameUpdatePriority m_FrameUpdatePriorityBeforeSilence = EFrameUpdatePriority.MAX;

	private EFrameUpdatePriorityModifyMode? m_ModifyModeBeforeSilence;

	private int m_DegradeUpdateAcc;

	private int m_DegradeFrameUpdateAcc;

	private EFrameUpdatePriority m_frameUpdatePriority = EFrameUpdatePriority.MAX;

	public EFrameUpdatePriority originForceFrameUpdatePriority;

	public DGEntityPriority onFrameUpdatePriorityChange;

	public DGModUpdatePriority onModUpdatePriorityChange;

	private EModUpdatePriority m_modUpdatePriority = EModUpdatePriority.MAX;

	[NonSerialized]
	private global::Azur.Gameplay.Core.Play.Timer m_Timer = new global::Azur.Gameplay.Core.Play.Timer();

	private readonly List<ITransmit> m_transmitSystems = new List<ITransmit>(10);

	private readonly List<IInject> m_injectSystems = new List<IInject>(1);

	private readonly List<IUpdate> m_beforeUpdates = new List<IUpdate>(10);

	protected List<IUpdate> m_Updates = new List<IUpdate>(10);

	private readonly List<IUpdate> m_lateUpdates = new List<IUpdate>(10);

	protected List<IUpdate> m_inactiveUpdates = new List<IUpdate>(10);

	protected List<IUpdate> m_updatesEveryFrame = new List<IUpdate>(10);

	protected List<IUpdate> m_updatesFrame = new List<IUpdate>(10);

	private bool m_CreateFailFlag;

	private bool m_ResetFalg;

	private ManualUpdateHost m_ManualUpdateHost;

	private readonly LiteTimer timerOnUpdate = new LiteTimer();

	private bool m_isEnableUpdateFrame;

	private bool m_isEnableUpdate;

	public virtual float frameUpdatePriorityDistance { get; protected set; } = 10f;

	public virtual float defaultUpdatePriorityDistance => 10f;

	public RelativeTransform transform => data?.transform;

	public bool IsObjInactive
	{
		get
		{
			GameObject gameObject = transform?.gameObject;
			if (gameObject != null)
			{
				return !gameObject.activeInHierarchy;
			}
			return false;
		}
	}

	public EntityHandle BindHandle => _bindHandle;

	public virtual string className => "Entity";

	public float AOIDist3D { get; set; } = -1f;

	public float AOIDist2D { get; set; } = -1f;

	public float AOICamDist3D { get; set; } = -1f;

	public float AOICamDist2D { get; set; } = -1f;

	public float AOIEffectDist2D { get; set; } = -1f;

	public int DegradeParam => m_DegradeParam;

	public bool IsDegradeSilenced => m_DegradeParam <= 0;

	public EFrameUpdatePriority FrameUpdatePriority
	{
		get
		{
			return m_frameUpdatePriority;
		}
		set
		{
			if ((forceFrameUpdatePriority == EFrameUpdatePriority.MAX || value == forceFrameUpdatePriority) && m_frameUpdatePriority != value)
			{
				EFrameUpdatePriority frameUpdatePriority = m_frameUpdatePriority;
				m_frameUpdatePriority = value;
				EntityHandle entity = EntityManager.GetEntity(data.entityId);
				onFrameUpdatePriorityChange?.Invoke(entity, frameUpdatePriority);
			}
		}
	}

	public EFrameUpdatePriority forceFrameUpdatePriority { get; set; } = EFrameUpdatePriority.MAX;

	public EFrameUpdatePriorityModifyMode frameUpdatePriorityModifyMode { get; set; }

	public EModUpdatePriority forceModUpdatePriority { get; set; } = EModUpdatePriority.MAX;

	public EModUpdatePriority modUpdatePriority
	{
		get
		{
			return m_modUpdatePriority;
		}
		set
		{
			if (forceModUpdatePriority == EModUpdatePriority.MAX || value == forceModUpdatePriority)
			{
				EModUpdatePriority eModUpdatePriority = m_modUpdatePriority;
				m_modUpdatePriority = value;
				if (eModUpdatePriority != m_modUpdatePriority)
				{
					EntityHandle entity = EntityManager.GetEntity(data.entityId);
					onModUpdatePriorityChange?.Invoke(entity, eModUpdatePriority);
				}
			}
		}
	}

	public Fsm state { get; set; }

	public float timeScale => data.timeScale;

	public float deltaTime => data.deltaTime;

	public float deltaTimeFrame => data.deltaTimeFrame;

	public float flashTimeFrame => data.flashTimeFrame;

	public bool hasBeforeUpdates => m_beforeUpdates.Count > 0;

	protected List<ISystem> m_systems { get; private set; } = new List<ISystem>(10);

	protected Dictionary<Type, ISystem> m_systemDict { get; private set; } = new Dictionary<Type, ISystem>(10);

	public ManualUpdateHost ManualUpdateHost => m_ManualUpdateHost;

	public bool enable
	{
		get
		{
			return data.active;
		}
		set
		{
			data.SetActive(value);
		}
	}

	public bool isEnableUpdateFrame
	{
		get
		{
			return m_isEnableUpdateFrame;
		}
		set
		{
			if (m_isEnableUpdateFrame != value)
			{
				m_isEnableUpdateFrame = value;
				if (m_isEnableUpdateFrame)
				{
					OnEnableUpdateFrame();
				}
				else
				{
					OnDisableUpdateFrame();
				}
			}
		}
	}

	public bool isEnableUpdate
	{
		get
		{
			return m_isEnableUpdate;
		}
		set
		{
			if (m_isEnableUpdate != value)
			{
				m_isEnableUpdate = value;
				if (m_isEnableUpdate)
				{
					OnEnableUpdate();
				}
				else
				{
					OnDisableUpdate();
				}
			}
		}
	}

	public uint objIndex { get; set; }

	public int version { get; set; }

	public string DebugName => $"{data?.configName}-{data?.configId}-{data?.entityId}";

	public bool StartRollBack { get; set; }

	public void SetDegradeParam(int param)
	{
		param = WorldDegradeParam.Clamp(param);
		if (m_DegradeParam != param)
		{
			m_DegradeParam = param;
			OnDegradeParamChanged(param);
		}
	}

	public void ClearDegradeParam()
	{
		SetDegradeParam(100);
	}

	public void SetSystemDegradeParam<T>(int param) where T : BaseManualUpdateSystem
	{
		if (m_systemDict.TryGetValue(typeof(T), out var value) && value is BaseManualUpdateSystem baseManualUpdateSystem)
		{
			baseManualUpdateSystem.SetDegradeParam(param);
		}
	}

	public void ClearSystemDegradeParam<T>() where T : BaseManualUpdateSystem
	{
		SetSystemDegradeParam<T>(100);
	}

	public bool CheckUpdateGate()
	{
		return CheckUpdateGate(ref m_DegradeUpdateAcc);
	}

	public bool CheckFrameUpdateGate()
	{
		if (CanRunNormalFrameUpdate())
		{
			return CheckUpdateGate(ref m_DegradeFrameUpdateAcc);
		}
		return false;
	}

	private bool CanRunNormalFrameUpdate()
	{
		if (data == null)
		{
			return false;
		}
		if (data.controlMode != BaseData.ControlMode.NormalControl)
		{
			isEnableUpdateFrame = false;
			return false;
		}
		return true;
	}

	private bool CheckUpdateGate(ref int acc)
	{
		if (m_DegradeParam >= 100)
		{
			return true;
		}
		if (m_DegradeParam <= 0)
		{
			return false;
		}
		acc += m_DegradeParam;
		if (acc < 100)
		{
			return false;
		}
		acc -= 100;
		return true;
	}

	protected virtual void OnDegradeParamChanged(int param)
	{
		m_DegradeFrameUpdateAcc = (m_DegradeUpdateAcc = (int)((long)((data != null) ? data.entityId : 0) * 37L % 100));
		if (param <= 0)
		{
			if (!m_ModifyModeBeforeSilence.HasValue)
			{
				m_ModifyModeBeforeSilence = frameUpdatePriorityModifyMode;
				frameUpdatePriorityModifyMode = EFrameUpdatePriorityModifyMode.Manual;
			}
			if (m_FrameUpdatePriorityBeforeSilence == EFrameUpdatePriority.MAX && FrameUpdatePriority != EFrameUpdatePriority.MAX)
			{
				m_FrameUpdatePriorityBeforeSilence = FrameUpdatePriority;
				FrameUpdatePriority = EFrameUpdatePriority.None;
			}
		}
		else
		{
			if (m_ModifyModeBeforeSilence.HasValue)
			{
				frameUpdatePriorityModifyMode = m_ModifyModeBeforeSilence.Value;
				m_ModifyModeBeforeSilence = null;
			}
			if (m_FrameUpdatePriorityBeforeSilence != EFrameUpdatePriority.MAX)
			{
				FrameUpdatePriority = m_FrameUpdatePriorityBeforeSilence;
				m_FrameUpdatePriorityBeforeSilence = EFrameUpdatePriority.MAX;
			}
		}
	}

	public virtual void Ctor(BaseData data, BaseHandler handler = null)
	{
		this.data = data;
		this.handler = handler;
	}

	public virtual async UniTask Initialize(EntityHandle bindHandle, CancellationToken? _token = null)
	{
		_bindHandle = bindHandle;
		_token?.ThrowIfCancellationRequested();
		data.OnTimeScaleChanged.Add(OnTimeScaleChanged);
		m_ResetFalg = false;
		m_ManualUpdateHost = ClassManager.Get<ManualUpdateHost>();
		m_ManualUpdateHost.Name = "Entity_ManualUpdateHost";
		m_ManualUpdateHost.Initialize();
		await InitCom(_token);
		_token?.ThrowIfCancellationRequested();
		await InitSystem(_token);
		frameUpdatePriorityDistance = defaultUpdatePriorityDistance;
	}

	public virtual void SetVisible(bool visible)
	{
		if (transform != null && null != transform.gameObject)
		{
			transform.gameObject.SetActive(visible);
		}
	}

	public virtual void OnBorn()
	{
		for (int i = 0; i < m_systems.Count; i++)
		{
			if (m_systems.get_Item(i) is IBorn)
			{
				(m_systems.get_Item(i) as IBorn).OnBorn();
			}
		}
	}

	public virtual void WaitDelete()
	{
		data.isWaitDelete = true;
	}

	public void ResetUpdateTimer()
	{
		timerOnUpdate.OnReset();
	}

	public virtual void OnUpdate()
	{
		if (data.controlMode == BaseData.ControlMode.NormalControl)
		{
			timerOnUpdate.Update(TimeManager.globalTimeAsDouble);
			float num = timerOnUpdate.deltaTime;
			if (num == 0f)
			{
				num = Time.deltaTime;
			}
			isEnableUpdate = data.active && !data.isPaused;
			if (isEnableUpdate)
			{
				if (Macro.OPEN_ENTITY_MANUAL_UPDATE && Macro._OPEN_MANUALUPDATE)
				{
					m_ManualUpdateHost.Update();
				}
				List<IUpdate> updatesEveryFrame = m_updatesEveryFrame;
				for (int i = 0; i < updatesEveryFrame.Count; i++)
				{
					updatesEveryFrame.get_Item(i).OnUpdateDeltaTime(num);
				}
			}
			else
			{
				for (int j = 0; j < m_inactiveUpdates.Count; j++)
				{
					m_inactiveUpdates.get_Item(j).OnUpdateDeltaTime(num);
				}
			}
			if (data != null && data.active && !data.isPaused)
			{
				IsBackground();
			}
		}
		else
		{
			RecordUpdate();
		}
	}

	private void RecordUpdate()
	{
		float num = data.deltaTime;
		for (int i = 0; i < m_Updates.Count; i++)
		{
			m_Updates.get_Item(i).OnUpdateDeltaTime(num);
		}
	}

	private bool IsBackground()
	{
		if (data is AliveData aliveData)
		{
			return aliveData.controlProperty.background;
		}
		return false;
	}

	private void OnEnableUpdateFrame()
	{
		data.OnEnableUpdateFrame();
	}

	private void OnDisableUpdateFrame()
	{
		data.OnDisableUpdateFrame();
	}

	private void OnEnableUpdate()
	{
		MarkAllManualUpdateSystemsDirty();
	}

	private void OnDisableUpdate()
	{
		foreach (ISystem system in m_systems)
		{
			if (system is BaseManualUpdateSystem baseManualUpdateSystem)
			{
				baseManualUpdateSystem.ResetTime();
			}
		}
	}

	public virtual void OnUpdateFrame(EntityManager.FrameUpdateData frameUpdateData)
	{
		if (!CanRunNormalFrameUpdate())
		{
			return;
		}
		isEnableUpdateFrame = data.active && !data.isPaused;
		if (isEnableUpdateFrame)
		{
			float deltaGlobalTimeFrame = data.deltaGlobalTimeFrame;
			data.lastUpdateFrameFrameCount_begin = Time.frameCount;
			data.lastUpdateFrameFrameCount_end = data.lastUpdateFrameFrameCount_begin;
			for (int i = 0; i < m_updatesFrame.Count; i++)
			{
				m_updatesFrame.get_Item(i).OnUpdateDeltaTime(deltaGlobalTimeFrame);
			}
		}
	}

	public virtual void BeforeUpdate()
	{
		if (data == null || !data.active || data.isPaused)
		{
			return;
		}
		if (Macro.OPEN_MODUPDATE)
		{
			for (int i = 0; i < m_beforeUpdates.Count; i++)
			{
				m_beforeUpdates.get_Item(i).OnBeforeUpdate();
			}
		}
		else
		{
			for (int j = 0; j < m_Updates.Count; j++)
			{
				m_Updates.get_Item(j).OnBeforeUpdate();
			}
		}
	}

	public virtual void OnUpdateStateConditionsParallel()
	{
		if (data != null && data.active && !data.isPaused)
		{
			state?.UpdateStateConditionsParallel();
		}
	}

	public virtual void ForceChangeStateParallelWithCanTransition()
	{
		if (data != null && data.active && !data.isPaused)
		{
			state?.ForceChangeStateParallelWithCanTransition();
		}
	}

	public virtual void OnLateUpdate()
	{
		if (data == null || !data.active || data.isPaused)
		{
			return;
		}
		if (Macro.OPEN_MODUPDATE && data.controlMode == BaseData.ControlMode.NormalControl)
		{
			for (int i = 0; i < m_lateUpdates.Count; i++)
			{
				m_lateUpdates.get_Item(i).OnLateUpdate();
			}
		}
		else
		{
			for (int j = 0; j < m_Updates.Count; j++)
			{
				m_Updates.get_Item(j).OnLateUpdate();
			}
		}
		LateUpdate_TransformLerp();
		m_Timer.Update(TimeManager.globalTime);
	}

	public virtual void LateUpdate_TransformLerp()
	{
	}

	public virtual void OnFixedUpdate()
	{
	}

	public virtual void OnLateFixedUpdate()
	{
	}

	public virtual void OnDying()
	{
		if (!data.active || data.isPaused)
		{
			return;
		}
		data.SetCorpseTime(data.corpseTime - deltaTimeFrame);
		for (int i = 0; i < m_systems.Count; i++)
		{
			if (m_systems.get_Item(i) is IDeading)
			{
				(m_systems.get_Item(i) as IDeading).OnDeading();
			}
		}
	}

	public virtual void ResetAttr(bool refreshSkillData)
	{
	}

	protected virtual void ClearAllSystems()
	{
		for (int num = m_systems.Count - 1; num >= 0; num--)
		{
			try
			{
				ISystem system = m_systems.get_Item(num);
				ClassManager.Free(system);
				m_systems.RemoveAt(num);
				UnregisterSystemDispatchInterfaces(system);
			}
			catch (Exception ex)
			{
				MJLog.LogError("EntityFree报错 堆栈：\n{0}", ex.StackTrace, ELogModule.Entity);
			}
		}
		m_systems.Clear();
		m_systemDict.Clear();
		m_transmitSystems.Clear();
		m_injectSystems.Clear();
		m_Updates.Clear();
		m_beforeUpdates.Clear();
		m_lateUpdates.Clear();
		m_inactiveUpdates.Clear();
		m_updatesEveryFrame.Clear();
		m_updatesFrame.Clear();
	}

	public void CreateFailRelease()
	{
		m_CreateFailFlag = true;
		try
		{
			ClassManager.Free(this);
		}
		catch (Exception ex)
		{
			MJLog.LogError("EntityFree报错 堆栈：\n{0}", ex.StackTrace, ELogModule.Entity);
			ClearAllSystems();
			if (state != null)
			{
				try
				{
					ClassManager.Free(state);
				}
				catch (Exception ex2)
				{
					MJLog.LogError("EntityFree报错 堆栈：\n{0}", ex2.StackTrace, ELogModule.Entity);
				}
				state = null;
			}
			if (data != null)
			{
				try
				{
					ClassManager.Free(data);
				}
				catch (Exception ex3)
				{
					MJLog.LogError("EntityFree报错 堆栈：\n{0}", ex3.StackTrace, ELogModule.Entity);
				}
				data = null;
			}
			if (handler != null)
			{
				ClassManager.Free(handler);
				handler = null;
			}
		}
		m_CreateFailFlag = false;
	}

	public virtual void OnReset()
	{
		if (EntityManager.GetEntity(data.entityId) != null && !EntityManager.CheckIsInRemoveCache(data.entityId) && !m_CreateFailFlag)
		{
			MJLog.LogError(" ==== 实体非正常卸载 ==== 看到这个LOG联系一下mei 谢谢你好心人 config id = {0}", data.configId);
			EntityManager.RemoveEntityWithEntityId(data.entityId);
			return;
		}
		m_ResetFalg = true;
		data.OnTimeScaleChanged.Remove(OnTimeScaleChanged);
		ClearAllSystems();
		if (data != null)
		{
			try
			{
				ClassManager.Free(data);
			}
			catch (Exception ex)
			{
				MJLog.LogError("EntityFree报错data 堆栈：\n{0}", ex.StackTrace, ELogModule.Entity);
			}
			data = null;
		}
		if (handler != null)
		{
			ClassManager.Free(handler);
			handler = null;
		}
		_bindHandle = null;
		onFrameUpdatePriorityChange = null;
		m_frameUpdatePriority = EFrameUpdatePriority.MAX;
		forceFrameUpdatePriority = EFrameUpdatePriority.MAX;
		frameUpdatePriorityModifyMode = EFrameUpdatePriorityModifyMode.Auto;
		ClassManager.Free(m_ManualUpdateHost);
		m_ManualUpdateHost = null;
		InvokeCancelAll();
		AOIDist3D = -1f;
		AOIDist2D = -1f;
		AOICamDist2D = -1f;
		AOICamDist3D = -1f;
		m_DegradeParam = 100;
		m_FrameUpdatePriorityBeforeSilence = EFrameUpdatePriority.MAX;
		m_ModifyModeBeforeSilence = null;
		m_DegradeUpdateAcc = 0;
		m_DegradeFrameUpdateAcc = 0;
		timerOnUpdate.OnReset();
		onModUpdatePriorityChange = null;
		m_modUpdatePriority = EModUpdatePriority.MAX;
		forceModUpdatePriority = EModUpdatePriority.MAX;
	}

	public virtual void OnDead()
	{
		for (int i = 0; i < m_systems.Count; i++)
		{
			if (m_systems.get_Item(i) is IDead)
			{
				(m_systems.get_Item(i) as IDead).OnDead();
			}
		}
	}

	public virtual void OnEvent(EEventType type, BaseEventArgs args)
	{
		for (int i = 0; i < m_systems.Count; i++)
		{
			if (m_systems.get_Item(i) is IEvent)
			{
				(m_systems.get_Item(i) as IEvent).OnEvent(type, args);
			}
		}
	}

	public virtual void Transmit(ETransmitType type, ITransmitArgs args)
	{
		try
		{
			for (int i = 0; i < m_transmitSystems.Count; i++)
			{
				m_transmitSystems.get_Item(i).OnTransmit(type, args);
			}
		}
		catch (Exception ex)
		{
			MJLog.LogError(ex.ToString());
		}
	}

	public void DispatchUIEvent(EUIEventType type, BaseEventArgs args)
	{
		using (new ProfilerScopeName("Entity DispatchUIEvent"))
		{
			ElementMonitorManager.EnqueueUIEvent(data.entityId, type, args);
		}
	}

	public virtual void DispatchEventL2C(EL2CType type, BaseEventArgs args)
	{
	}

	private static bool IsInactiveUpdate(IUpdate _update)
	{
		if (!(_update is IInactiveUpdate))
		{
			return _update is MonsterCatchSystem;
		}
		return true;
	}

	private static bool IsUpdateFrameAble(ISystem system)
	{
		return system.isUpdateFrameAble;
	}

	private static bool IsUseManualUpdateRoute()
	{
		if (Macro.OPEN_ENTITY_MANUAL_UPDATE)
		{
			return Macro._OPEN_MANUALUPDATE;
		}
		return false;
	}

	private static bool IsSystemUseManualUpdateRoute(ISystem system)
	{
		if (IsUseManualUpdateRoute() && system is BaseManualUpdateSystem baseManualUpdateSystem)
		{
			return baseManualUpdateSystem.staticUpdateCondition;
		}
		return false;
	}

	private static bool HasStaticUpdateCondition(ISystem system)
	{
		if (system is BaseManualUpdateSystem baseManualUpdateSystem)
		{
			return baseManualUpdateSystem.staticUpdateCondition;
		}
		return true;
	}

	protected void AddDeltaTimeUpdateRoute(ISystem system, IUpdate update)
	{
		if (IsInactiveUpdate(update) && !m_inactiveUpdates.Contains(update))
		{
			m_inactiveUpdates.Add(update);
		}
		if (!IsInactiveUpdate(update) && IsUpdateFrameAble(system))
		{
			if (!m_updatesFrame.Contains(update))
			{
				m_updatesFrame.Add(update);
			}
		}
		else if (!m_updatesEveryFrame.Contains(update))
		{
			m_updatesEveryFrame.Add(update);
		}
	}

	protected void RemoveDeltaTimeUpdateRoute(IUpdate update)
	{
		m_inactiveUpdates.Remove(update);
		m_updatesFrame.Remove(update);
		m_updatesEveryFrame.Remove(update);
	}

	public async UniTask AddSystem(ISystem system, CancellationToken? _token = null, bool execute = true)
	{
		await AddSystemInit(system, _token, execute);
		AddSystemUpdate(system, execute);
	}

	protected async UniTask AddSystemInit(ISystem system, CancellationToken? _token = null, bool execute = true)
	{
		_token?.ThrowIfCancellationRequested();
		if (execute)
		{
			m_systems.Add(system);
			RegisterSystemDispatchInterfaces(system);
			if (!m_systemDict.TryAdd(system.GetType(), system))
			{
				MJLog.LogError("Entity duplicated system type: {0}", system.GetType(), ELogModule.Entity);
			}
			await system.Initialize(_bindHandle);
			_token?.ThrowIfCancellationRequested();
		}
	}

	private void RegisterSystemDispatchInterfaces(ISystem system)
	{
		if (system is ITransmit item)
		{
			m_transmitSystems.Add(item);
		}
		if (system is IInject item2)
		{
			m_injectSystems.Add(item2);
		}
	}

	private void UnregisterSystemDispatchInterfaces(ISystem system)
	{
		if (system is ITransmit item)
		{
			m_transmitSystems.Remove(item);
		}
		if (system is IInject item2)
		{
			m_injectSystems.Remove(item2);
		}
	}

	protected void AddFsmSystemCtor(ISystem system, bool execute = true)
	{
		if (execute && system is AliveFsmSystem aliveFsmSystem)
		{
			aliveFsmSystem.Ctor(_bindHandle);
		}
	}

	protected void AddSystemUpdate(ISystem system, bool execute = true)
	{
		if (execute && system is IUpdate update)
		{
			m_Updates.Add(update);
			if (update.staticLateUpdateCondition)
			{
				m_lateUpdates.Add(update);
			}
			if (update.staticBeforeUpdateCondition)
			{
				m_beforeUpdates.Add(update);
				EntityManager.RefreshEntityBeforeUpdateList(_bindHandle);
			}
			if (IsSystemUseManualUpdateRoute(system))
			{
				BaseManualUpdateSystem baseManualUpdateSystem = (BaseManualUpdateSystem)system;
				m_ManualUpdateHost.RegisterManualUpdate(baseManualUpdateSystem);
				m_ManualUpdateHost.RequestForceUpdate(baseManualUpdateSystem.ManagedIndex);
			}
			else if (HasStaticUpdateCondition(system))
			{
				AddDeltaTimeUpdateRoute(system, update);
			}
		}
	}

	public void MarkAllManualUpdateSystemsDirty()
	{
		m_ManualUpdateHost?.MarkAllDirty();
	}

	public void MarkManualSystemDirty<T>(bool resetTime = false) where T : BaseManualUpdateSystem
	{
		if (m_systemDict.TryGetValue(typeof(T), out var value) && value is BaseManualUpdateSystem baseManualUpdateSystem)
		{
			m_ManualUpdateHost?.MarkDirty(baseManualUpdateSystem.ManagedIndex);
			if (resetTime)
			{
				baseManualUpdateSystem.ResetTime();
			}
		}
	}

	protected void MoveToEndNoAlloc(IUpdate item)
	{
		MoveToEndNoAlloc(m_Updates, item);
		MoveToEndNoAlloc(m_beforeUpdates, item);
		MoveToEndNoAlloc(m_lateUpdates, item);
		MoveToEndNoAlloc(m_inactiveUpdates, item);
		MoveToEndNoAlloc(m_updatesFrame, item);
		MoveToEndNoAlloc(m_updatesEveryFrame, item);
	}

	private void MoveToEndNoAlloc(List<IUpdate> list, IUpdate item)
	{
		int num = list.IndexOf(item);
		int count = list.Count;
		if (num >= 0 && num < count - 1)
		{
			IUpdate value = list.get_Item(num);
			for (int i = num; i < count - 1; i++)
			{
				list.set_Item(i, list.get_Item(i + 1));
			}
			list.set_Item(count - 1, value);
		}
	}

	public void RemoveSystem(ISystem system)
	{
		if (!m_systems.Contains(system))
		{
			return;
		}
		m_systems.Remove(system);
		UnregisterSystemDispatchInterfaces(system);
		m_systemDict.Remove(system.GetType());
		if (system is IUpdate update)
		{
			if (Macro.OPEN_ENTITY_MANUAL_UPDATE && system is BaseManualUpdateSystem baseManualUpdateSystem)
			{
				m_ManualUpdateHost.UnregisterManualUpdate(baseManualUpdateSystem.ManagedIndex);
			}
			m_Updates.Remove(update);
			m_lateUpdates.Remove(update);
			m_beforeUpdates.Remove(update);
			RemoveDeltaTimeUpdateRoute(update);
		}
		ClassManager.Free(system);
	}

	public void RemoveSystem<T>() where T : class, ISystem
	{
		for (int num = m_systems.Count - 1; num >= 0; num--)
		{
			if (m_systems.get_Item(num) is T system)
			{
				RemoveSystem(system);
			}
		}
	}

	public void ChangeToForceUpdateFrames()
	{
		foreach (ISystem system in m_systems)
		{
			if (!IsSystemUseManualUpdateRoute(system))
			{
				IUpdate item = system as IUpdate;
				if (m_updatesEveryFrame.Contains(item))
				{
					m_updatesEveryFrame.Remove(item);
					m_updatesFrame.Add(item);
				}
			}
		}
	}

	public void ChangeToNormalUpdateFrames()
	{
		foreach (ISystem system in m_systems)
		{
			if (!IsSystemUseManualUpdateRoute(system) && !system.isUpdateFrameAble)
			{
				IUpdate item = system as IUpdate;
				if (m_updatesFrame.Contains(item))
				{
					m_updatesFrame.Remove(item);
					m_updatesEveryFrame.Add(item);
				}
			}
		}
	}

	public void SetFrameUpdatePriorityDistance(float newDistance)
	{
		if (!(newDistance <= 0f) && !Mathf.Approximately(newDistance, frameUpdatePriorityDistance))
		{
			frameUpdatePriorityDistance = newDistance;
		}
	}

	public void ResetFrameUpdatePriorityDistance()
	{
		frameUpdatePriorityDistance = defaultUpdatePriorityDistance;
	}

	[Obsolete("仅限编辑器调试使用")]
	public virtual T GetSystem<T>() where T : class, ISystem
	{
		foreach (ISystem system in m_systems)
		{
			if (system is T result)
			{
				return result;
			}
		}
		return null;
	}

	[Obsolete("仅限编辑器调试使用")]
	public virtual T GetAddSystem<T>() where T : class, ISystem
	{
		foreach (ISystem system in m_systems)
		{
			if (system is T result)
			{
				return result;
			}
		}
		T val = ClassManager.Get<T>();
		AddSystem(val);
		return val;
	}

	public void Pause()
	{
		if (!data.isPaused)
		{
			data.SetSelfTimeScale(0f);
			data.SetPaused(pause: true);
			Transmit(ETransmitType.Pause, null);
		}
	}

	public void Resume()
	{
		if (data.isPaused)
		{
			FreezeManager.FreezeObject freezeObject = FreezeManager.GetFreezeObject(data.entityId);
			if (freezeObject != null && !freezeObject.IsFinished())
			{
				freezeObject.UpdateFreezeFrame();
			}
			else
			{
				data.SetSelfTimeScale(1f);
			}
			data.SetPaused(pause: false);
			Transmit(ETransmitType.Resume, null);
		}
	}

	public virtual void Inject(IElement element)
	{
		for (int i = 0; i < m_systems.Count; i++)
		{
			if (m_systems.get_Item(i) is IInject)
			{
				(m_systems.get_Item(i) as IInject).OnInject(element);
			}
		}
	}

	public virtual void InjectClear()
	{
		for (int i = 0; i < m_systems.Count; i++)
		{
			if (m_systems.get_Item(i) is IInject)
			{
				(m_systems.get_Item(i) as IInject).OnInjectClear();
			}
		}
	}

	protected void PrepareElementAttacker(IElement element)
	{
		if (element is DamageElementBase damageElementBase)
		{
			damageElementBase.ApplyAttackerToSelf();
		}
	}

	public virtual void Execute(IElement element)
	{
		PrepareElementAttacker(element);
		string str = (ProfilerScopeName.m_enable ? (element.elementName + element.uniqueId) : null);
		using (new ProfilerScopeName(str))
		{
			if (handler != null && handler.customElementExecuteRuleHandler != null)
			{
				if (!handler.customElementExecuteRuleHandler(element))
				{
					ClassManager.Free(element);
					return;
				}
			}
			else if (element.affectedEntityType != EEntityTypeFilter.NONE && !EntityUtility.CheckAffectedEntityType(data.entityType, element.affectedEntityType))
			{
				ClassManager.Free(element);
				return;
			}
			DispatchExecuteToSystems(element);
		}
	}

	protected void DispatchExecuteToSystems(IElement element)
	{
		for (int i = 0; i < m_injectSystems.Count; i++)
		{
			m_injectSystems.get_Item(i).OnExecute(element);
		}
	}

	public void PlayAnimation(string _name, int layer = -1)
	{
		data.animator.Play(_name, layer);
	}

	public void PlayAnimation(int _hash, int layer = 0)
	{
	}

	public void CoroutineStart(IEnumerator enumer)
	{
		MJLog.LogError("[Entity] CoroutineStart 调用方式错误 禁止从此处进行协程开始与协程设置!!!!");
	}

	public void StopCoroutine(IEnumerator enumer)
	{
		MJLog.LogError("[Entity] StopCoroutine 调用方式错误 禁止从此处进行协程结束与协程设置!!!!");
	}

	public void StopAllCoroutine()
	{
		MJLog.LogError("[Entity] StopAllCoroutine 调用方式错误 禁止从此处进行协程结束所有协程功能!!!!");
	}

	public int Invoke(OnTimer callback, float delay)
	{
		return m_Timer.Once(callback, delay);
	}

	public void InvokeCancel(int index)
	{
		m_Timer.Stop(index);
	}

	public void InvokeCancelAll()
	{
		m_Timer.Clear();
	}

	public bool IsValid()
	{
		return data != null;
	}

	public bool IsWaitDelete()
	{
		return data?.isWaitDelete ?? false;
	}

	public override string ToString()
	{
		if (!IsValid())
		{
			return "[INVALID ENTITY]";
		}
		return $"{data.configName}-{data.configId}-{data.entityId}";
	}

	protected virtual async UniTask InitCom(CancellationToken? _token = null)
	{
	}

	protected virtual async UniTask InitSystem(CancellationToken? _token = null)
	{
	}

	private void OnTimeScaleChanged()
	{
		for (int i = 0; i < m_systems.Count; i++)
		{
			if (m_systems.get_Item(i) is ITimeBlock)
			{
				(m_systems.get_Item(i) as ITimeBlock).SetTimeScale();
			}
		}
	}

	public bool IsDataNull()
	{
		if (data != null)
		{
			return transform == null;
		}
		return true;
	}

	public void StateNotifyCallBack(int layer, StateNotifyType type, string name)
	{
		handler?.animatorStateChangeHandler?.Invoke(layer, type, name);
	}

	[BlackList]
	public virtual void OnSyncServerData(ESyncServerDataType syncServerDataType, BaseServerData serverData)
	{
	}

	public void UpdateCameraFrustum(Camera camera)
	{
		Vector3 vector = transform.position + 0.8f * Vector3.up;
		float num = 0.8f;
		Collider collider = null;
		collider = ((!(this is AliveEntity aliveEntity)) ? transform.gameObject.GetComponent<Collider>() : (aliveEntity.model as ICollider)?.GetCollider(0));
		if ((bool)collider && collider.enabled)
		{
			Bounds bounds = collider.bounds;
			vector = bounds.center;
			num = ((!(collider is SphereCollider sphereCollider)) ? bounds.extents.magnitude : sphereCollider.radius);
		}
		Vector3 position = camera.WorldToViewportPoint(vector);
		position.z += num;
		bool flag = position.z > 0f;
		float num2 = ((modUpdatePriority == EModUpdatePriority.High) ? 0.3f : 0.05f);
		bool flag2 = false;
		if (flag)
		{
			flag2 = position.x >= 0f - num2 && position.x <= 1f + num2 && position.y >= 0f - num2 && position.y <= 1f + num2;
			if (!flag2)
			{
				position.x = Math.Clamp(position.x, 0f - num2, 1f + num2);
				position.y = Math.Clamp(position.y, 0f - num2, 1f + num2);
				if (Vector3.SqrMagnitude(camera.ViewportToWorldPoint(position) - vector) < 2f * num * num)
				{
					flag2 = true;
				}
			}
		}
		modUpdatePriority = ((!(flag & flag2)) ? EModUpdatePriority.Low : EModUpdatePriority.High);
		if (modUpdatePriority == EModUpdatePriority.Low && this is AliveEntity { avatarBehaviour: var avatarBehaviour })
		{
			ShadowBevAgent shadowBevAgent = avatarBehaviour?.shadowBev;
			if (shadowBevAgent != null && shadowBevAgent.param.shadowInFrusturm)
			{
				modUpdatePriority = EModUpdatePriority.High;
			}
		}
	}

	public virtual BattleDebugEntityData Snapshot()
	{
		BattleDebugEntityData battleDebugEntityData = new BattleDebugEntityData();
		battleDebugEntityData.entityID = data.entityId;
		battleDebugEntityData.transformData.positon = transform.position;
		battleDebugEntityData.transformData.rotation = transform.rotation;
		SnapshotAnimatorData(battleDebugEntityData, transform.GetRawTransform());
		return battleDebugEntityData;
	}

	public virtual void RollBack(BattleDebugEntityData battleDebugEntityData)
	{
		if (!StartRollBack)
		{
			if (data.animator != null)
			{
				data.animator.enabled = false;
				CloseMagicaBoneCloth(transform.GetRawTransform());
			}
			StartRollBack = true;
		}
		transform.position = battleDebugEntityData.transformData.positon;
		transform.rotation = battleDebugEntityData.transformData.rotation;
		Transform rawTransform = transform.GetRawTransform();
		RollBackAnimatorData(battleDebugEntityData, rawTransform);
	}

	private void CloseMagicaBoneCloth(Transform transform)
	{
		foreach (Transform item in transform)
		{
			if (item.name.Contains("MagicaBone"))
			{
				item.gameObject.SetActive(value: false);
			}
			CloseMagicaBoneCloth(item);
		}
	}

	public void SnapshotAnimatorData(BattleDebugEntityData battleDebugEntityData, Transform transform)
	{
		foreach (Transform item in transform)
		{
			_ = item.name;
			Vector3 localPosition = item.localPosition;
			Quaternion localRotation = item.localRotation;
			Vector3 localScale = item.localScale;
			TransformData value = new TransformData(localPosition, localRotation, localScale);
			string gameObjectPath = GetGameObjectPath(item);
			battleDebugEntityData.animatorData.transformDataDict.Add(gameObjectPath, value);
			SnapshotAnimatorData(battleDebugEntityData, item);
		}
	}

	public void RollBackAnimatorData(BattleDebugEntityData rollbackEntityData, Transform transform)
	{
		foreach (Transform item in transform)
		{
			string gameObjectPath = GetGameObjectPath(item);
			rollbackEntityData.animatorData.transformDataDict.TryGetValue(gameObjectPath, out var value);
			if (value != null)
			{
				item.localPosition = value.localPosition;
				item.localRotation = value.localRotation;
				item.localScale = value.localScale;
			}
			RollBackAnimatorData(rollbackEntityData, item);
		}
	}

	private string GetGameObjectPath(Transform transform)
	{
		string text = "/" + transform.name;
		while (transform.parent != null)
		{
			transform = transform.parent;
			text = "/" + transform.name + text;
		}
		return text;
	}

	[Conditional("ENABLE_PROFILER")]
	public void BeginObjectActiveSample()
	{
		if (ProfilerTool.m_enable)
		{
			_ = transform?.gameObject;
		}
	}

	[Conditional("ENABLE_PROFILER")]
	public virtual void BeginUpdateSample()
	{
	}

	[Conditional("ENABLE_PROFILER")]
	public virtual void EndUpdateSample()
	{
	}

	[Conditional("ENABLE_PROFILER")]
	public virtual void BeginAnimatorUpdateSample()
	{
	}

	[Conditional("ENABLE_PROFILER")]
	public virtual void EndAnimatorUpdateSample()
	{
	}

	[Conditional("ENABLE_PROFILER")]
	public virtual void BeginStateUpdateSample()
	{
	}

	[Conditional("ENABLE_PROFILER")]
	public virtual void EndStateUpdateSample()
	{
	}

	[Conditional("ENABLE_PROFILER")]
	public virtual void BeginSystemUpdateSample(IUpdate system)
	{
	}

	[Conditional("ENABLE_PROFILER")]
	public virtual void EndSystemUpdateSample(IUpdate system)
	{
	}

	[Conditional("ENABLE_PROFILER")]
	public virtual void BeginSystemLateUpdateSample(IUpdate system)
	{
	}

	[Conditional("ENABLE_PROFILER")]
	public virtual void EndSystemLateUpdateSample(IUpdate system)
	{
	}

	[Conditional("ENABLE_PROFILER")]
	public virtual void BeginSystemUniTaskUpdateSample(IUpdate system)
	{
	}

	[Conditional("ENABLE_PROFILER")]
	public virtual void EndSystemUniTaskUpdateSample(IUpdate system)
	{
	}

	[BlackList]
	public void InitManualUpdateSystem()
	{
		foreach (ISystem system in m_systems)
		{
			if (!(system is BaseManualUpdateSystem baseManualUpdateSystem))
			{
				continue;
			}
			if (!baseManualUpdateSystem.staticUpdateCondition)
			{
				if (system is IUpdate update)
				{
					RemoveDeltaTimeUpdateRoute(update);
				}
				if (baseManualUpdateSystem.ManagedIndex != -1)
				{
					m_ManualUpdateHost.UnregisterManualUpdate(baseManualUpdateSystem.ManagedIndex);
					baseManualUpdateSystem.ManagedIndex = -1;
				}
			}
			else if (!IsSystemUseManualUpdateRoute(system))
			{
				if (system is IUpdate update2)
				{
					AddDeltaTimeUpdateRoute(system, update2);
				}
			}
			else
			{
				if (system is IUpdate update3)
				{
					RemoveDeltaTimeUpdateRoute(update3);
				}
				if (baseManualUpdateSystem.ManagedIndex == -1)
				{
					m_ManualUpdateHost.RegisterManualUpdate(baseManualUpdateSystem);
					m_ManualUpdateHost.RequestForceUpdate(baseManualUpdateSystem.ManagedIndex);
				}
			}
		}
	}

	[BlackList]
	public void ClearManualUpdateSystem()
	{
		m_ManualUpdateHost.Clear();
		foreach (ISystem system in m_systems)
		{
			if (system is BaseManualUpdateSystem { staticUpdateCondition: not false } && system is IUpdate update)
			{
				AddDeltaTimeUpdateRoute(system, update);
			}
		}
	}

	protected virtual string GetEntityTypeName()
	{
		return GetType().Name;
	}
}
