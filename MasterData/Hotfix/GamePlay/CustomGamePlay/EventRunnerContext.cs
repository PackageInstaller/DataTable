using Entitas;

namespace CustomGamePlay;

public class EventRunnerContext : IResetable
{
	public AbilityPhase ParentAbilityPhase;

	public void Init(AbilityPhase abilityPhase)
	{
		ParentAbilityPhase = abilityPhase;
	}

	public void Reset()
	{
		ParentAbilityPhase = null;
	}
}
