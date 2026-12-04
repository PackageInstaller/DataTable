using Entitas;

namespace CustomGamePlay;

public abstract class AbilityInputHandler : IResetable
{
	public abstract EAbilityInputAction HandleInput(FRawAbilityInput inputInfo, FAbilityInputContext fAbilityInputContext);

	public virtual void Reset()
	{
	}
}
