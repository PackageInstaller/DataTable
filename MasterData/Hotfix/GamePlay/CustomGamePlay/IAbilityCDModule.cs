using CSnap.Core;
using CSnapCheat;
using Entitas;

namespace CustomGamePlay;

public interface IAbilityCDModule : IResetable
{
	int UsageCount { get; set; }

	int MaxUsageCount { get; }

	float CDTimeHandle { get; set; }

	float PublicCD { get; set; }

	float MaxPublicCD { get; }

	float CdTime { get; set; }

	float BaseCDTime { get; set; }

	ObscuredFloat LastActiveTime { get; set; }

	bool IsCdFrozen { get; }

	float GetPublicCDTime()
	{
		return PublicCD;
	}

	float GetCDTime()
	{
		return CdTime;
	}

	int GetUsageCount()
	{
		return UsageCount;
	}

	int GetMaxUsageCount()
	{
		return MaxUsageCount;
	}

	void OnExecute(out bool isCdStatuseChange);

	void ChangeAbilityUseCount(int changeNum, bool isTriggerNotify);

	void ChangeAbilityUseCount_Pre(int changeNum);

	void OnServerConfirm();

	EAbilityTriggerResult CheckCd(World world, bool isDebug = false);

	void TriggerPublicCDOutSide(float cdTime);

	void SetCDTime(float cd);

	void ClearPreConsumeUsageCount();

	void OnAbilityActive();

	void OnRemove();

	void RefreshMaxUsageCount();

	float GetRemainCDTime();

	FAbilityRemainingTimeInfo GetRemainingTimeInfo();

	void ChangePublicCD(float changeNum, EModifyType modifyType);

	void ChangeAbilityCD(float changeNum, EModifyType modifyType);

	void RefillUsageCount();

	void FreezeCdForDuration(float duration);

	void UnfreezeCd();

	FAbilityCdRepInfo GetAbilityForceRepInfo();

	void RefreshDataByForceRepInfo(ref FAbilityCdRepInfo repInfo);
}
