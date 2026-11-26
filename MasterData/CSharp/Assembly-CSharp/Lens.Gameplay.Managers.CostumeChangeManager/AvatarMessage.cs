using Lens.Framework;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

public abstract class AvatarMessage : IClass
{
	public uint objIndex { get; set; }

	public int version { get; set; }

	public abstract void OnReset();
}
