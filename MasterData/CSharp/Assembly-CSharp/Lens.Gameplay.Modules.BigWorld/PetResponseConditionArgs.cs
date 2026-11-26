using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class PetResponseConditionArgs : IClass
{
	public int skillEvent;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public virtual void OnReset()
	{
		skillEvent = 0;
	}
}
