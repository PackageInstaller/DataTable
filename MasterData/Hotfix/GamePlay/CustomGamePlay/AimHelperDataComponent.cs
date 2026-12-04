#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

[Game]
[Singleton]
[DontSerialize]
public class AimHelperDataComponent : BaseComponent
{
	public IMatcher AimHelperSystemMatcher;

	public List<(uint entityId, float value)> TargetEntityList = new List<(uint, float)>();

	public List<(uint entityId, float value)> TargetEntityImportantList = new List<(uint, float)>();

	public HashSet<uint> AimingtargetEntityIdSet = new HashSet<uint>();

	public List<EntitySmartAimInfo> TargetEntityLockSliderValue = new List<EntitySmartAimInfo>();

	public Dictionary<uint, EntitySmartAimInfo> TargetEntityLockSliderValueDic = new Dictionary<uint, EntitySmartAimInfo>();

	public List<EntitySmartAimInfo> TargetEntityLockSliderClearTime = new List<EntitySmartAimInfo>();

	public Dictionary<uint, EntitySmartAimInfo> TargetEntityLockSliderClearTimeDic = new Dictionary<uint, EntitySmartAimInfo>();

	public Dictionary<uint, float3> smartAimCenterCache = new Dictionary<uint, float3>(32);

	public Dictionary<uint, float3> smartAimScreenCenterCache = new Dictionary<uint, float3>(32);

	public uint MostImportantTarget;

	public float smartAimFireRotateForbiddenTime;

	public uint smartAimFireLockTargetEntityId;

	public bool smartAimWaitingLockFireTarget;

	public uint CoveredTarget;

	public float CoveredDelayTime;

	public SmartAimSwitchTargetOnFiring SmartAimQueueEnable;

	public float SmartAimQueueLeftTime;

	public uint SmartAimQueueTargetID;

	public float AutoAimSaveTime;

	public float2 AutoAimEscapeLength = float2.zero;

	public bool AutoAimLockingState;

	public float AutoAimPosOffset;

	public EAutoAimPoint AutoAimingPoint;

	public uint AutoAimForbiddenFrame;

	public bool AutoAimForbiddenFiring;

	public bool AutoAimTriggerFiring;

	public uint SmartAimFireEscapeCondition;

	public bool SmartAimRotateOnFire;

	public bool SmartAimAutoFire;

	public float AutoAimVecRate;

	public bool HelpAimAutoFire;

	public AutoAimConfigData AutoAimConfigData = new AutoAimConfigData();

	public bool AutoAimActive_Internal;

	public bool SmartAimActive_Internal = true;

	public bool AimAssistActive_Internal;

	public EPvpAimHelperTargetStrategyType_V2 PvpAimHelperTargetStrategy_Internal;

	public EPvpAimHelperTargetStrategyType_V2 PvpSmartAimTargetStrategy_Internal;

	public EPvpAimHelperTargetStrategyType_V2 PvpAutoAimTargetStrategy_Internal;

	public EPvpAimHelperTargetStrategyType PvpAimAssistTargetStrategy_Internal = EPvpAimHelperTargetStrategyType.PrioritizePlayer;

	public EAutoFireType AutoFireType_AssistAim_Internal;

	public EAutoFireType AutoFireType_SmartAim_Internal;

	public bool AutoAimNonPlayer_Internal = true;

	public bool SmartAimNonPlayer_Internal = true;

	public bool AssistAimNonPlayer_Internal = true;

	public EAimHelperMask AimHelperMask_Internal;

	public uint CrosshairHitEntityId;

	public ImpactInfo CrosshairHitImpactInfo;

	public float distance;

	public bool HasValidTarget()
	{
		if (TargetEntityList == null || TargetEntityList.Count <= 0)
		{
			if (TargetEntityImportantList != null)
			{
				return TargetEntityImportantList.Count > 0;
			}
			return false;
		}
		return true;
	}

	public void InitializeAutoAimConfig(AutoAimConfig defaultConfigData)
	{
		if (ValidateLockType(defaultConfigData))
		{
			AutoAimConfigData.Distance = defaultConfigData.Distance;
			AutoAimConfigData.RotationSpeed = defaultConfigData.RotationSpeed;
			AutoAimConfigData.AutoAimLockType = (EAutoAimLockType)defaultConfigData.LockType;
			AutoAimConfigData.AutoAimActiveType = (EAutoAimActiveType)defaultConfigData.ActiveType;
		}
	}

