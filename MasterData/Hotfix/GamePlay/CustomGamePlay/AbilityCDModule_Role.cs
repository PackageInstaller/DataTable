#define LOG_WARNING
using CSnap.Core;
using CSnap.Math;
using CSnapCheat;
using CustomGamePlay.MessageService;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

public class AbilityCDModule_Role : IAbilityCDModule, IResetable
{
	private EAbilityCdFreezeMode _eAbilityCdFreezeMode;

	private float _freezeCountdown;

	public ObscuredFloat _LastActiveTime;

	private ObscuredFloat MinUsageBetweenTime;

	private AbilityCfg m_AbilityCfg;

	private World m_world;

	private uint OwnerEntityId;

	public int UsageCount { get; set; }

	public int MaxUsageCount { get; set; }

	public int PreConsumeUsageCount { get; set; }

	public float CDTimeHandle { get; set; }

	public float PublicCD { get; set; }

	public float MaxPublicCD { get; set; }

	public float CdTime { get; set; }

	public float BaseCDTime { get; set; }

	public ObscuredFloat LastActiveTime
	{
		get
		{
			return _LastActiveTime;
		}
		set
		{
			_LastActiveTime = value;
		}
	}

	public bool IsCdFrozen => _eAbilityCdFreezeMode != EAbilityCdFreezeMode.None;

	public void Reset()
	{
		UsageCount = 0;
		MaxUsageCount = 0;
		PreConsumeUsageCount = 0;
		CDTimeHandle = 0f;
		PublicCD = 0f;
		MaxPublicCD = 0f;
		CdTime = 0f;
		LastActiveTime = 0f;
		MinUsageBetweenTime = 0f;
		m_AbilityCfg = null;
		m_world = null;
		OwnerEntityId = 0u;
		_eAbilityCdFreezeMode = EAbilityCdFreezeMode.None;
		_freezeCountdown = 0f;
	}

	public void Init(World world, uint OwnerEntityId, AbilityCfg AbilityCfg)
	{
		m_world = world;
		this.OwnerEntityId = OwnerEntityId;
		m_AbilityCfg = AbilityCfg;
		RefreshMinBetweenTimeByProperty(default);
		UsageCount = AbilityCfg.InitialCount;
		RefreshMaxUsageCount();
		SetCDTime(AbilityCfg.CdTime);
		InitAbilityPropertyChangeNotify(world, OwnerEntityId);
	}

	public void OnExecute(out bool isCdStatuseChange)
	{
		isCdStatuseChange = false;
		float currentFrameCommandFrameInterval = m_world.CurrentFrameCommandFrameInterval;
		UpdateCdFreeze(currentFrameCommandFrameInterval);
		if ((_eAbilityCdFreezeMode == EAbilityCdFreezeMode.None || UsageCount < MaxUsageCount - 1) && UsageCount < MaxUsageCount)
		{
			CDTimeHandle += currentFrameCommandFrameInterval;
		}
		if (CDTimeHandle >= CdTime)
		{
			isCdStatuseChange = true;
			OnExitCD(m_world, OwnerEntityId, UsageCount, m_AbilityCfg.SlotType);
			UsageCount++;
			if (UsageCount < MaxUsageCount)
			{
				CDTimeHandle -= CdTime;
			}
			else
			{
				CDTimeHandle = 0f;
			}
		}
		if (PublicCD >= 0f)
		{
			PublicCD -= currentFrameCommandFrameInterval;
			if (PublicCD <= 0f)
			{
				PublicCD = 0f;
			}
		}
	}

	private void OnExitCD(World world, uint OwnerEntityId, int prevUsageCount, EAbilitySlotType slotType)
	{
		if (prevUsageCount <= 0)
		{
			FAbilityExitCdEventParam args = new FAbilityExitCdEventParam
			{
				EntityId = OwnerEntityId,
				SlotType = slotType
			};
			world.GetService<IMessageSystem>("MessageService")?.DoBroadCast(9103u, OwnerEntityId, args);
		}
	}

	public void OnAbilityActive()
	{
		LastActiveTime = (float)m_world.CommandFrame * m_world.ConstantCommandFrameInterval;
	}

