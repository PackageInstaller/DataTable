namespace Lens.Gameplay.Modules.BigWorld.SyncData;

public class SyncLevelData : BaseServerData
{
	public new uint objIndex { get; set; }

	public new int version { get; set; }

	public int level { get; set; }

	public new void OnReset()
	{
		level = 0;
	}
}
