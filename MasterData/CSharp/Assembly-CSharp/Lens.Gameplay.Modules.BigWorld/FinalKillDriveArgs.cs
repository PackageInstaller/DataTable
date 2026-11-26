using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class FinalKillDriveArgs : BaseDriveArgs, IClass
{
	public int EntityId;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public override void OnReset()
	{
		EntityId = 0;
	}
}
