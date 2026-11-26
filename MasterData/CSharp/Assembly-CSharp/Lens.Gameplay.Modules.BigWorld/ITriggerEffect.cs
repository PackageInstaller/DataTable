using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public interface ITriggerEffect : IClass
{
	void Execute();

	void Parse(TriggerEffectParams triggerEffectParams, Trigger trigger);
}
