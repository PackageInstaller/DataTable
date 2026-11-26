using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class SystemUnlockDriveArgs : BaseDriveArgs, IClass
{
	public int systemID;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public override void OnReset()
	{
		systemID = 0;
	}
}
