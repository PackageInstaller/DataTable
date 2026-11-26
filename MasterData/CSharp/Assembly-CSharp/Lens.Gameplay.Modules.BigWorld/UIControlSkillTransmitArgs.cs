namespace Lens.Gameplay.Modules.BigWorld;

public class UIControlSkillTransmitArgs : BaseTransmitArgs
{
	public EInputEventType inputEventType;

	public new uint objIndex { get; set; }

	public new int version { get; set; }

	public new void OnReset()
	{
	}
}
