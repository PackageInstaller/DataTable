using Lens.Framework;

namespace Lens.Gameplay.Modules.Azur;

public abstract class ConstrainterData : IClass
{
	public uint objIndex { get; set; }

	public int version { get; set; }

	public abstract void Reset();

	public void OnReset()
	{
		Reset();
	}
}
