#define LOG_PUBLISH
using CSnap.Core;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

public abstract class EnergyProgressBase
{
	private EnergyProgressNetSyncType _netSync;

	public FloatClamped CurrentValue;

	protected float Cooldown;

	protected FloatClamped CooldownRemain;

	public float BaseMaxVal;

	public uint CacheSync_ProgressStateType;

	protected float TriggerIncreasePercent;

	protected float DecreasePreDuration;

	protected FloatClamped DecreasePreTimeRemain;

	protected float DecreaseRate;

	public EnergyProgressType EnergyProgressType;

	public uint ProgressStateType;

	public int DataId;

	protected World CacheWorld;

	public uint ForceNetSyncFrame { get; set; }

	public float SyncChangeValue { get; set; }

	public float SyncChangeValue2 { get; set; }

	public float SyncChangeValue3 { get; set; }

	public EnergyProgressNetSyncType NetSync
	{
		get
		{
			return _netSync;
		}
		set
		{
			_netSync = value;
		}
	}

	public bool DownSnap => NetSync == EnergyProgressNetSyncType.DownSnap;

	public bool UpwardSnap => NetSync == EnergyProgressNetSyncType.UpwardSnap;

	public uint Carrier { get; private set; }

	public uint Caster { get; private set; }

	public float TriggerValue { protected get; set; }

	public float CurrentProgressValue => CurrentValue.Value;

	public float MinValue { get; set; }

	public int MaxTriggerNum { get; protected set; }

	public int CurrentTriggerCount { get; protected set; }

	public float Percent => CurrentProgressValue / (GetFinalTriggerValue() - MinValue);

	public float CacheSync_MinValue { get; set; }

	public float CacheSync_TriggerValue { protected get; set; }

	public float CacheSync_CurValue { protected get; set; }

	protected Entity CarrierEntity
	{
		get
		{
			if (CacheWorld == null)
			{
				Log.Error("[GamePlay]能量条CacheWorld 为空");
				return null;
			}
			return CacheWorld.GetEntity(Carrier);
		}
	}

	protected ActorEventComponent EventComponent
	{
		get
		{
			Entity carrierEntity = CarrierEntity;
			if (carrierEntity == null)
			{
				Log.Error("[GamePlay]能量条Carrier已经非法，不同步");
				return null;
			}
			return carrierEntity.GetComponent<ActorEventComponent, Game>();
		}
	}

	public void SetForceNetSync()
	{
		if (CacheWorld != null)
		{
			ForceNetSyncFrame = CacheWorld.CommandFrame;
		}
	}

	public bool GetForceDownSnap()
	{
		return false;
	}

	public virtual float GetFinalTriggerValue()
	{
		return TriggerValue;
	}

	public virtual float GetInitMinValue()
	{
		return MinValue;
	}

	public virtual void OnExecute(World world)
	{
		CheckDecrease(world);
	}

	public virtual void Init(World world, uint carrier, uint caster, EnergyProgressConfig? energyProgressConfig)
	{
		Carrier = carrier;
		Caster = caster;
		CacheWorld = world;
		int dataId = 0;
		if (energyProgressConfig != null)
		{
			dataId = energyProgressConfig.Id;
		}
		RefreshDataById(world, dataId);
		CurrentValue.Value = MinValue;
		CooldownRemain.Value = 0f;
		DecreasePreTimeRemain.Value = DecreasePreDuration;
	}

	protected void OnDecrease(World world)
	{
		CurrentValue.Value -= DecreaseRate * world.CurrentFrameCommandFrameInterval / 1000f;
	}

	protected void CheckDecrease(World world)
	{
		DecreasePreTimeRemain.Value -= world.CurrentFrameCommandFrameInterval;
		if (DecreasePreTimeRemain <= 0f)
		{
			OnDecrease(world);
		}
	}

	public virtual EnergyProgressBase SpawnNew(World world, uint carrier, uint caster, EnergyProgressConfig? energyProgressConfig)
	{
		CacheWorld = world;
		Carrier = carrier;
		Caster = caster;
		EnergyProgressBase energyProgressBase = (EnergyProgressBase)GameConfigManager.TryDelayWrapLoader(GetType());
		energyProgressBase.Init(world, carrier, caster, energyProgressConfig);
		return energyProgressBase;
	}

	public void LoadSyncCache()
	{
		if (CacheWorld != null && CacheWorld.IsRunningClient())
		{
			_ = CacheWorld.IsStandalone;
		}
	}

	public virtual void AccumulateEnergy(World world, int dataId, float accumulateNum, bool refreshDecreasePreTime, bool forceNetSync, bool syncChangeValue)
	{
		if ((world.IsRunningClient() && !world.IsStandalone && DownSnap) || !CanAccumulate() || accumulateNum == 0f)
		{
			return;
		}
		if (refreshDecreasePreTime)
		{
			DecreasePreTimeRemain.Value = DecreasePreDuration;
		}
		if (syncChangeValue)
		{
			if (SyncChangeValue.Equals(0f))
			{
				SyncChangeValue += accumulateNum;
			}
			else if (SyncChangeValue2.Equals(0f))
			{
				SyncChangeValue2 += accumulateNum;
			}
			else
			{
				SyncChangeValue3 += accumulateNum;
			}
		}
		if (forceNetSync)
		{
			ForceNetSyncFrame = world.CommandFrame;
		}
		CurrentValue.Value += accumulateNum;
		if (accumulateNum > 0f && CurrentValue >= GetFinalTriggerValue() && GetFinalTriggerValue() > 0f)
		{
			OnTrigger(world);
		}
	}

