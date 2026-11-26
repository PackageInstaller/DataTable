using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public abstract class BaseTriggerEffect : IClass
{
	public Trigger owner;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public abstract void Execute();

	public abstract void Parse(TriggerEffectParams triggerEffectParams, Trigger trigger);

	public virtual void OnReset()
	{
	}
}
