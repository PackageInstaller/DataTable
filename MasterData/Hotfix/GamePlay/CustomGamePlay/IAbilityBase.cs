using System;
using CSnap.Core;

namespace CustomGamePlay;

public interface IAbilityBase
{
	int AbilityID { get; }

	uint CurrentPhaseID { get; }

	void Execute();

	bool IsActivating();

	void TryCancelAbility(World world, uint cancelSourceEntityId, bool isClientForced = false);

	AbilityCfg GetAbilityCfg();

	void Init(World world, int abilityID, uint ownerEntityID, uint casterEntityId, int abilityLevel);

	EAbilityTriggerResult TryActiveAbility(World world, FAbilityActiveReasonParam abilityActiveReasonParam);

	bool CanAcceptPreInput();

	bool CanBeInterrupted();

	IAbilityPhase? GetCurrentShowAbilityPhase();

	EAbilityPhaseInputType GetAbilityInputType();

	void RegisterOnAbilityDeactiveCallback(Action<AbilityBase> callback);

	void UnRegisterOnAbilityDeactiveCallback(Action<AbilityBase> callback);

	void HandleInput(EAbilityInputAction inputAction);

	void OnPhaseChange(IAbilityPhase? oldPhase, IAbilityPhase? newPhase);

	void ClientCancelAbilityWhenEntityActorShutdown();

	bool IsDisable();

	void OnRemove();

	void OverLapStack(int stackNum);

	FAbilityRemainingTimeInfo GetRemainingTimeInfo();

	EAbilityTriggerResult CheckCD(World world, bool isDebug = false);
}
