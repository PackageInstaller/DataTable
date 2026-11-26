namespace Lens.Gameplay.Modules.BigWorld;

public class SkillEventEventArgs : BaseEventArgs
{
	public int curSkillId;

	public ESkillEventType type;

	public MyVector2 direction;

	public EInputEventType inputControlType;
}
