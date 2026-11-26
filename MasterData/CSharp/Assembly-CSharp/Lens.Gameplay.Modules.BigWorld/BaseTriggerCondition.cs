using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public abstract class BaseTriggerCondition : IClass
{
	public TriggerData.ConditionConnectionOperator connectionOperator;

	public Trigger owner;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public abstract bool Validate();

	public abstract void Parse(TriggerConditionParams triggerConditionParams);

	public virtual void OnReset()
	{
	}
}
