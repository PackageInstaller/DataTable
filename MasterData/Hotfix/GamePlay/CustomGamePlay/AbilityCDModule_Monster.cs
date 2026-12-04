using CSnap.Core;
using CSnapCheat;
using Entitas;

namespace CustomGamePlay;

public class AbilityCDModule_Monster : IAbilityCDModule, IResetable
{
	public int UsageCount
	{
		get
		{
			return 1;
		}
		set
		{
		}
	}

	public int MaxUsageCount => 1;

	public float CDTimeHandle
	{
		get
		{
			return 1f;
		}
		set
		{
		}
	}

	public float BaseCDTime
	{
		get
		{
			return 1f;
		}
		set
		{
		}
	}

	public float PublicCD
	{
		get
		{
			return 1f;
		}
		set
		{
		}
	}

	public float MaxPublicCD
	{
		get
		{
			return 1f;
		}
		set
		{
		}
	}

	public float CdTime
	{
		get
		{
			return 1f;
		}
		set
		{
		}
	}

	public ObscuredFloat LastActiveTime
	{
		get
		{
			return 1f;
		}
		set
		{
		}
	}

	public bool IsCdFrozen => false;

	public void Reset()
	{
	}

	public void OnExecute(out bool isCdStatuseChange)
	{
		isCdStatuseChange = false;
	}

	public void ChangeAbilityUseCount(int changeNum, bool isTriggerNotify)
	{
	}

	public void ChangeAbilityUseCount_Pre(int changeNum)
	{
	}

	public void OnServerConfirm()
	{
	}

	public EAbilityTriggerResult CheckCd(World world, bool isDebug = false)
	{
		return EAbilityTriggerResult.SUCCESS;
	}

	public void TriggerPublicCDOutSide(float cdTime)
	{
	}

	public void SetCDTime(float cd)
	{
	}

	public void ClearPreConsumeUsageCount()
	{
	}

	public void OnAbilityActive()
	{
	}

	public void OnRemove()
	{
	}

	public void RefreshMaxUsageCount()
	{
	}

	public float GetRemainCDTime()
	{
		return 0f;
	}

	public FAbilityRemainingTimeInfo GetRemainingTimeInfo()
	{
		return default;
	}

	public void ChangePublicCD(float changeNum, EModifyType modifyType)
	{
	}

	public void ChangeAbilityCD(float changeNum, EModifyType modifyType)
	{
	}

	public void RefillUsageCount()
	{
	}

	public void FreezeCdUntilPhaseEnd()
	{
	}

	public void FreezeCdForDuration(float duration)
	{
	}

	public void UnfreezeCd()
	{
	}

	public FAbilityCdRepInfo GetAbilityForceRepInfo()
	{
		return default;
	}

	public void RefreshDataByForceRepInfo(ref FAbilityCdRepInfo repInfo)
	{
	}
}