	public bool ValidateLockType(AutoAimConfig defaultConfigData)
	{
		int lockType = defaultConfigData.LockType;
		if (lockType >= 2 || lockType < 0)
		{
			Log.Error($"[AimHelperSystem] 非法的LockType={lockType} 请策划spike检查！");
			return false;
		}
		int activeType = defaultConfigData.ActiveType;
		if (activeType >= 2 || activeType < 0)
		{
			Log.Error($"[AimHelperSystem] 非法的ActiveType={activeType} 请策划spike检查！");
			return false;
		}
		return true;
	}

	public float GetAimHelperDistance()
	{
		return AutoAimConfigData.Distance;
	}

	public bool GetAutoAimActiveFinal()
	{
		if (AimHelperMask_Internal > EAimHelperMask.None)
		{
			return false;
		}
		if (AutoAimActive_Internal)
		{
			return !SmartAimActive_Internal;
		}
		return false;
	}

	public bool GetSmartAimActiveFinal()
	{
		if (AimHelperMask_Internal > EAimHelperMask.None)
		{
			return false;
		}
		return SmartAimActive_Internal;
	}

	public bool GetAimAssistActiveFinal()
	{
		if (AimHelperMask_Internal > EAimHelperMask.None)
		{
			return false;
		}
		if (AimAssistActive_Internal && !AutoAimActive_Internal)
		{
			return !SmartAimActive_Internal;
		}
		return false;
	}

	public EPvpAimHelperTargetStrategyType_V2 GetPvpSmartAimTargetStrategyTypeFinal()
	{
		return PvpSmartAimTargetStrategy_Internal;
	}

	public EPvpAimHelperTargetStrategyType_V2 GetPvpAimHelperTargetStrategyTypeFinal()
	{
		return PvpAimHelperTargetStrategy_Internal;
	}

	public EPvpAimHelperTargetStrategyType_V2 GetPvpAutoAimTargetStrategyTypeFinal()
	{
		return PvpAutoAimTargetStrategy_Internal;
	}

	public EPvpAimHelperTargetStrategyType GetPvpAimAssistTargetStrategyTypeFinal()
	{
		return PvpAimAssistTargetStrategy_Internal;
	}

	public EAutoFireType GetAutoFireTypeFinal()
	{
		if (AimAssistActive_Internal && AutoFireType_AssistAim_Internal == EAutoFireType.Enable)
		{
			return EAutoFireType.Enable;
		}
		if (SmartAimActive_Internal && AutoFireType_SmartAim_Internal == EAutoFireType.Enable)
		{
			return EAutoFireType.Enable;
		}
		return EAutoFireType.Disable;
	}

	public override void OnReset()
	{
		TargetEntityList.Clear();
		TargetEntityImportantList.Clear();
		AimingtargetEntityIdSet.Clear();
		TargetEntityLockSliderValue.Clear();
		TargetEntityLockSliderValueDic.Clear();
		TargetEntityLockSliderClearTime.Clear();
		TargetEntityLockSliderClearTimeDic.Clear();
		smartAimCenterCache.Clear();
		smartAimScreenCenterCache.Clear();
		MostImportantTarget = 0u;
		smartAimFireRotateForbiddenTime = 0f;
		smartAimFireLockTargetEntityId = 0u;
		smartAimWaitingLockFireTarget = false;
		CoveredTarget = 0u;
		CoveredDelayTime = 0f;
		SmartAimQueueEnable = SmartAimSwitchTargetOnFiring.NormalLock;
		SmartAimQueueLeftTime = 0f;
		SmartAimQueueTargetID = 0u;
		AutoAimSaveTime = 0f;
		AutoAimEscapeLength = float2.zero;
		AutoAimLockingState = false;
		AutoAimPosOffset = 0f;
		AutoAimingPoint = EAutoAimPoint.DefaultCenter;
		AutoAimForbiddenFrame = 0u;
		AutoAimForbiddenFiring = false;
		AutoAimTriggerFiring = false;
		SmartAimFireEscapeCondition = 0u;
		SmartAimRotateOnFire = false;
		SmartAimAutoFire = false;
		AutoAimVecRate = 0f;
		HelpAimAutoFire = false;
	}
}
