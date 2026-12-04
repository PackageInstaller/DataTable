using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public interface IAbilityPhase : IResetable
{
	int AbilityPhaseID { get; }

	bool CanAcceptPreInput { get; set; }

	bool CanBeInterrupted { get; set; }

	EAbilityPhaseStatus Status { get; }

	EAbilityPhaseSyncType SyncType { get; }

	void Init(World world, int abilityPhaseID, uint ownerEntityID, int AbilityId, int netId, EAbilitySlotType abilitySlotType, bool isLastPhase);

	EAbilityPhaseInputType GetInputType();

	AbilityPhaseCfg GetPhaseCfg();

	float GetOverrideCDTime();

	float GetActiveTimer();

	float GetActiveTime();

	void TryCancel();

	bool IsActivating();

	void Execute();

	void HandleInput(EAbilityInputAction inputAction);

	EAbilityPhaseCancelType GetCancelType();

	void OnEnterPhase();

	void OnLeavePhase();

	void ResetStatus();

	void OtherClientEndPhaseByNotify();

	float GetTimelineLength();

	void OnActivePhase();

	void OnDeActivePhase();
}
