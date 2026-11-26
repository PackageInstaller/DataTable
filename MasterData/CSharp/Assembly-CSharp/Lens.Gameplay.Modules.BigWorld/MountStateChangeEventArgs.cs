using Protocal.Cs;

namespace Lens.Gameplay.Modules.BigWorld;

public class MountStateChangeEventArgs : BaseEventArgs
{
	public WorldMapPlayerMountStatusType state;

	public bool isSyncServer;

	public override void OnReset()
	{
		state = WorldMapPlayerMountStatusType.WmpmstDefault;
		isSyncServer = false;
		base.OnReset();
	}
}
