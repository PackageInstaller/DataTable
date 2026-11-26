using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public abstract class BaseEventArgs : IClass
{
	public uint objIndex { get; set; }

	public int version { get; set; }

	public virtual void OnReset()
	{
	}
}