	public void ChangeAbilityUseCount(int changeNum, bool isTriggerNotify)
	{
		UsageCount += changeNum;
		UsageCount = math.clamp(UsageCount, 0, MaxUsageCount);
		if (UsageCount == MaxUsageCount)
		{
			CDTimeHandle = 0f;
		}
		if (isTriggerNotify)
		{
			SendRefreshUICDEvent();
		}
	}

	public void ChangeAbilityUseCount_Pre(int changeNum)
	{
		PreConsumeUsageCount += changeNum;
	}

	public void RefillUsageCount()
	{
		UsageCount = MaxUsageCount;
		CDTimeHandle = 0f;
		UnfreezeCd();
	}

	public void FreezeCdForDuration(float duration)
	{
		if (!(duration <= 0f))
		{
			_eAbilityCdFreezeMode = EAbilityCdFreezeMode.FixedFreezeCd;
			_freezeCountdown = duration;
		}
	}

	public void UnfreezeCd()
	{
		_eAbilityCdFreezeMode = EAbilityCdFreezeMode.None;
		_freezeCountdown = 0f;
		FAbilityEnterCdEventParam args = new FAbilityEnterCdEventParam
		{
			CdTime = CdTime,
			AbilityCdTime = CdTime,
			EnterCdReason = EAbilityEnterCdReason.AbilityCd,
			EntityId = OwnerEntityId,
			SlotType = m_AbilityCfg.SlotType
		};
		m_world.GetService<IMessageSystem>("MessageService")?.DoBroadCast(9108u, OwnerEntityId, args);
	}

	private void UpdateCdFreeze(float deltaTime)
	{
		switch (_eAbilityCdFreezeMode)
		{
		case EAbilityCdFreezeMode.None:
			break;
		case EAbilityCdFreezeMode.FreezeCdUntilPhaseEnd:
			break;
		case EAbilityCdFreezeMode.FixedFreezeCd:
			_freezeCountdown -= deltaTime;
			if (_freezeCountdown <= 0f)
			{
				UnfreezeCd();
			}
			break;
		}
	}

	public void OnServerConfirm()
	{
		ChangeAbilityUseCount(-PreConsumeUsageCount, isTriggerNotify: false);
		PreConsumeUsageCount = 0;
	}

	public void ClearPreConsumeUsageCount()
	{
		PreConsumeUsageCount = 0;
	}

	public void SetCDTime(float cd)
	{
		BaseCDTime = cd;
		CdTime = GamePlayStaticUtils.ApplyPropertyModifier(m_world, EPropertyEnum.AbilityCd, BaseCDTime, OwnerEntityId, m_AbilityCfg.AbilityTag);
		float finalPropertyValue = GamePlayStaticUtils.GetFinalPropertyValue(m_world, OwnerEntityId, EPropertyEnum.AbilityCdRate, m_AbilityCfg.AbilityTag);
		float finalPropertyValue2 = GamePlayStaticUtils.GetFinalPropertyValue(m_world, OwnerEntityId, EPropertyEnum.AbilityCdReductionRate, m_AbilityCfg.AbilityTag);
		CdTime = CdTime * (1f + finalPropertyValue) / (1f + finalPropertyValue2);
	}

	private void RefreshCDTimeByProperty(PropertyChangeInfo _)
	{
		float cdTime = CdTime;
		float num = CdTime - CDTimeHandle;
		SetCDTime(BaseCDTime);
		float cdTime2 = CdTime;
		if (cdTime > 0.001f)
		{
			float num2 = num * cdTime2 / cdTime;
			CDTimeHandle = CdTime - num2;
			CDTimeHandle = math.clamp(CDTimeHandle, 0f, CdTime);
		}
		float cdTime3 = CdTime;
		float cDTimeHandle = CDTimeHandle;
		SendRefreshUICDEvent();
	}

