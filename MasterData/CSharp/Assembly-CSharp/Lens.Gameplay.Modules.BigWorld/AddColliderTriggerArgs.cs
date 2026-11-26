namespace Lens.Gameplay.Modules.BigWorld;

public class AddColliderTriggerArgs : BaseTransmitArgs
{
	public ColliderTriggerAction data;

	public VirtualTriggerParam param;

	public override void OnReset()
	{
		base.OnReset();
		data = default;
		param = default;
	}
}
