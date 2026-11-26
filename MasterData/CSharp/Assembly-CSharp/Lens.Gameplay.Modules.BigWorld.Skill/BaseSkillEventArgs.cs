using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld.Skill;

public class BaseSkillEventArgs : IClass
{
	public EInputEventType inputEventType;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
	}
}