	public EAbilityTriggerResult CheckCd(World world, bool isDebug = false)
	{
		if (world == null)
		{
			if (isDebug)
			{
				Log.Warning($"[Ability]Ability{m_AbilityCfg.AbilityID},Entity{OwnerEntityId},Trigger Failed Because world is NULL");
			}
			return EAbilityTriggerResult.SYS_ERROR;
		}
		if (UsageCount < 1)
		{
			return EAbilityTriggerResult.USAGE_NOT_AVAILABLE;
		}
		_ = (float)MinUsageBetweenTime;
		GamePlayStaticUtils.GetFinalPropertyValue(m_world, OwnerEntityId, EPropertyEnum.AbilityBetweenTimeRate, m_AbilityCfg.AbilityTag);
		if ((float)m_world.CommandFrame * m_world.ConstantCommandFrameInterval - (float)LastActiveTime < (float)MinUsageBetweenTime)
		{
			return EAbilityTriggerResult.USAGE_BETWEEN_TIME;
		}
		if (PublicCD >= 0.0001f)
		{
			return EAbilityTriggerResult.PUBLIC_CD;
		}
		return EAbilityTriggerResult.SUCCESS;
	}

	public void TriggerPublicCDOutSide(float cdTime)
	{
		if (m_world != null)
		{
			GamePlayTagContainerCfg matchTag = null;
			if (m_AbilityCfg != null)
			{
				matchTag = m_AbilityCfg.AbilityTag;
			}
			cdTime = GamePlayStaticUtils.ApplyPropertyModifier(m_world, EPropertyEnum.AbilityPublicCd, cdTime, OwnerEntityId, matchTag);
			if (cdTime <= 0f)
			{
				cdTime = 0f;
			}
			PublicCD = cdTime;
			MaxPublicCD = cdTime;
			FAbilityEnterCdEventParam args = new FAbilityEnterCdEventParam
			{
				CdTime = cdTime,
				AbilityCdTime = CdTime,
				EnterCdReason = EAbilityEnterCdReason.PublicCd,
				EntityId = OwnerEntityId,
				SlotType = m_AbilityCfg.SlotType
			};
			m_world.GetService<IMessageSystem>("MessageService")?.DoBroadCast(9102u, OwnerEntityId, args);
		}
	}

	public void OnRemove()
	{
		UnRegisterAbilityPropertyEvent(m_world, OwnerEntityId);
	}

	private void InitAbilityPropertyChangeNotify(World world, uint OwnerEntityId)
	{
		if (world != null && world.GetEntity(OwnerEntityId) != null)
		{
			PropertyComponent component = world.GetEntity(OwnerEntityId).GetComponent<PropertyComponent, Game>();
			if (component != null)
			{
				component.RegisterOnValueChangeEvent(EPropertyEnum.CarrierAbilityUsageCountCoe, RefreshMaxUsageCountByProperty);
				component.RegisterOnValueChangeEvent(EPropertyEnum.AbilityCd, RefreshCDTimeByProperty);
				component.RegisterOnValueChangeEvent(EPropertyEnum.AbilityCdRate, RefreshCDTimeByProperty);
				component.RegisterOnValueChangeEvent(EPropertyEnum.AbilityCdReductionRate, RefreshCDTimeByProperty);
				component.RegisterOnValueChangeEvent(EPropertyEnum.AbilityBetweenTimeRate, RefreshMinBetweenTimeByProperty);
			}
		}
	}

	private void UnRegisterAbilityPropertyEvent(World world, uint OwnerEntityId)
	{
		if (world != null && world.GetEntity(OwnerEntityId) != null)
		{
			PropertyComponent component = world.GetEntity(OwnerEntityId).GetComponent<PropertyComponent, Game>();
			if (component != null)
			{
				component.UnRegisterOnValueChangeEvent(EPropertyEnum.CarrierAbilityUsageCountCoe, RefreshMaxUsageCountByProperty);
				component.UnRegisterOnValueChangeEvent(EPropertyEnum.AbilityCd, RefreshCDTimeByProperty);
				component.UnRegisterOnValueChangeEvent(EPropertyEnum.AbilityCdRate, RefreshCDTimeByProperty);
				component.UnRegisterOnValueChangeEvent(EPropertyEnum.AbilityCdReductionRate, RefreshCDTimeByProperty);
				component.UnRegisterOnValueChangeEvent(EPropertyEnum.AbilityBetweenTimeRate, RefreshMinBetweenTimeByProperty);
			}
		}
	}

