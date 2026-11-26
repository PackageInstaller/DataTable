using System;
using System.Collections.Generic;
using Azur.Core.Collection;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.World.Proxy;
using Gameplay.Utility;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Framework.Utility;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.Config;
using Protocal.Cs;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.Modules.BigWorld;

public abstract class BaseElement : IElement, IClass, IFormulaElement
{
	public struct SkillInfo
	{
		public int skillId;

		public int skillSlot;

		public ulong sourceParam;
	}

	public struct EffectInfo
	{
		public int effectId;

		public bool clearWithEffect;

		public EffectPool.EffectHandleRef effectHandleRef;

		public EffectPool.EffectHandle effectHandle => effectHandleRef.effectHandle;
	}

	private enum ESnapshotRole
	{
		Attacker,
		Source,
		Execute,
		SourcePlayer
	}

	private enum ESnapshotRequestResult
	{
		Dispatched,
		SkipSnapshotOff,
		SkipNoEntity
	}

	private enum ESnapshotZeroClass
	{
		None,
		NotWrittenBeforeExecute,
		InheritedUnowned,
		WrittenButZero
	}

	private EntityHandle m_attackerHandler;

	private EntityHandle m_executorHandler;

	protected EntityHandle m_effectExecutorHandler;

	private EntityHandle m_sourceHandler;

	private EntityHandle m_creatorHandler;

	protected ulong p_sourceID;

	protected int p_attackerEntityID;

	protected int p_executeEntityID;

	protected int p_sourceEntityID;

	protected int p_sourcePlayerEntityID;

	protected bool p_executed;

	protected int m_numberLayers;

	private ulong m_uniqueId;

	private bool m_free;

	public uint UUID;

	private List<int> m_tags = new List<int>();

	private List<MyFloat> _mCustomFloatParams = new List<MyFloat>();

	private List<int> m_functionParams;

	private Action<BaseTriggerParams> _onExitTeam;

	private Action<BaseTriggerParams> _onEnterTeam;

	private Action<BaseTriggerParams> _onSkillUnload;

	private Action<BaseTriggerParams> _sourceDeadCallback;

	private Action<BaseTriggerParams> _executorExitRiderCallback;

	private Action<BaseTriggerParams> _sourceExitBattleFieldCallback;

	private Action<BaseTriggerParams> _executorExitBattleFieldCallback;

	private Action<BaseTriggerParams> _sourceEnterBattleCallback;

	private Action<BaseTriggerParams> _executorKiBoBackToCardCallBack;

	private Action<BaseTriggerParams> _sourceKiBoBackToCardCallBack;

	private Action<BaseTriggerParams> _executorKiBoToBattleCallBack;

	private MixBool m_isPause;

	private int m_skillLevel;

	private TDSkillsubEleValue m_skillsubEleValue;

	private Dictionary<int, int> SkillLevelValueParam;

	protected EntityHandle p_attacker => m_attackerHandler;

	public EntityHandle attacker => p_attacker;

	protected EntityHandle p_executor => m_executorHandler;

	public EntityHandle executor => p_executor;

	protected EntityHandle p_source => m_sourceHandler;

	public EntityHandle source => p_source;

	protected EntityHandle p_creator => m_creatorHandler;

	public EntityHandle creator => p_creator;

	public EExecuteTargetType executeTargetType { get; set; }

	protected AliveData p_attackerData => p_attacker?.entity?.data as AliveData;

	protected AliveData p_executeData => p_executor?.entity?.data as AliveData;

	protected AliveData p_sourceData => p_source?.entity?.data as AliveData;

	public EElementInheritType inheritType { get; set; }

	public SkillInfo skillInfo { get; set; }

	public ulong customReboundId { get; private set; }

	public uint customReboundType { get; private set; }

	public CustomBattleVerifyInfo elementVerifyInfo { get; set; }

	public bool isPrivate { get; set; }

	public virtual int numberLayers
	{
		get
		{
			return m_numberLayers;
		}
		set
		{
			m_numberLayers = value;
			if (!free && executor != null)
			{
				BuffService.MultipleSyncElement(3, this);
			}
		}
	}

	public ulong uniqueId
	{
		get
		{
			return m_uniqueId;
		}
		set
		{
			if (value != 0L)
			{
				BuffService.ElementMap.set_Item(value, (IElement)this);
			}
			else
			{
				BuffService.ElementMap.Remove(m_uniqueId);
			}
			m_uniqueId = value;
		}
	}

	public ulong parentUniqueId { get; set; }

	public bool hasEffect { get; set; }

	public ElementSyncInfo syncInfo { get; set; }

	public ConfigObject config { get; set; }

	public int elementConfigId { get; set; }

	public ConfigArray<ConfigElementEffect> baseEffectParams { get; set; }

	public EElementType elementType { get; set; }

	public ConfigArray<int> types { get; set; }

	public ConfigArray<int> baseIntParams { get; set; }

	public ConfigArray<int> cancelWithTags { get; set; }

	public VString elementNameVS { get; set; }

	public string elementName => elementNameVS.value;

	public int mutuallyExclusiveId { get; set; }

	public ECombineType combineType { get; set; }

	public EEntityTypeFilter affectedEntityType { get; set; }

	public int combineNumber { get; set; }

	public int stateType { get; set; }

	public bool free
	{
		get
		{
			return m_free;
		}
		set
		{
			m_free = value;
			_ = m_free;
		}
	}

	public bool exitBattleClear { get; set; }

	public bool isRemote { get; set; }

	public EElementClearType clearType { get; set; }

	public int maxCount { get; set; }

	public float totalTime { get; protected set; }

	public bool isLasting { get; set; }

	public float beginLocalTime { get; protected set; }

	public ulong fromPlayerUniqueId { get; set; }

	public float endTime
	{
		get
		{
			if (forever)
			{
				return TimeManager.localTime + 1f;
			}
			return TimeManager.localTime + (totalTime - duration);
		}
	}

	public float duration { get; private set; }

	public int tag { get; set; }

	public Dictionary<string, List<EffectInfo>> effectIds { get; set; } = new Dictionary<string, List<EffectInfo>>();

	public int elementId { get; set; }

	public bool RemoveWhenSwitchClient { get; set; }

	public int categories { get; set; }

	public int skillId { get; set; }

	public int skillIndex { get; set; }

	public ulong sourceParam { get; set; }

	public bool forever { get; set; }

	public bool isFromStackElement { get; set; }

	public List<MyFloat> customFloatParams
	{
		get
		{
			return _mCustomFloatParams;
		}
		set
		{
			_mCustomFloatParams = value;
		}
	}

	public List<int> functionParams
	{
		get
		{
			return m_functionParams;
		}
		set
		{
			m_functionParams = value;
		}
	}

	public List<int> tags
	{
		get
		{
			return m_tags;
		}
		set
		{
			m_tags = value;
		}
	}

	public bool snapshot { get; set; }

	public ulong snapshotKey { get; set; }

