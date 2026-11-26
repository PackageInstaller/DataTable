namespace Lens.Gameplay.Modules.BigWorld;

public class SkillEventTransmitArgs : BaseTransmitArgs
{
	public ESkillEventType type;

	public MyVector2 direction;

	public EInputEventType inputControlType;

	public override void OnReset()
	{
		base.OnReset();
		inputControlType = EInputEventType.None;
	}
}