	public void RefreshMaxUsageCount()
	{
		MaxUsageCount = (int)GamePlayStaticUtils.ApplyPropertyModifier(m_world, EPropertyEnum.CarrierAbilityUsageCountCoe, m_AbilityCfg.MaxUsageCount, OwnerEntityId, m_AbilityCfg.AbilityTag);
		UsageCount = math.clamp(UsageCount, 0, MaxUsageCount);
	}

	public void RefreshMaxUsageCountByProperty(PropertyChangeInfo _)
	{
		RefreshMaxUsageCount();
		SendRefreshUICDEvent();
	}

	private void RefreshMinBetweenTimeByProperty(PropertyChangeInfo _)
	{
		MinUsageBetweenTime = m_AbilityCfg.MinUsageBetweenTime * (1f + GamePlayStaticUtils.GetFinalPropertyValue(m_world, OwnerEntityId, EPropertyEnum.AbilityBetweenTimeRate, m_AbilityCfg.AbilityTag));
	}

	public float GetRemainCDTime()
	{
		if (UsageCount >= MaxUsageCount)
		{
			return 0f;
		}
		return CdTime - CDTimeHandle;
	}

	public FAbilityRemainingTimeInfo GetRemainingTimeInfo()
	{
		FAbilityRemainingTimeInfo result = default;
		if (GetRemainCDTime() > PublicCD)
		{
			result.CDType = EAbilityEnterCdReason.AbilityCd;
			result.MaxCDTime = CdTime;
			result.CurrentCDTime = GetRemainCDTime();
		}
		else
		{
			result.CDType = EAbilityEnterCdReason.PublicCd;
			result.MaxCDTime = MaxPublicCD;
			result.CurrentCDTime = PublicCD;
		}
		return result;
	}

	public void ChangePublicCD(float changeNum, EModifyType modifyType)
	{
		if (modifyType == EModifyType.Add)
		{
			PublicCD += changeNum;
		}
		if (modifyType == EModifyType.Multiplication)
		{
			PublicCD *= changeNum;
		}
		PublicCD = math.clamp(PublicCD, 0f, 9999f);
		if (m_AbilityCfg != null)
		{
			m_world.GetService<IMessageSystem>("MessageService")?.DoBroadCast(9104u, OwnerEntityId, m_AbilityCfg.SlotType);
		}
	}

	public void ChangeAbilityCD(float changeNum, EModifyType modifyType)
	{
		if (UsageCount < MaxUsageCount)
		{
			if (modifyType == EModifyType.Add)
			{
				CDTimeHandle += changeNum * -1f;
			}
			if (modifyType == EModifyType.Multiplication)
			{
				CDTimeHandle = CdTime - (CdTime - CDTimeHandle) * changeNum;
			}
			CDTimeHandle = math.clamp(CDTimeHandle, 0f, CdTime);
			SendRefreshUICDEvent();
		}
	}

	private void SendRefreshUICDEvent()
	{
		if (m_AbilityCfg != null)
		{
			m_world.GetService<IMessageSystem>("MessageService")?.DoBroadCast(9105u, OwnerEntityId, m_AbilityCfg.SlotType);
		}
	}

	public FAbilityCdRepInfo GetAbilityForceRepInfo()
	{
		FAbilityCdRepInfo result = new FAbilityCdRepInfo
		{
			CdTime = CdTime,
			BaseCDTime = BaseCDTime,
			PublicCd = PublicCD,
			CdTimeHandle = CDTimeHandle,
			UsageCount = UsageCount,
			FreezeMode = EAbilityCdFreezeMode.None
		};
		if (_eAbilityCdFreezeMode == EAbilityCdFreezeMode.FixedFreezeCd)
		{
			result.FreezeMode = EAbilityCdFreezeMode.FixedFreezeCd;
			result.FreezeCountdown = _freezeCountdown;
		}
		return result;
	}

	public void RefreshDataByForceRepInfo(ref FAbilityCdRepInfo repInfo)
	{
		CdTime = repInfo.CdTime;
		BaseCDTime = repInfo.BaseCDTime;
		PublicCD = repInfo.PublicCd;
		CDTimeHandle = repInfo.CdTimeHandle;
		UsageCount = repInfo.UsageCount;
		_eAbilityCdFreezeMode = repInfo.FreezeMode;
		_freezeCountdown = repInfo.FreezeCountdown;
	}
}