	public bool inheritSnapshot { get; set; }

	public bool isOnSkillStopRelease { get; private set; }

	public Action<ulong> OnResetCallback { get; set; }

	public int kiBoApplyType { get; protected set; }

	public bool isPause
	{
		get
		{
			if (m_isPause == null)
			{
				return false;
			}
			return m_isPause;
		}
	}

	public bool isTeamElement => fromPlayerUniqueId != 0;

	public bool IsOwnDeadRemove { get; set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	bool IFormulaElement.free => free;

	int IFormulaElement.elementId => elementId;

	int IFormulaElement.numberLayers => numberLayers;

	ulong IFormulaElement.uniqueId => uniqueId;

	List<int> IFormulaElement.tags => tags;

	public void SetCustomReboundId(ulong _customReboundId)
	{
		customReboundId = _customReboundId;
	}

	public void SetCustomReboundType(uint customReboundType)
	{
		this.customReboundType = customReboundType;
	}

	public virtual void SetCollisionTargets(List<EntityHandle> entityHandles)
	{
	}

	public CustomBattleVerifyInfo CreateRelatedVerifyInfo(bool refresh = false)
	{
		return new CustomBattleVerifyInfo
		{
			battleIndex = (refresh ? BattleVerifyService.GetBattleIndex() : 0),
			relatedIndex = elementVerifyInfo.battleIndex,
			skillVerifyType = SkillVerifyType.SkillVerifyTypeElem,
			source_id = (uint)elementId,
			opTime = (ulong)TimeUtility.NowMillisecond
		};
	}

	public void RefreshTotalTime(float totalTime)
	{
		this.totalTime = totalTime;
	}

	public void RefreshDuration(float duration)
	{
		this.duration = duration;
	}

	protected BaseElement()
	{
		_onExitTeam = OnExitTeam;
		_onEnterTeam = OnEnterTeam;
		_onSkillUnload = OnSkillUnload;
		_sourceDeadCallback = SourceDeadCallback;
		_executorExitRiderCallback = ExecutorExitRiderCallback;
		_sourceExitBattleFieldCallback = SourceExitBattleFieldCallback;
		_executorExitBattleFieldCallback = ExecutorExitBattleFieldCallback;
		_sourceEnterBattleCallback = SourceEnterBattleCallback;
		_executorKiBoBackToCardCallBack = OnExecutorKiBoBackToCard;
		_sourceKiBoBackToCardCallBack = OnSourceKiBoBackToCard;
		_executorKiBoToBattleCallBack = OnExecutorKiBoToBattle;
	}

	public void Register()
	{
		if (!isRemote && isLasting)
		{
			SmartTriggerManager.RegisterEventTrigger(ETriggerType.ExitTeam, _onExitTeam);
			SmartTriggerManager.RegisterEventTrigger(ETriggerType.EnterTeam, _onEnterTeam);
			if (isOnSkillStopRelease)
			{
				SmartTriggerManager.RegisterEventTrigger(ETriggerType.OnSkillUnload, _onSkillUnload);
			}
			if (clearType.HasFlag(EElementClearType.sourceDeadClear))
			{
				SmartTriggerManager.RegisterEventTrigger(ETriggerType.OnDead, _sourceDeadCallback);
			}
			if (clearType.HasFlag(EElementClearType.sourceExitRiderClear))
			{
				SmartTriggerManager.RegisterEventTrigger(ETriggerType.EnterExitRider, _executorExitRiderCallback);
			}
			if (clearType.HasFlag(EElementClearType.sourceExitBattleFieldClear))
			{
				SmartTriggerManager.RegisterEventTrigger(ETriggerType.ExitBattleField, _sourceExitBattleFieldCallback);
				SmartTriggerManager.RegisterEventTrigger(ETriggerType.KiBoBackToCard, _sourceKiBoBackToCardCallBack);
			}
			if (clearType.HasFlag(EElementClearType.executorExitBattleFieldClear))
			{
				SmartTriggerManager.RegisterEventTrigger(ETriggerType.ExitBattleField, _executorExitBattleFieldCallback);
				SmartTriggerManager.RegisterEventTrigger(ETriggerType.KiBoBackToCard, _executorKiBoBackToCardCallBack);
			}
			if (clearType.HasFlag(EElementClearType.executorToBattleClear))
			{
				SmartTriggerManager.RegisterEventTrigger(ETriggerType.KiBoCardToBattle, _executorKiBoToBattleCallBack);
			}
			if (clearType.HasFlag(EElementClearType.EnterBattleClear))
			{
				SmartTriggerManager.RegisterEventTrigger(ETriggerType.EnterBattle, _sourceEnterBattleCallback);
			}
		}
	}

	private void OnExecutorKiBoBackToCard(BaseTriggerParams obj)
	{
		if (obj is KiboCardStateChangePrarams kiboCardStateChangePrarams && p_executeData != null && kiboCardStateChangePrarams.guid == p_executeData.UUID)
		{
			free = true;
		}
	}

	private void OnExecutorKiBoToBattle(BaseTriggerParams obj)
	{
		if (obj is KiboCardStateChangePrarams kiboCardStateChangePrarams && p_executeData != null && kiboCardStateChangePrarams.guid == p_executeData.UUID)
		{
			free = true;
		}
	}

	private void OnSourceKiBoBackToCard(BaseTriggerParams obj)
	{
		if (obj is KiboCardStateChangePrarams kiboCardStateChangePrarams && p_sourceData != null && kiboCardStateChangePrarams.guid == p_sourceData.UUID)
		{
			free = true;
		}
	}

	public void Unregister()
	{
		if (!isRemote && isLasting)
		{
			SmartTriggerManager.UnregisterEventTrigger(ETriggerType.ExitTeam, _onExitTeam);
			SmartTriggerManager.UnregisterEventTrigger(ETriggerType.EnterTeam, _onEnterTeam);
			SmartTriggerManager.UnregisterEventTrigger(ETriggerType.OnSkillUnload, _onSkillUnload);
			if (clearType.HasFlag(EElementClearType.sourceDeadClear))
			{
				SmartTriggerManager.UnregisterEventTrigger(ETriggerType.OnDead, _sourceDeadCallback);
			}
			if (clearType.HasFlag(EElementClearType.sourceExitRiderClear))
			{
				SmartTriggerManager.UnregisterEventTrigger(ETriggerType.EnterExitRider, _executorExitRiderCallback);
			}
			if (clearType.HasFlag(EElementClearType.sourceExitBattleFieldClear))
			{
				SmartTriggerManager.UnregisterEventTrigger(ETriggerType.ExitBattleField, _sourceExitBattleFieldCallback);
				SmartTriggerManager.UnregisterEventTrigger(ETriggerType.KiBoBackToCard, _sourceKiBoBackToCardCallBack);
			}
			if (clearType.HasFlag(EElementClearType.executorExitBattleFieldClear))
			{
				SmartTriggerManager.UnregisterEventTrigger(ETriggerType.ExitBattleField, _executorExitBattleFieldCallback);
				SmartTriggerManager.UnregisterEventTrigger(ETriggerType.KiBoBackToCard, _executorKiBoBackToCardCallBack);
			}
			if (clearType.HasFlag(EElementClearType.executorToBattleClear))
			{
				SmartTriggerManager.UnregisterEventTrigger(ETriggerType.KiBoCardToBattle, _executorKiBoToBattleCallBack);
			}
			if (clearType.HasFlag(EElementClearType.EnterBattleClear))
			{
				SmartTriggerManager.UnregisterEventTrigger(ETriggerType.EnterBattle, _sourceEnterBattleCallback);
			}
		}
	}

	public void SwitchToLocal()
	{
		OnSwitchToLocal();
		if (RemoveWhenSwitchClient)
		{
			free = true;
		}
	}

	protected virtual void OnSwitchToLocal()
	{
	}

	public void SwitchToRemote()
	{
		OnSwitchToRemote();
		if (RemoveWhenSwitchClient)
		{
			free = true;
		}
	}

	protected virtual void OnSwitchToRemote()
	{
	}

	private void OnSkillUnload(BaseTriggerParams obj)
	{
		if (isOnSkillStopRelease && obj is TransmitTriggerParams { args: OnSkillStopTransmitArgs args } transmitTriggerParams && transmitTriggerParams.UUID == p_sourceID && args.skillId == skillId)
		{
			free = true;
		}
	}

	private void OnExitTeam(BaseTriggerParams tp)
	{
		if (tp is TransmitTriggerParams transmitTriggerParams && transmitTriggerParams.UUID == p_sourceID)
		{
			free = true;
		}
		if (this is StackElement)
		{
			free = true;
		}
	}

	private void OnEnterTeam(BaseTriggerParams tp)
	{
		if (!BattleManager.IsInBattle(EntityManager.MainPlayer) && this is StackElement)
		{
			free = true;
		}
	}

	private void SourceDeadCallback(BaseTriggerParams tp)
	{
		if (tp is TransmitTriggerParams transmitTriggerParams && transmitTriggerParams.entity == p_source)
		{
			free = true;
		}
	}

	private void ExecutorExitRiderCallback(BaseTriggerParams tp)
	{
		if (tp is EnterExitRiderTriggerParams { enter: false } enterExitRiderTriggerParams && enterExitRiderTriggerParams.entity == p_executor)
		{
			free = true;
		}
	}

	private void SourceExitBattleFieldCallback(BaseTriggerParams tp)
	{
		if (tp is ExitBattleFieldTriggerParams exitBattleFieldTriggerParams && exitBattleFieldTriggerParams.entity == p_source)
		{
			free = true;
		}
	}

	private void ExecutorExitBattleFieldCallback(BaseTriggerParams tp)
	{
		if (tp is ExitBattleFieldTriggerParams exitBattleFieldTriggerParams && exitBattleFieldTriggerParams.entity == p_executor)
		{
			free = true;
		}
	}

	private void SourceEnterBattleCallback(BaseTriggerParams tp)
	{
		if (tp is EnterBattleTriggerParams)
		{
			free = true;
		}
	}

	[BlackList]
	public void SetPause(string _tag, MixBool.ETriState eTriState)
	{
		if (m_isPause == null)
		{
			m_isPause = ClassManager.Get<MixBool>();
			m_isPause.Init();
		}
		m_isPause.Set(_tag, eTriState);
	}

	public virtual int GetLayerType()
	{
		if (numberLayers < 50)
		{
			return 0;
		}
		return 1;
	}

	public virtual void SetFunctionParams()
	{
		SetFunctionParams(functionParams);
	}

	protected void SetFunctionParams(ConfigArray<int> configFunctionParams)
	{
		SetFunctionParams(configFunctionParams.AsList());
	}

	protected void SetFunctionParams(List<int> configFunctionParams)
	{
		functionParams = configFunctionParams;
	}

	private void InitSkillLevelValue()
	{
		m_skillLevel = 1;
		if (skillId > 0)
		{
			AliveData aliveData = p_sourceData;
			if (aliveData != null)
			{
				SkillProperty.Skill skill = aliveData.skillProperty.GetSkill(skillId);
				if (skill != null)
				{
					m_skillLevel = skill.skillLevel;
				}
				else
				{
					TDSkill data = TDBaseTable<TDSkillTable, TDSkill, int>.GetData(skillId);
					if (data != null && data.parentSkill > 0)
					{
						skill = aliveData?.skillProperty.GetSkill(data.parentSkill);
						if (skill != null)
						{
							m_skillLevel = skill.skillLevel;
						}
					}
				}
			}
		}
		m_skillsubEleValue = TDSkillsubEleValueTable.GetSkillsubEleValue(elementConfigId, skillId, m_skillLevel);
		if (m_skillsubEleValue.rowOffset != 0)
		{
			SkillLevelValueParam = m_skillsubEleValue.GetValueParam();
		}
	}

	public int FunctionParams(int index)
	{
		if (SkillLevelValueParam != null && SkillLevelValueParam.TryGetValue(index + 1, out var value))
		{
			return value;
		}
		if (index >= functionParams.Count)
		{
			return 0;
		}
		return functionParams.get_Item(index);
	}

	public virtual bool BeforeExecute()
	{
		if (maxCount <= 0)
		{
			return true;
		}
		AliveData aliveData = p_attackerData;
		if (aliveData != null)
		{
			List<BaseElement> injectedElements = aliveData.elementProperty.injectedElements;
			if (injectedElements.Count == 0)
			{
				return true;
			}
			int num = 0;
			for (int i = 0; i < injectedElements.Count; i++)
			{
				if (injectedElements.get_Item(i).elementId == elementId)
				{
					num++;
					if (num > maxCount)
					{
						injectedElements.get_Item(i).free = true;
						injectedElements.RemoveAt(i);
						i--;
					}
				}
			}
		}
		return true;
	}

	public virtual void CollectExecuteParams()
	{
	}

	public virtual void Execute()
	{
		ExecuteEffect();
	}

	public virtual void RemoteExecute()
	{
		ExecuteEffect();
	}

	public virtual void PreRemoteExecute()
	{
	}

	public virtual void OnProcessKiBoCard()
	{
		if ((kiBoApplyType & 2) != 0 && (kiBoApplyType & 1) != 0)
		{
			return;
		}
		AliveData data = executor.GetData<AliveData>();
		if (data.entityType != EEntityType.KiBo)
		{
			return;
		}
		switch (data.kiBoCardProperty.state)
		{
		case KiBoCardProperty.State.Card:
			if ((kiBoApplyType & 2) != 0)
			{
				SetPause("MixKiBoCard", MixBool.ETriState.None);
			}
			else
			{
				SetPause("MixKiBoCard", MixBool.ETriState.True);
			}
			break;
		case KiBoCardProperty.State.Battle:
			if ((kiBoApplyType & 1) != 0)
			{
				SetPause("MixKiBoCard", MixBool.ETriState.None);
			}
			else
			{
				SetPause("MixKiBoCard", MixBool.ETriState.True);
			}
			break;
		}
	}

	public virtual void ExecuteEffect()
	{
		if (Macro.log)
		{
			LogManager.Filter("[" + elementId + "]Ack:" + p_attacker?.entity.data.entityId + "  Exc:" + p_executor?.entity.data.entityId + "---Execute--" + categories + "--" + tag + "---" + ((endTime > 0f) ? (endTime - TimeManager.localTime).ToString() : "0") + "\nfree:" + free + "\ncombineType:" + combineType.ToString() + "\nstateType:" + stateType + "\nisLasting:" + isLasting + "\ntag:" + tag + "\neffectId:" + effectIds?.ToString() + "\nelementId:" + elementId + "\ncategory:" + categories + "\nlastTime:" + ((endTime > 0f) ? (endTime - TimeManager.localTime).ToString() : "0") + "\ncombineNumber:" + combineNumber, p_executor?.entity.data.entityId.ToString(), LogManager.ELogInfo.Element);
		}
		OnProcessKiBoCard();
		p_executed = true;
		DoSnapshot();
		AliveData aliveData = p_executeData;
		if (aliveData != null)
		{
			aliveData.elementProperty.existElements.Add(this);
			ElementMonitorManager.AddElement(aliveData.entityId, this);
		}
		if (maxCount > 0)
		{
			p_attackerData?.elementProperty.injectedElements.Add(this);
		}
		InitEffect();
		OnElementEffect();
	}

	protected void InitEffect()
	{
		if ((EffectManager.isHighEffectPerfomance && !(this is WeatherControlElement)) || !hasEffect)
		{
			return;
		}
		for (int i = 0; i < baseEffectParams.Count - 1; i += 2)
		{
			string text = "";
			long num = -1L;
			ConfigElementEffect eleEffect;
			if (p_executeData.entityType == EEntityType.Hero)
			{
				eleEffect = baseEffectParams[i + 1];
				num = eleEffect.GetPath().GetHashCode();
			}
			else
			{
				eleEffect = baseEffectParams[i];
				num = eleEffect.GetPath().GetHashCode();
			}
			if (!eleEffect.IsCurrentUnitEffect(p_attackerData))
			{
				continue;
			}
			text = eleEffect.GetPath();
			if (num == -1 || num == 0L)
			{
				continue;
			}
			MyFloat myFloat = MyFloat.Zero;
			if (customFloatParams.Count > 0 && elementType == EElementType.DamageElement)
			{
				myFloat = customFloatParams.get_Item(0);
			}
			Vector3 vector = Vector3.one;
			if (eleEffect.scale != MyVector3.zero)
			{
				vector = eleEffect.scale.ToVector3();
			}
			if (eleEffect.isScaleByCfg)
			{
				AliveData aliveData = p_executeData;
				if (aliveData != null)
				{
					TDUnit unitConfig = aliveData.unitConfig;
					if (unitConfig != null)
					{
						vector = vector * unitConfig.effectScale / 1000f;
					}
				}
			}
			EEffectRotateType rotateType = eleEffect.rotateType;
			MyQuaternion rot = MyQuaternion.identity;
			switch (rotateType)
			{
			case EEffectRotateType.Source:
				if (p_sourceData != null)
				{
					rot = p_sourceData.transform.rotation.ToMyQuaternion();
				}
				break;
			case EEffectRotateType.Self:
				if (p_attackerData != null)
				{
					rot = p_attackerData.transform.rotation.ToMyQuaternion();
				}
				break;
			case EEffectRotateType.Connection:
				if (p_attackerData != null)
				{
					rot = MyQuaternion.LookRotation(p_executeData.transform.position - p_attackerData.transform.position);
				}
				break;
			}
			if (string.IsNullOrEmpty(text))
			{
				break;
			}
			MyVector3 offset = eleEffect.offset;
			offset.y += myFloat;
			CreateEffect(eleEffect, offset, rot, vector, rotateType);
		}
	}

	public virtual void Update(float deltaTime, float timeScale)
	{
		deltaTime *= timeScale;
		duration += deltaTime;
		if (!isRemote)
		{
			OnUpdate(deltaTime);
		}
	}

	protected virtual void OnUpdate(float deltaTime)
	{
	}

	protected virtual void OnElementEffect()
	{
		if (p_executor.entity is AliveEntity aliveEntity)
		{
			ConfigArray<int> configArray = types;
			if (!(configArray == null) && configArray.Count != 0)
			{
				aliveEntity.handler.onElementEffectType?.Invoke(p_sourceData, p_executeData, configArray.AsList());
			}
		}
	}

	protected void CreateEffect(ConfigElementEffect eleEffect, Vector3 offset, MyQuaternion rot, Vector3 scale, EEffectRotateType rotateType)
	{
		List<EffectInfo> value;
		using (new ProfilerScopeName("BE.CreateEffect.pool"))
		{
			if (!effectIds.TryGetValue(eleEffect.GetPath(), out value))
			{
				value = AzurCollectionPool<List<EffectInfo>, EffectInfo>.Get();
				effectIds.Add(eleEffect.GetPath(), value);
			}
		}
		if (combineType != ECombineType.Overlying && value.Count > 0)
		{
			if (!eleEffect.retrigger)
			{
				return;
			}
			foreach (EffectInfo item2 in value)
			{
				ClearEffect(item2.effectId);
			}
		}
		if (value.Count >= numberLayers)
		{
			if (!eleEffect.retrigger || value.Count == 0)
			{
				return;
			}
			int effectId = value.get_Item(0).effectId;
			value.RemoveAt(0);
			ClearEffect(effectId);
		}
		int effectId2;
		using (new ProfilerScopeName("BE.CreateEffect.getEffectId"))
		{
			effectId2 = EffectManager.GetEffectId();
		}
		value.Add(new EffectInfo
		{
			effectId = effectId2,
			clearWithEffect = (eleEffect.overrideDuration == -1 || eleEffect.overrideDuration == 0)
		});
		string path = eleEffect.GetPath();
		using EffectTransmitArgs effectTransmitArgs = ClassManager.Get<EffectTransmitArgs>();
		using (new ProfilerScopeName("BE.CreateEffect.args"))
		{
			effectTransmitArgs.id = effectId2;
			effectTransmitArgs.effectSourceInfo = EffectSourceInfo.Create(EffectSourceType.Element, 0, elementId);
			effectTransmitArgs.bindType = (EEffectBindType)eleEffect.effectBindType;
			effectTransmitArgs.path = path;
			effectTransmitArgs.resourceId = path.GetHashCode();
			effectTransmitArgs.bindPoint = eleEffect.bindPoint;
			effectTransmitArgs.offset = offset;
			effectTransmitArgs.euler = (rot * Quaternion.Euler(eleEffect.euler)).eulerAngles;
			effectTransmitArgs.duration = eleEffect.overrideDuration;
			effectTransmitArgs.delayFrame = 0;
			effectTransmitArgs.delayFrame = p_executeData.currentFreezeFrameCount;
			effectTransmitArgs.freezeRotX = eleEffect.freezeRotX;
			effectTransmitArgs.freezeRotY = eleEffect.freezeRotY;
			effectTransmitArgs.freezeRotZ = eleEffect.freezeRotZ;
			effectTransmitArgs.scale = scale;
			effectTransmitArgs.isHitEffect = elementType == EElementType.DamageElement;
			effectTransmitArgs.mediaPackName = eleEffect.mediaPackName;
			if (!string.IsNullOrEmpty(eleEffect.audioPackName))
			{
				effectTransmitArgs.overrideAudio = true;
				effectTransmitArgs.audioPackName = eleEffect.audioPackName;
			}
			effectTransmitArgs.skillId = skillId;
			effectTransmitArgs.curSkillFrame = -1;
			effectTransmitArgs.rotateType = rotateType;
			effectTransmitArgs.playSpeedRatio = eleEffect.playSpeedRatio;
		}
		try
		{
			if (VisualizeDebugManager.GetMediaPackRecordStatus())
			{
				AliveData aliveData = p_attackerData;
				if (aliveData != null && aliveData.skillSyncInfo.curSkillId == skillId)
				{
					effectTransmitArgs.curSkillFrame = aliveData.skillSyncInfo.curFrame;
				}
				else
				{
					AliveData aliveData2 = p_sourceData;
					if (aliveData2 != null && aliveData2.skillSyncInfo.curSkillId == skillId)
					{
						effectTransmitArgs.curSkillFrame = aliveData2.skillSyncInfo.curFrame;
					}
				}
			}
		}
		catch (Exception)
		{
		}
		using (new ProfilerScopeName("BE.CreateEffect.transmit"))
		{
			if (m_effectExecutorHandler != null && m_effectExecutorHandler.IsValid())
			{
				m_effectExecutorHandler.entity.Transmit(ETransmitType.CreateEffect, effectTransmitArgs);
			}
			else
			{
				p_executor.entity.Transmit(ETransmitType.CreateEffect, effectTransmitArgs);
			}
		}
		EffectInfo item = new EffectInfo
		{
			effectId = effectId2,
			clearWithEffect = (eleEffect.overrideDuration == -1 || eleEffect.overrideDuration == 0),
			effectHandleRef = effectTransmitArgs.effectHandleRef
		};
		value.Add(item);
	}

	protected void ClearEffect()
	{
		if (hasEffect)
		{
			foreach (System.Collections.Generic.KeyValuePair<string, List<EffectInfo>> effectId in effectIds)
			{
				foreach (EffectInfo item in effectId.Value)
				{
					if (item.clearWithEffect)
					{
						ClearEffect(item.effectId);
					}
				}
			}
		}
		foreach (System.Collections.Generic.KeyValuePair<string, List<EffectInfo>> effectId2 in effectIds)
		{
			AzurCollectionPool<List<EffectInfo>, EffectInfo>.Release(effectId2.Value);
		}
		effectIds.Clear();
	}

	protected void ClearAllEffectsImmediately()
	{
		if (hasEffect)
		{
			HashSet<int> hashSet = new HashSet<int>();
			foreach (System.Collections.Generic.KeyValuePair<string, List<EffectInfo>> effectId in effectIds)
			{
				foreach (EffectInfo item in effectId.Value)
				{
					if (!hashSet.Add(item.effectId))
					{
						continue;
					}
					using EffectTransmitArgs effectTransmitArgs = ClassManager.Get<EffectTransmitArgs>();
					effectTransmitArgs.id = item.effectId;
					if (m_effectExecutorHandler != null && m_effectExecutorHandler.IsValid())
					{
						m_effectExecutorHandler.entity.Transmit(ETransmitType.RemoveEffectImmediately, effectTransmitArgs);
					}
					else
					{
						p_executor.entity.Transmit(ETransmitType.RemoveEffectImmediately, effectTransmitArgs);
					}
				}
			}
		}
		foreach (System.Collections.Generic.KeyValuePair<string, List<EffectInfo>> effectId2 in effectIds)
		{
			AzurCollectionPool<List<EffectInfo>, EffectInfo>.Release(effectId2.Value);
		}
		effectIds.Clear();
	}

	protected void ClearEffect(int id)
	{
		using EffectTransmitArgs effectTransmitArgs = ClassManager.Get<EffectTransmitArgs>();
		effectTransmitArgs.id = id;
		if (m_effectExecutorHandler != null && m_effectExecutorHandler.IsValid())
		{
			m_effectExecutorHandler.entity.Transmit(ETransmitType.RemoveEffect, effectTransmitArgs);
		}
		else
		{
			p_executor.entity.Transmit(ETransmitType.RemoveEffect, effectTransmitArgs);
		}
	}

	protected void SetAttacker(EntityHandle attacker)
	{
		m_attackerHandler = attacker;
		p_attackerEntityID = (attacker?.entity?.data?.entityId).GetValueOrDefault();
	}

	protected void SetSource(EntityHandle source)
	{
		m_sourceHandler = source;
		p_sourceEntityID = (source?.entity?.data?.entityId).GetValueOrDefault();
		p_sourcePlayerEntityID = (source?.entity?.data?.playerId).GetValueOrDefault();
		p_sourceID = 0uL;
		Entity entity = source?.entity;
		if (!(entity is HeroEntity heroEntity))
		{
			if (entity is PetEntity petEntity)
			{
				p_sourceID = petEntity.data.UUID;
			}
		}
		else
		{
			p_sourceID = heroEntity.data.UUID;
		}
	}

	public virtual void SetExecutor(BaseElement sourceElement, EntityHandle sourceExecutor)
	{
		m_executorHandler = sourceExecutor;
		p_executeEntityID = p_executeData?.entityId ?? 0;
		EntityHandle entityHandle = sourceElement.GetAttacker();
		EntityHandle entityHandle2 = sourceElement.GetSource();
		EntityHandle entityHandle3 = sourceElement.GetCreator();
		if (entityHandle != null)
		{
			m_attackerHandler = entityHandle;
		}
		if ((entityHandle3 ?? entityHandle) != null)
		{
			m_creatorHandler = entityHandle3 ?? entityHandle;
		}
		p_attackerEntityID = sourceElement.p_attackerEntityID;
		p_sourceEntityID = sourceElement.p_sourceEntityID;
		p_sourcePlayerEntityID = sourceElement.p_sourcePlayerEntityID;
		if (entityHandle2 == null)
		{
			if (entityHandle != null)
			{
				m_sourceHandler = entityHandle;
			}
			return;
		}
		m_sourceHandler = entityHandle2;
		Entity entity = p_source.entity;
		if (!(entity is HeroEntity heroEntity))
		{
			if (entity is PetEntity petEntity)
			{
				p_sourceID = petEntity.data.UUID;
			}
		}
		else
		{
			p_sourceID = heroEntity.data.UUID;
		}
	}

	public virtual void SetExecutor(EntityHandle attacker, EntityHandle executor, EntityHandle source = null, EntityHandle creator = null)
	{
		m_attackerHandler = attacker;
		m_executorHandler = executor;
		m_creatorHandler = creator ?? attacker;
		p_executeEntityID = p_executeData?.entityId ?? 0;
		p_attackerEntityID = (attacker?.entity?.data?.entityId).GetValueOrDefault();
		p_sourceEntityID = (source?.entity?.data?.entityId).GetValueOrDefault();
		p_sourcePlayerEntityID = (source?.entity?.data?.playerId).GetValueOrDefault();
		if (source == null)
		{
			m_sourceHandler = attacker;
			return;
		}
		m_sourceHandler = source;
		Entity entity = p_source.entity;
		if (!(entity is HeroEntity heroEntity))
		{
			if (entity is PetEntity petEntity)
			{
				p_sourceID = petEntity.data.UUID;
			}
		}
		else
		{
			p_sourceID = heroEntity.data.UUID;
		}
	}

	private void InitSkillInfo()
	{
		if (skillId != 0 && m_attackerHandler.entity is AliveEntity aliveEntity)
		{
			SkillProperty.Skill skill = aliveEntity.data.skillProperty.GetSkill(skillId);
			if (skill != null)
			{
				skillInfo = new SkillInfo
				{
					skillId = skill.id,
					sourceParam = sourceParam,
					skillSlot = aliveEntity.data.skillProperty.GetSlotBySkillID(skillId)
				};
			}
		}
	}

	protected MyFloat CheckIsForever(MyFloat time)
	{
		if (time == -1 || time == 114514)
		{
			forever = true;
			return 114514;
		}
		return time;
	}

	protected float CheckIsForeverFloat(float time)
	{
		if (time == -1f || time == 114514f)
		{
			forever = true;
			return 114514f;
		}
		return time;
	}

	[BlackList]
	public abstract void Parse(ConfigObject param, SkillSourceStruct source, CustomBattleVerifyInfo verifyInf);

	[BlackList]
	protected void ParseBase<T>(T param, SkillSourceStruct source, CustomBattleVerifyInfo verifyInf) where T : unmanaged, IConfigTElementParams, IAzurConfig
	{
		if (!param.isValidConfig)
		{
			MJLog.LogError("Element Parse error: param is invalid!");
			return;
		}
		elementVerifyInfo = verifyInf;
		free = false;
		kiBoApplyType = (int)param.kiBoApplyType;
		beginLocalTime = TimeManager.localTime;
		executeTargetType = param.executeTargetType;
		duration = 0f;
		numberLayers = 1;
		skillId = source.skillId;
		skillIndex = source.skillIndex;
		int key = source.skillId;
		sourceParam = source.sourceParam ?? ((source.skillId == 0) ? 0 : BuffService.BuildSourceParam(ElemSourceBehaviorType.ElemSourceBehaviorTypeSkillId, source.skillId));
		skillInfo = new SkillInfo
		{
			skillId = source.skillId,
			sourceParam = sourceParam
		};
		config = param.AsConfigObject();
		types = param.types;
		elementConfigId = param.elementConfigId;
		baseEffectParams = param.baseEffectParams;
		elementType = param.elementType;
		cancelWithTags = param.cancelWithTags;
		elementNameVS = param.elementNameVS;
		mutuallyExclusiveId = param.mutuallyExclusiveId;
		baseIntParams = param.baseIntParams;
		functionParams = param.functionParams.AsList();
		elementId = param.elementConfigId;
		isOnSkillStopRelease = SkillUtility.IsElementReleaseOnSkillStop(key, elementId);
		if (uniqueId == 0L)
		{
			uniqueId = ServiceProxy.Instance.Get<BuffService>().GetElementIndex();
		}
		combineType = param.combineType;
		combineNumber = param.combineNumber;
		stateType = param.stateType;
		isLasting = param.isLasting;
		exitBattleClear = param.exitBattleClear;
		clearType = param.clearType;
		affectedEntityType = (EEntityTypeFilter)param.affectedEntityTypeData;
		ProxyManager proxyCenter = AzurWorld.proxyCenter;
		if (proxyCenter != null && proxyCenter.curProxy?.proxyType == EWorldType.NestCoop)
		{
			EEntityTypeFilter nestCoopIgnoreEntityFilter = TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetData(key).GetNestCoopIgnoreEntityFilter();
			affectedEntityType &= ~nestCoopIgnoreEntityFilter;
		}
		maxCount = param.maxCount;
		fromPlayerUniqueId = 0uL;
		customFloatParams.Clear();
		tags.Clear();
		categories = 0;
		for (int i = 0; i < param.types.Count; i++)
		{
			if (param.types[i] == 501)
			{
				forever = true;
			}
			tags.Add(param.types[i]);
			categories |= 1 << param.types[i];
		}
		hasEffect = false;
		if (param.baseEffectParams.Count > 0)
		{
			hasEffect = true;
		}
		free = false;
		snapshot = param.snapshot;
		InitSkillInfo();
		InitSkillLevelValue();
		InitTotalTime();
	}

	private void InitTotalTime()
	{
		OnInitTotalTime();
		if (m_skillsubEleValue != null && m_skillsubEleValue.overrideDuration != 0)
		{
			totalTime = (float)m_skillsubEleValue.overrideDuration / 1000f;
		}
	}

	protected virtual void OnInitTotalTime()
	{
	}

	protected IElement ParseChild(UObjectId uid)
	{
		return ElementRuntimeTypeMap.ParseToElement(uid);
	}

	protected IElement ParseChild(ConfigObject config)
	{
		return ElementRuntimeTypeMap.ParseToElement(config);
	}

	public virtual void Combine(IElement element)
	{
		if (!Macro.log)
		{
			return;
		}
		Entity entity = p_attacker.entity;
		if (entity != null && entity.data != null)
		{
			entity = p_executor.entity;
			if (entity != null && entity.data != null)
			{
				LogManager.Filter("[" + elementId + "]  Ack:" + p_attacker.entity.data.entityId + "  Exc:" + p_executor.entity.data.entityId + "---Combine--" + categories + "--" + tag + "---" + endTime + "---" + stateType, p_executor.entity.data.entityId.ToString(), LogManager.ELogInfo.Element);
			}
		}
	}

	public virtual void CopyTo(ref IElement element)
	{
		element.free = free;
		element.isRemote = isRemote;
		element.uniqueId = ServiceProxy.Instance.Get<BuffService>().GetElementIndex();
		element.skillId = skillId;
		element.skillIndex = skillIndex;
		element.config = config;
		element.elementConfigId = elementConfigId;
		element.baseEffectParams = baseEffectParams;
		element.elementType = elementType;
		element.types = types;
		element.baseIntParams = baseIntParams;
		element.cancelWithTags = cancelWithTags;
		element.elementNameVS = elementNameVS;
		element.mutuallyExclusiveId = mutuallyExclusiveId;
		element.elementId = elementId;
		element.tag = tag;
		element.RemoveWhenSwitchClient = RemoveWhenSwitchClient;
		element.combineType = combineType;
		element.combineNumber = combineNumber;
		element.stateType = stateType;
		element.isLasting = isLasting;
		element.tags.Clear();
		element.tags.AddRange(tags);
		element.categories = categories;
		element.forever = forever;
		((BaseElement)element).totalTime = totalTime;
		element.snapshot = snapshot;
		element.snapshotKey = snapshotKey;
		element.inheritSnapshot = inheritSnapshot;
		element.exitBattleClear = exitBattleClear;
		element.clearType = clearType;
		element.maxCount = maxCount;
		element.affectedEntityType = affectedEntityType;
		element.executeTargetType = executeTargetType;
		element.customFloatParams.Clear();
		for (int i = 0; i < customFloatParams.Count; i++)
		{
			element.customFloatParams.Add(customFloatParams.get_Item(i));
		}
		element.numberLayers = numberLayers;
		element.hasEffect = hasEffect;
		element.SetExecutor(this, p_executor);
		element.functionParams = m_functionParams;
		element.parentUniqueId = parentUniqueId;
		if (parentUniqueId != 0L)
		{
			(m_attackerHandler?.GetEntity<AliveEntity>()?.data.elementProperty.GetExistByUniqueId(parentUniqueId))?.SetChildElement(element);
		}
	}

	public virtual void CopyAllDataTo(ref IElement element)
	{
		CopyTo(ref element);
		CopyRunningDataTo(ref element);
	}

	public virtual void CopyRunningDataTo(ref IElement element)
	{
		element.fromPlayerUniqueId = fromPlayerUniqueId;
		(element as BaseElement).SkillLevelValueParam = SkillLevelValueParam;
	}

	public virtual void DecreaseLayer(int count)
	{
		DecreaseLayer(count, checkTeam: true);
	}

	public virtual void DecreaseLayer(int count, bool checkTeam)
	{
		if (isTeamElement & checkTeam)
		{
			HandleTeamElementLayer(0, count);
		}
		else
		{
			HandleDecreaseLayer(count);
		}
	}

	public void HandleDecreaseLayer(int count)
	{
		HandleDecreaseLayer(count, canRecover: true);
	}

	public void HandleDecreaseLayer(int count, bool canRecover)
	{
		int layersBefore = numberLayers;
		numberLayers -= count;
		if (numberLayers <= 0)
		{
			numberLayers = 0;
			free = true;
		}
		OnLayerDecreased(layersBefore, canRecover);
		ElementEventInfo info = new ElementEventInfo
		{
			numberLayers = numberLayers,
			configId = elementId,
			uid = uniqueId
		};
		(executor.entity.handler as AliveHandler)?.elementEventHandler.BroadCastElementEvent(info);
	}

	protected virtual void OnLayerDecreased(int layersBefore, bool canRecover)
	{
	}

	public virtual void SetLayer(int count)
	{
		if (isTeamElement)
		{
			HandleTeamElementLayer(1, count);
		}
		else
		{
			HandleSetLayer(count);
		}
	}

	public void HandleSetLayer(int count)
	{
		int val = MyMath.Max(combineNumber, 1);
		numberLayers = count;
		numberLayers = MyMath.Min(val, numberLayers);
		ElementEventInfo info = new ElementEventInfo
		{
			numberLayers = numberLayers,
			configId = elementId,
			uid = uniqueId
		};
		(executor.entity.handler as AliveHandler)?.elementEventHandler.BroadCastElementEvent(info);
	}

	public void HandleTeamElementLayer(int operate, int count)
	{
		HandleTeamElementLayer(operate, count, canRecover: true);
	}

	public void HandleTeamElementLayer(int operate, int count, bool canRecover)
	{
		if (p_executeData.entityType == EEntityType.Player)
		{
			switch (operate)
			{
			case 0:
				HandleDecreaseLayer(count, canRecover);
				break;
			case 1:
				HandleSetLayer(count);
				break;
			}
			List<EntityHandle> list = new List<EntityHandle>();
			bool num = types.Contains(1000) || types.Contains(1001);
			bool flag = types.Contains(1000) || types.Contains(1002);
			if (num)
			{
				foreach (EntityHandle allLocalHero in EntityManager.GetAllLocalHeroes())
				{
					list.Add(allLocalHero);
				}
			}
			if (flag)
			{
				if (EntityManager.ControllingEntity.GetEntity<AliveEntity>().state.GetCurrentStateType() == EFsmStateType.Ride)
				{
					EntityHandle mountEntity = EntityManager.MainPlayer.GetEntity<PlayerEntity>().data.mountEntity;
					list.Add(mountEntity);
				}
				foreach (EntityHandle allLocalPet in EntityManager.GetAllLocalPets())
				{
					list.Add(allLocalPet);
				}
				foreach (EntityHandle item in EntityManager.GetAllPlayerKibo(executor))
				{
					list.Add(item);
				}
			}
			{
				foreach (EntityHandle item2 in list)
				{
					foreach (IElement element in item2.entity.GetSystem<AliveElementSystem>().elementList)
					{
						if (element.fromPlayerUniqueId == fromPlayerUniqueId)
						{
							switch (operate)
							{
							case 0:
								(element as BaseElement).HandleDecreaseLayer(count, canRecover);
								break;
							case 1:
								(element as BaseElement).HandleSetLayer(count);
								break;
							}
						}
					}
				}
				return;
			}
		}
		foreach (IElement element2 in EntityManager.MainPlayer.entity.GetSystem<AliveElementSystem>().elementList)
		{
			if (element2.fromPlayerUniqueId != fromPlayerUniqueId)
			{
				continue;
			}
			switch (operate)
			{
			case 0:
			{
				if (canRecover)
				{
					element2.DecreaseLayer(count);
					break;
				}
				BaseElement baseElement = element2 as BaseElement;
				if (baseElement.isTeamElement)
				{
					baseElement.HandleTeamElementLayer(operate, count, canRecover: false);
				}
				else
				{
					baseElement.HandleDecreaseLayer(count, canRecover: false);
				}
				break;
			}
			case 1:
				element2.SetLayer(count);
				break;
			}
			return;
		}
		switch (operate)
		{
		case 0:
			HandleDecreaseLayer(count, canRecover);
			break;
		case 1:
			HandleSetLayer(count);
			break;
		}
	}

	public void ExecuteElementEvent()
	{
		ElementEventInfo info = new ElementEventInfo
		{
			numberLayers = numberLayers,
			configId = elementId,
			uid = uniqueId
		};
		(executor.entity.handler as AliveHandler)?.elementEventHandler.BroadCastElementEvent(info);
	}

	public virtual void SetCurrentCollisionInfo(CollisionInfo collisionInfo)
	{
	}

	public virtual CollisionInfo GetCurrentCollisionInfo()
	{
		return default;
	}

	public virtual AttackPointInfo GetCurrentAttackPointInfo()
	{
		return AttackPointInfo.instance;
	}

	public virtual void SetChildElement(IElement element)
	{
	}

	public virtual void CollectAttributeEntries(List<AttributeEntry> attributeEntries)
	{
	}

	public virtual void OverrideAttributeEntries(List<AttributeEntry> attributeEntries)
	{
	}

	public virtual void OnSycServerElementData(SCElementDataSync scElementDataSync)
	{
	}

	public void FillFunctionParams()
	{
	}

	protected void DoSnapshot()
	{
		if (snapshot)
		{
			if (!inheritSnapshot)
			{
				snapshotKey = uniqueId;
			}
			TrySnapshot(p_attackerEntityID, p_attackerData, ESnapshotRole.Attacker);
			TrySnapshot(p_sourceEntityID, p_sourceData, ESnapshotRole.Source);
			TrySnapshot(p_executeEntityID, p_executeData, ESnapshotRole.Execute);
			TrySnapshot(p_sourcePlayerEntityID, p_sourceData, ESnapshotRole.SourcePlayer);
		}
	}

	private void TrySnapshot(int entityId, AliveData data, ESnapshotRole role)
	{
		if (entityId != 0 && !Singleton<SnapshotPropertyManager>.Instance.HasSnapshot(entityId, snapshotKey))
		{
			Singleton<SnapshotPropertyManager>.Instance.AddSnapshot(entityId, snapshotKey, data);
		}
	}

	private void RemoveSnapShot()
	{
		if (snapshot)
		{
			if (p_attackerEntityID != 0)
			{
				Singleton<SnapshotPropertyManager>.Instance.RemoveSnapShot(p_attackerEntityID, snapshotKey);
			}
			if (p_sourceEntityID != 0)
			{
				Singleton<SnapshotPropertyManager>.Instance.RemoveSnapShot(p_sourceEntityID, snapshotKey);
			}
			if (p_executeEntityID != 0)
			{
				Singleton<SnapshotPropertyManager>.Instance.RemoveSnapShot(p_executeEntityID, snapshotKey);
			}
			if (p_sourcePlayerEntityID != 0)
			{
				Singleton<SnapshotPropertyManager>.Instance.RemoveSnapShot(p_sourcePlayerEntityID, snapshotKey);
			}
		}
	}

	public virtual void OnReset()
	{
		if (isRemote)
		{
			OnRemoteReset_Internal();
		}
		else
		{
			OnResetCallback?.Invoke(uniqueId);
			OnReset_Internal();
		}
		BuffService.MultipleSyncElement(2, this);
		Unregister();
		using (ElementWillFreeTransmitArgs elementWillFreeTransmitArgs = ClassManager.Get<ElementWillFreeTransmitArgs>())
		{
			elementWillFreeTransmitArgs.Element = this;
			p_executor?.entity?.Transmit(ETransmitType.ElementWillFree, elementWillFreeTransmitArgs);
		}
		RemoveSnapShot();
		if (p_executed)
		{
			_ = Macro.log;
			ClearEffect();
			AliveData aliveData = p_executeData;
			if (aliveData != null)
			{
				aliveData.elementProperty.existElements.Remove(this);
				ElementMonitorManager.RemoveElement(aliveData.entityId, this);
			}
			if (maxCount > 0)
			{
				p_attackerData?.elementProperty.injectedElements.Remove(this);
			}
		}
		ClassManager.Free(syncInfo);
		m_free = true;
		isFromStackElement = false;
		forever = false;
		RemoveWhenSwitchClient = false;
		duration = 0f;
		uniqueId = 0uL;
		parentUniqueId = 0uL;
		numberLayers = 0;
		if (m_isPause != null)
		{
			ClassManager.Free(m_isPause);
			m_isPause = null;
		}
		customReboundId = 0uL;
		kiBoApplyType = 1;
		elementId = 0;
		config = default;
		elementConfigId = 0;
		baseEffectParams = default;
		elementType = EElementType.None;
		types = default;
		baseIntParams = default;
		cancelWithTags = default;
		elementNameVS = default;
		effectIds.Clear();
		sourceParam = 0uL;
		tag = 0;
		combineType = ECombineType.None;
		affectedEntityType = EEntityTypeFilter.ALL;
		stateType = 0;
		combineNumber = 0;
		totalTime = 0f;
		duration = 0f;
		forever = false;
		isLasting = false;
		hasEffect = false;
		m_attackerHandler = null;
		m_executorHandler = null;
		m_effectExecutorHandler = null;
		m_creatorHandler = null;
		m_sourceHandler = null;
		p_sourceID = 0uL;
		p_executeEntityID = 0;
		p_attackerEntityID = 0;
		p_sourceEntityID = 0;
		p_sourcePlayerEntityID = 0;
		p_executed = false;
		snapshot = false;
		snapshotKey = 0uL;
		inheritSnapshot = false;
		isRemote = false;
		OnResetCallback = null;
		SkillLevelValueParam = null;
		m_skillLevel = 0;
		m_skillsubEleValue = default;
	}

	protected virtual void OnReset_Internal()
	{
	}

	protected virtual void OnRemoteReset_Internal()
	{
	}

	public virtual void Filtered()
	{
		free = true;
		if (Macro.log)
		{
			LogManager.Filter("[" + TimeManager.localTime / 1000f + "]  Ack:" + p_attacker?.entity.data.entityId + "  Exc:" + p_executor.entity.data.entityId + "---filter--" + categories + "--" + tag, p_executor.entity.data.entityId.ToString(), LogManager.ELogInfo.Element);
		}
	}

	public virtual EntityHandle GetSource()
	{
		return p_source;
	}

	public virtual EntityHandle GetAttacker()
	{
		return p_attacker;
	}

	public virtual EntityHandle GetExecutor()
	{
		return p_executor;
	}

	public virtual EntityHandle GetCreator()
	{
		return p_creator;
	}

	public virtual void SetPlayerId()
	{
	}

	public int GetSourceEntityID()
	{
		return p_sourceEntityID;
	}

	public int GetSourcePlayerEntityID()
	{
		return p_sourcePlayerEntityID;
	}

	public int GetExecutorEntityID()
	{
		return p_executeEntityID;
	}

	public int GetAttackerEntityID()
	{
		return p_attackerEntityID;
	}

	int IFormulaElement.GetAttackerEntityID()
	{
		return GetAttackerEntityID();
	}

	int IFormulaElement.GetExecutorEntityID()
	{
		return GetExecutorEntityID();
	}

	int IFormulaElement.GetSourceEntityID()
	{
		return GetSourceEntityID();
	}

	int IFormulaElement.GetSourcePlayerEntityID()
	{
		return GetSourcePlayerEntityID();
	}
}