	public virtual void RefreshMaxValue(PropertyChangeInfo _)
	{
	}

	private void ServerOnTriggerSuccess(World world)
	{
		ActorEventComponent eventComponent = EventComponent;
		if (eventComponent != null)
		{
			ActorRemoteEvent_EnergyBarTriggerNotify oneObject = CommonObjectPool.Instance().GetOneObject<ActorRemoteEvent_EnergyBarTriggerNotify>();
			FEnergyProgressTriggerInfo triggerInfo = new FEnergyProgressTriggerInfo
			{
				ConfigId = DataId,
				CurrentTriggerCount = CurrentTriggerCount
			};
			oneObject.TriggerInfo = triggerInfo;
			eventComponent.AddActorRemoteEvent(world, CarrierEntity, oneObject);
		}
	}

	protected virtual bool CanAccumulate()
	{
		return CooldownRemain <= 0f;
	}

	protected virtual bool OnTrigger(World world)
	{
		if (MaxTriggerNum == int.MaxValue)
		{
			return false;
		}
		if (CurrentTriggerCount >= MaxTriggerNum)
		{
			return false;
		}
		if (world.IsRunningDedicatedServer())
		{
			ProgressFullArgs oneObject = CommonObjectPool.Instance().GetOneObject<ProgressFullArgs>();
			oneObject.Init(this);
			PassiveSkillUtils.DoCommand(world, Caster, Carrier, CommandID.EProgressFull, oneObject);
		}
		CurrentValue.Value = MinValue;
		int currentTriggerCount = CurrentTriggerCount + 1;
		CurrentTriggerCount = currentTriggerCount;
		TriggerValue += TriggerValue * (TriggerIncreasePercent / 1000f);
		CurrentValue = new FloatClamped(CurrentValue.Value, MinValue, GetFinalTriggerValue());
		BaseMaxVal = GetFinalTriggerValue();
		CooldownRemain.Value = Cooldown;
		return true;
	}

	protected virtual void RefreshDataById(World world, int dataId)
	{
		EnergyProgressConfig energyProgressConfigById = EnergyProgressUtil.GetEnergyProgressConfigById(world, dataId);
		if (energyProgressConfigById != null)
		{
			DataId = dataId;
			EnergyProgressType = (EnergyProgressType)energyProgressConfigById.EnergyType;
			TriggerValue = energyProgressConfigById.TirrgerValue;
			MinValue = energyProgressConfigById.MinValue;
			Cooldown = energyProgressConfigById.Cooldown;
			MaxTriggerNum = ((energyProgressConfigById.MaxTriggerNum == 0) ? int.MaxValue : energyProgressConfigById.MaxTriggerNum);
			TriggerIncreasePercent = energyProgressConfigById.TriggerIncreasePercent;
			DecreasePreDuration = energyProgressConfigById.DecreasePreDuration;
			DecreaseRate = energyProgressConfigById.DecreaseRate;
			BaseMaxVal = GetFinalTriggerValue();
			CurrentValue = new FloatClamped(CurrentValue.Value, GetInitMinValue(), GetFinalTriggerValue());
			CooldownRemain = new FloatClamped(CooldownRemain.Value, 0f, Cooldown);
			DecreasePreTimeRemain = new FloatClamped(DecreasePreTimeRemain.Value, 0f, DecreasePreDuration);
		}
	}

	public void SetCurrentValue(float currentValue)
	{
		CurrentValue.Value = currentValue;
	}

	public void SetMaxValue(float maxValue)
	{
		TriggerValue = maxValue;
	}

	public void SetTriggerValue(float triggerValue)
	{
		TriggerValue = triggerValue;
	}

	public void SetMinValue(float minValue)
	{
		MinValue = minValue;
	}

	public void SetSyncCurrentValue(float currentValue)
	{
		CacheSync_CurValue = currentValue;
	}

	public void SetSyncProgressStateType(uint progressStateType)
	{
		CacheSync_ProgressStateType = progressStateType;
	}

	public void SetSyncMaxValue(float maxValue)
	{
		CacheSync_TriggerValue = maxValue;
	}

	public void SetSyncTriggerValue(float triggerValue)
	{
		CacheSync_TriggerValue = triggerValue;
	}

	public void SetSyncMinValue(float minValue)
	{
		CacheSync_MinValue = minValue;
	}

	public void SetTriggerCount(int triggerCount)
	{
		CurrentTriggerCount = triggerCount;
	}

	public void SetProgressStateType(uint progressStateType)
	{
		ProgressStateType = progressStateType;
	}

	public virtual void OnReset()
	{
	}
}
