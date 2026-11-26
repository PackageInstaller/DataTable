using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class AddLinkBulletTargetArgs : ITransmitArgs, IClass
{
	public uint objIndex { get; set; }

	public int version { get; set; }

	public EntityHandle bullet { get; set; }

	public void OnReset()
	{
		bullet = null;
	}
}
