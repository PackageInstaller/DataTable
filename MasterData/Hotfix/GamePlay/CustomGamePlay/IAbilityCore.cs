using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public interface IAbilityCore : IResetable
{
	EAbilityState CurrentState { get; }

	int AbilityID { get; }

	void Execute();

	bool IsActivating();

	EAbilityTriggerResult TryActiveAbility(World world, FAbilityActiveReasonParam abilityActiveReasonParam);

	bool CanAcceptPreInput();

	bool CanBePreInput();

	bool CanBeInterrupted();

	void TryCancelAbility(World world, uint cancelSourceEntityId, bool isClientAsk = false);

	AbilityCfg GetAbilityCfg();

	void Init(World world, int abilityID, uint ownerEntityID, uint casterEntityId, int abilityLevel);

	void OnRemove();

	EAbilityPhaseInputType GetAbilityInputType();

	void HandleInput(EAbilityInputAction inputAction);

	void ClientCancelAbilityWhenEntityActorShutdown();
}
