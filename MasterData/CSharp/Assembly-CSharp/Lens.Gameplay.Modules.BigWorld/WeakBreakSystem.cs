using Azur.Core.MMap;
using Azur.Gameplay;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Table;
using Azur.Gameplay.World.Proxy;
using Azur.Gameplay.World.Service;
using Cysharp.Threading.Tasks;
using Gameplay.Modules.Service.BigWorld.AttributeService;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class WeakBreakSystem : BaseManualUpdateSystem, ITransmit, IBorn
{
	private EntityHandle m_entityHandle;

	private EntityHandle m_attackerHandle;

	private bool m_hasWeakPoint;

	private int m_serverMaxWeakPointForceId = -1;

	private int m_serverMaxWeakPoint = -1;

	private ulong m_exitBattleServerTimeP;

	private IElement m_weakElement;

	private WeakBreakStateMachine m_stateMachine = new WeakBreakStateMachine();

	private WeakBreakForceModifier m_forceModifier = new WeakBreakForceModifier();

	private WeakBreakPerformance m_performance = new WeakBreakPerformance();

	public static bool UseLocalBreakLogic
	{
		get
		{
			if (!Macro.IsBattleSimulator && !AzurWorld.DungeonMgr.CheckIsInTeaching())
			{
				ProxyManager proxyCenter = AzurWorld.proxyCenter;
				if (proxyCenter == null)
				{
					return false;
				}
				return proxyCenter.curWorldType == EWorldType.Prologue;
			}
			return true;
		}
	}

	private AliveEntity m_entity => m_entityHandle?.GetEntity<AliveEntity>();

	private AliveEntity m_attacker => m_attackerHandle?.GetEntity<AliveEntity>();

	private bool enabled { get; set; }

	public override string className { get; set; } = "WeakBreakSystem";

	public override bool isUpdateFrameAble { get; }

	public override bool staticBeforeUpdateCondition => false;

	public override bool staticLateUpdateCondition => false;

	public override async UniTask Initialize(EntityHandle entity)
	{
		m_entityHandle = entity;
		m_serverMaxWeakPointForceId = -1;
		m_serverMaxWeakPoint = -1;
		m_exitBattleServerTimeP = 0uL;
		enabled = false;
		int enemyPackId = 0;
		if (m_entity.data is MonsterData monsterData)
		{
			enabled = monsterData.config.isCanBreak;
			enemyPackId = monsterData.EnemyPackId;
		}
		else if (m_entity.data is KiBoBossData kiBoBossData)
		{
			enabled = kiBoBossData.config.isCanBreak;
			enemyPackId = kiBoBossData.enemyPackId;
		}
		InitializeDynamicToughness(enemyPackId);
		if (enabled && !UseLocalBreakLogic && AzurWorld.service.entity.TryGetEntityFightInfo(m_entity.data.UUID, out var entityFightInfo) && entityFightInfo.GetBreakMaxValue(out var breakMaxValue))
		{
			ApplyServerMaxWeakPoint(breakMaxValue);
		}
		m_hasWeakPoint = m_entity.data.aliveProperty.GetBattlePropertyCurrentValue(201) > 0f;
		m_stateMachine.Initialize(entity);
		m_forceModifier.Initialize(entity);
		m_performance.Initialize(entity);
		m_performance.onInjectElement = InjectElement;
		m_performance.onReleaseElement = ReleaseWeakElement;
		m_stateMachine.OnStateChanged += OnStateChanged;
	}

	public void OnBorn()
	{
		if (enabled && m_hasWeakPoint)
		{
			m_entity.handler.onWeakPointChangeHandler.Add(OnWeakPointChange);
			m_entity.handler.onCommonDamageRecordHandler.Add(OnSelfTakenDamage);
			m_entity.handler.onWeakLastDamageChangeTimeHandler.Add(OnSelfTakenDamage);
			m_entity.handler.onWeakStateChangeHandler.Add(OnWeakStateChange);
			m_entity.handler.AddAttributeCacheUpdateHandler(OnAttributeCacheUpdate);
			m_entity.data.changePlayerNetworkStateHandler.Add(OnPlayerNetworkStateHandler);
			AliveProperty aliveProperty = m_entity.data.aliveProperty;
			if (!UseLocalBreakLogic && AzurWorld.service.entity.TryGetEntityFightInfo(m_entity.data.UUID, out var entityFightInfo))
			{
				if (entityFightInfo.GetWeakBreakTimes(out var weakBreakTimes))
				{
					aliveProperty.RecoverDynamicToughnessBreakCount(weakBreakTimes);
				}
				if (entityFightInfo.GetBreakMaxValue(out var breakMaxValue))
				{
					ApplyServerMaxWeakPoint(breakMaxValue);
				}
				float battlePropertyCurrentValue = aliveProperty.GetBattlePropertyCurrentValue(201);
				if (entityFightInfo.GetBreakValue(out var breakValue))
				{
					aliveProperty.SetWeaknessPoint(breakValue, force: true);
				}
				else
				{
					aliveProperty.SetWeaknessPoint(battlePropertyCurrentValue);
				}
				if (entityFightInfo.GetWeakState(out var weakState) && weakState <= 4)
				{
					ApplyServerWeakState((EWeakBreakState)weakState, playTransitionPerformance: false);
				}
			}
			else
			{
				aliveProperty.SetWeaknessPoint(aliveProperty.GetBattlePropertyCurrentValue(201));
			}
		}
		if (m_entity.data.isMainControl)
		{
			DamageService.SyncBreakData(m_entityHandle);
		}
	}

	private void InitializeDynamicToughness(int enemyPackId)
	{
		AliveProperty aliveProperty = m_entity.data.aliveProperty;
		if (!enabled || enemyPackId <= 0)
		{
			aliveProperty.ConfigureDynamicToughness(enabled: false, null);
			return;
		}
		TDEnemyPack data = TDBaseTable<TDEnemyPackTable, TDEnemyPack, int>.GetData(enemyPackId);
		if (data.id == 0)
		{
			aliveProperty.ConfigureDynamicToughness(enabled: false, null);
		}
		else
		{
			aliveProperty.ConfigureDynamicToughness(IsDynamicToughnessEnabled(data.enableDynamicToughness), data.nmax);
		}
	}

	private static bool IsDynamicToughnessEnabled(int enableDynamicToughness)
	{
		bool isMulitPlayerOnlineMode = AzurWorld.Instance.IsMulitPlayerOnlineMode;
		return enableDynamicToughness switch
		{
			1 => isMulitPlayerOnlineMode, 
			2 => !isMulitPlayerOnlineMode, 
			3 => true, 
			_ => false, 
		};
	}

	private void OnStateChanged(EWeakBreakState oldState, EWeakBreakState newState, WeakBreakStateMachine.EStateChangeSource source)
	{
		m_performance.OnEnterState(newState, source);
		if (newState == EWeakBreakState.WeakBreaking || newState == EWeakBreakState.LittleWeakBreaking)
		{
			m_forceModifier.Apply();
		}
		else
		{
			m_forceModifier.Remove();
		}
		if (newState == EWeakBreakState.None && (oldState == EWeakBreakState.WeakBreakEnding || oldState == EWeakBreakState.WeakBreaking))
		{
			SkillUtility.InvokeTriggerElementHandle(m_entityHandle, m_entityHandle, null, EElementTriggerEventType.ExitWeakBreakState);
		}
	}

	public void ApplyServerBreakData(BreakVal breakData, bool playTransitionPerformance = true)
	{
		if (!UseLocalBreakLogic && breakData != null && m_entity != null && (m_exitBattleServerTimeP == 0 || !breakData.ShouldSerializeChgTimeP() || breakData.chgTimeP > m_exitBattleServerTimeP))
		{
			AliveProperty aliveProperty = m_entity.data.aliveProperty;
			int beforeBreak = Mathf.FloorToInt(aliveProperty.weaknessPoint);
			if (breakData.ShouldSerializeWeakBreakTimes())
			{
				aliveProperty.RecoverDynamicToughnessBreakCount(breakData.weakBreakTimes);
			}
			if (breakData.ShouldSerializeMaxVal())
			{
				ApplyServerMaxWeakPoint(breakData.maxVal);
			}
			if (breakData.ShouldSerializeVal())
			{
				aliveProperty.SetWeaknessPoint(breakData.val, force: true);
			}
			bool flag = breakData.ShouldSerializeUseOneBreak() && breakData.useOneBreak;
			if (breakData.ShouldSerializeWeakState() && breakData.weakState <= 4)
			{
				ApplyServerWeakState((EWeakBreakState)breakData.weakState, playTransitionPerformance, flag);
			}
			else if (flag && m_stateMachine.State == EWeakBreakState.LittleWeakBreaking)
			{
				ApplyServerWeakState(m_stateMachine.State, playTransitionPerformance, replayLittleWeakBreak: true);
			}
			LogServerBreakApply(breakData, beforeBreak, Mathf.FloorToInt(aliveProperty.weaknessPoint));
		}
	}

	public void RecordBreakAttacker(EntityHandle attacker)
	{
		if (!UseLocalBreakLogic && m_entity != null)
		{
			m_attackerHandle = attacker;
		}
	}

	private void LogServerBreakApply(BreakVal breakData, int beforeBreak, int afterBreak)
	{
		if (ShouldOutputBreakLog())
		{
			if (breakData.ShouldSerializeChgTimeP())
			{
				breakData.chgTimeP.ToString();
			}
			if (breakData.ShouldSerializeVal())
			{
				breakData.val.ToString();
			}
			if (breakData.ShouldSerializeWeakState())
			{
				breakData.weakState.ToString();
			}
			if (breakData.ShouldSerializeMaxVal())
			{
				breakData.maxVal.ToString();
			}
			if (breakData.ShouldSerializeWeakBreakTimes())
			{
				breakData.weakBreakTimes.ToString();
			}
			if (breakData.ShouldSerializeUseOneBreak())
			{
				breakData.useOneBreak.ToString();
			}
			Mathf.FloorToInt(m_entity.data.aliveProperty.GetBattlePropertyCurrentValue(201));
		}
	}

	private bool ShouldOutputBreakLog()
	{
		if (!Singleton<DPSRecordManager>.isInstanced || (!DPSRecordManager.GetIsRecording() && !DPSRecordManager.outputConsole))
		{
			return false;
		}
		return (0xD044806 & (1L << (int)m_entity.data.entityType)) > 0;
	}

	private void ApplyServerMaxWeakPoint(int maxWeakPoint)
	{
		maxWeakPoint = Mathf.Max(0, maxWeakPoint);
		if (m_serverMaxWeakPoint != maxWeakPoint)
		{
			ClearServerMaxWeakPoint();
			m_serverMaxWeakPoint = maxWeakPoint;
			m_serverMaxWeakPointForceId = m_entity.data.aliveProperty.AddBattlePropertyForceValue(201, maxWeakPoint);
		}
	}

	private void ClearServerMaxWeakPoint()
	{
		if (m_serverMaxWeakPointForceId > 0 && m_entity != null)
		{
			m_entity.data.aliveProperty.RemoveBattlePropertyForceValue(201, m_serverMaxWeakPointForceId);
		}
		m_serverMaxWeakPointForceId = -1;
		m_serverMaxWeakPoint = -1;
	}

	private void ApplyServerWeakState(EWeakBreakState serverState, bool playTransitionPerformance, bool replayLittleWeakBreak = false)
	{
		EWeakBreakState state = m_stateMachine.State;
		bool isMainControl = m_entity.data.isMainControl;
		bool flag = state != serverState;
		bool flag2 = (playTransitionPerformance & replayLittleWeakBreak) && serverState == EWeakBreakState.LittleWeakBreaking;
		bool flag3 = (flag || !playTransitionPerformance) | flag2;
		WeakBreakStateMachine.EStateChangeSource source = ((!(playTransitionPerformance & isMainControl)) ? WeakBreakStateMachine.EStateChangeSource.Server : WeakBreakStateMachine.EStateChangeSource.Local);
		if ((playTransitionPerformance & flag) && serverState == EWeakBreakState.WeakBreaking && m_attackerHandle != null)
		{
			SkillUtility.InvokeTriggerElementHandle(m_attackerHandle, m_entityHandle, m_attackerHandle, EElementTriggerEventType.EnterWeakBreakState);
			SkillUtility.InvokeTriggerElementHandle(m_entityHandle, m_attackerHandle, m_entityHandle, EElementTriggerEventType.BeforeBreakVitals);
			SkillUtility.InvokeTriggerElementHandle(m_attackerHandle, m_attackerHandle, m_entityHandle, EElementTriggerEventType.DealBreak);
		}
		m_stateMachine.ApplyFromServer(serverState, source);
		if (isMainControl & flag3)
		{
			EFsmStateType currentStateType = m_entity.state.GetCurrentStateType();
			switch (serverState)
			{
			case EWeakBreakState.WeakBreaking:
				if (flag && currentStateType == EFsmStateType.WeakBreak)
				{
					m_entity.state.ForceChangeState(EFsmStateType.WeakBreak);
				}
				else if (currentStateType != EFsmStateType.WeakBreak)
				{
					m_entity.state.SetTrigger(m_entity.state.globalData.WeakBreak);
				}
				break;
			case EWeakBreakState.LittleWeakBreaking:
				if ((flag | flag2) && currentStateType == EFsmStateType.WeakBreak)
				{
					m_entity.state.ForceChangeState(EFsmStateType.WeakBreak);
				}
				else if (currentStateType != EFsmStateType.WeakBreak)
				{
					m_entity.state.SetTrigger(m_entity.state.globalData.WeakBreak);
				}
				break;
			}
		}
		if ((isMainControl & flag3) && serverState == EWeakBreakState.None && m_entity.state.GetCurrentStateType() == EFsmStateType.WeakBreak)
		{
			m_entity.state.SetTrigger(m_entity.state.globalData.Idle);
		}
	}

	private void OnPlayerNetworkStateHandler()
	{
		if (!m_entity.data.isMainControl)
		{
			return;
		}
		EntitySyncFightInfo.EntityFightInfo entityFightInfo;
		if (UseLocalBreakLogic)
		{
			m_stateMachine.RecoverByBreakData();
		}
		else if (AzurWorld.service.entity.TryGetEntityFightInfo(m_entity.data.UUID, out entityFightInfo))
		{
			AliveProperty aliveProperty = m_entity.data.aliveProperty;
			if (entityFightInfo.GetWeakBreakTimes(out var weakBreakTimes))
			{
				aliveProperty.RecoverDynamicToughnessBreakCount(weakBreakTimes);
			}
			if (entityFightInfo.GetBreakMaxValue(out var breakMaxValue))
			{
				ApplyServerMaxWeakPoint(breakMaxValue);
			}
			if (entityFightInfo.GetBreakValue(out var breakValue))
			{
				aliveProperty.SetWeaknessPoint(breakValue, force: true);
			}
			if (entityFightInfo.GetWeakState(out var weakState) && weakState <= 4)
			{
				ApplyServerWeakState((EWeakBreakState)weakState, playTransitionPerformance: false);
			}
		}
	}

	private void OnAttributeCacheUpdate(int arg1, EntryInfo arg2)
	{
		if (!UseLocalBreakLogic || arg1 != 12)
		{
			return;
		}
		EWeakBreakState eWeakBreakState = (EWeakBreakState)arg2.i32Value;
		if (eWeakBreakState != EWeakBreakState.None)
		{
			AliveProperty aliveProperty = m_entity.data.aliveProperty;
			float battlePropertyCurrentValue = aliveProperty.GetBattlePropertyCurrentValue(201);
			if (battlePropertyCurrentValue > 0f && aliveProperty.weaknessPoint >= battlePropertyCurrentValue)
			{
				eWeakBreakState = EWeakBreakState.None;
			}
		}
		m_stateMachine.ApplyFromServer(eWeakBreakState);
	}

	public void SyncLittleWeakStateBySTime()
	{
		if (UseLocalBreakLogic)
		{
			m_stateMachine.SyncLittleWeakStateBySTime();
		}
	}

	private void OnExitBattle()
	{
		ClearServerMaxWeakPoint();
		m_stateMachine.Clear();
		m_performance.OnExitBattle();
		if (UseLocalBreakLogic)
		{
			m_entity.data.controlProperty.SetWeakState(EWeakBreakState.None);
		}
		else
		{
			m_exitBattleServerTimeP = (ulong)TimeUtility.NowMillisecond;
		}
		AliveProperty aliveProperty = m_entity.data.aliveProperty;
		aliveProperty.ResetDynamicToughness();
		aliveProperty.SetWeaknessPoint(aliveProperty.GetBattlePropertyCurrentValue(201));
		if (m_entity.data.isMainControl)
		{
			DamageService.SyncBreakData(m_entityHandle);
		}
	}

	public override void OnBeforeUpdate()
	{
	}

	private void OnUpdate_LocalControlled()
	{
		m_stateMachine.Tick(TimeManager.localDeltaTime);
	}

	private void OnUpdate_RemoteControlled()
	{
		EWeakBreakState state = m_stateMachine.State;
		if (state == EWeakBreakState.WeakBreaking || state == EWeakBreakState.LittleWeakBreaking)
		{
			m_forceModifier.Apply();
		}
		else
		{
			m_forceModifier.Remove();
		}
	}

	public override void OnUpdateDeltaTime(float deltaTime)
	{
		if (enabled && m_hasWeakPoint)
		{
			if (UseLocalBreakLogic || m_entity.data.isMainControl)
			{
				OnUpdate_LocalControlled();
			}
			else
			{
				OnUpdate_RemoteControlled();
			}
		}
	}

	public override void OnLateUpdate()
	{
	}

	public override void OnReset()
	{
		ClearServerMaxWeakPoint();
		if (enabled && m_hasWeakPoint)
		{
			m_entity.handler.onWeakPointChangeHandler.Remove(OnWeakPointChange);
			m_entity.handler.onCommonDamageRecordHandler.Remove(OnSelfTakenDamage);
			m_entity.handler.onWeakLastDamageChangeTimeHandler.Remove(OnSelfTakenDamage);
			m_entity.handler.onWeakStateChangeHandler.Remove(OnWeakStateChange);
			m_entity.handler.RemoveAttributeCacheUpdateHandler(OnAttributeCacheUpdate);
			m_entity.data.changePlayerNetworkStateHandler.Remove(OnPlayerNetworkStateHandler);
		}
		if (m_entityHandle.GetEntity<MonsterEntity>() != null)
		{
			GameAudioManager.SetWeakState(isBoss: m_entityHandle.GetData<MonsterData>()?.monsterType == EMonsterType.BOSS, isWeak: false, entityId: m_entity.data.entityId);
		}
		m_stateMachine.OnStateChanged -= OnStateChanged;
		m_stateMachine.Reset();
		m_forceModifier.Reset();
		m_performance.Destroy();
		ReleaseWeakElement();
		m_entityHandle = null;
		m_attackerHandle = null;
		base.OnReset();
	}

	public override bool CheckDirty()
	{
		if (m_entityHandle != null && enabled)
		{
			return m_hasWeakPoint;
		}
		return false;
	}

	public override void OnManualUpdate(float deltaTime)
	{
		OnUpdateDeltaTime(deltaTime);
	}

	private void InjectElement()
	{
		if (BattleConfigManager.Data.weakPointInjectElement > 0)
		{
			ConfigObject element = SkillConfigManager.GetElement(BattleConfigManager.Data.weakPointInjectElement);
			CustomBattleVerifyInfo verifyInfo = new CustomBattleVerifyInfo
			{
				skillVerifyType = SkillVerifyType.SkillVerifyTypeSystem,
				source_id = 5L,
				opTime = (ulong)TimeUtility.NowMillisecond
			};
			IElement element2 = (m_weakElement = ElementRuntimeTypeMap.ParseToElement(element));
			element2.SetExecutor(m_entityHandle, m_entityHandle, m_entityHandle);
			element2?.Parse(element, SkillSourceStruct.s_default, verifyInfo);
			m_entity.Execute(element2);
		}
	}

	private void ReleaseWeakElement()
	{
		if (m_weakElement != null)
		{
			m_weakElement.free = true;
			m_weakElement = null;
		}
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		if (!m_hasWeakPoint)
		{
			return;
		}
		switch (type)
		{
		case ETransmitType.EnterWeakState:
		case ETransmitType.EnterLittleWeakState:
		{
			EWeakBreakState weakState = m_entity.data.controlProperty.GetWeakState();
			if (!UseLocalBreakLogic || ((m_stateMachine.WeakTime > 0f || m_stateMachine.WeakEndTime > 0f) && (weakState == EWeakBreakState.WeakBreakEnding || weakState == EWeakBreakState.WeakBreaking)))
			{
				return;
			}
			if (type == ETransmitType.EnterWeakState)
			{
				m_entity.data.aliveProperty.IncreaseDynamicToughness();
				SkillUtility.InvokeTriggerElementHandle(m_attackerHandle, m_entityHandle, m_attackerHandle, EElementTriggerEventType.EnterWeakBreakState);
				SkillUtility.InvokeTriggerElementHandle(m_entityHandle, m_attackerHandle, m_entityHandle, EElementTriggerEventType.BeforeBreakVitals);
				SkillUtility.InvokeTriggerElementHandle(m_attackerHandle, m_attackerHandle, m_entityHandle, EElementTriggerEventType.DealBreak);
				m_stateMachine.ChangeState(EWeakBreakState.WeakBreaking);
				m_entity.state.SetTrigger(m_entity.state.globalData.WeakBreak);
			}
			else
			{
				m_stateMachine.ChangeState(EWeakBreakState.LittleWeakBreaking);
				if (m_entity.state.GetCurrentStateType() == EFsmStateType.WeakBreak)
				{
					m_entity.state.ForceChangeState(EFsmStateType.WeakBreak);
				}
				else
				{
					m_entity.state.SetTrigger(m_entity.state.globalData.WeakBreak);
				}
			}
			return;
		}
		case ETransmitType.EntityExitBattle:
			OnExitBattle();
			return;
		case ETransmitType.ForceExitWeakBreak:
			if (UseLocalBreakLogic)
			{
				m_stateMachine.ForceFinishBreaking();
				return;
			}
			break;
		}
		if (type == ETransmitType.EffectChangeActive)
		{
			m_performance.OnTransmit(type, args);
		}
	}

	private void OnSelfTakenDamage(DamageRecord record)
	{
		OnSelfTakenDamage();
	}

	private void OnSelfTakenDamage()
	{
		if (UseLocalBreakLogic)
		{
			m_stateMachine.OnDamageTaken();
		}
	}

	private void OnWeakPointChange(EntityHandle attacker)
	{
		float weaknessPoint = m_entity.data.aliveProperty.weaknessPoint;
		m_attackerHandle = attacker;
		if (!UseLocalBreakLogic)
		{
			return;
		}
		DamageService.SyncBreakData(m_entityHandle);
		if (!(weaknessPoint <= 0f))
		{
			return;
		}
		EWeakBreakState weakState = m_entity.data.controlProperty.GetWeakState();
		if ((m_stateMachine.WeakTime > 0f || m_stateMachine.WeakEndTime > 0f) && (weakState == EWeakBreakState.WeakBreaking || weakState == EWeakBreakState.WeakBreakEnding))
		{
			return;
		}
		using EnterWeakStateTransmitArgs enterWeakStateTransmitArgs = ClassManager.Get<EnterWeakStateTransmitArgs>();
		enterWeakStateTransmitArgs.attacker = attacker;
		m_entity.Transmit(ETransmitType.EnterWeakState, enterWeakStateTransmitArgs);
	}

	private void OnWeakStateChange(bool isWeak)
	{
		MonsterData data = m_entityHandle.GetData<MonsterData>();
		if (data != null)
		{
			bool isBoss = data.monsterType == EMonsterType.BOSS;
			GameAudioManager.SetWeakState(isWeak, m_entity.data.entityId, isBoss);
		}
	}
}
