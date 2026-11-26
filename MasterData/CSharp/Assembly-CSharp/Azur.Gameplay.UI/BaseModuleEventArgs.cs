using Lens.Framework;

namespace Azur.Gameplay.UI;

public abstract class BaseModuleEventArgs : IClass
{
	public uint objIndex { get; set; }

	public int version { get; set; }

	public abstract void OnReset();
}
