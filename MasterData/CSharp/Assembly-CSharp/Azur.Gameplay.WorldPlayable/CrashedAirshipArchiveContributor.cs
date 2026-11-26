namespace Azur.Gameplay.WorldPlayable;

public class CrashedAirshipArchiveContributor : ArchiveContributorBase<CrashedAirshipArchiveInfo>
{
	public int pendingClueFlags;

	protected override void OnApplyArchive(CrashedAirshipArchiveInfo info)
	{
	}

	protected override bool OnRecordArchive(CrashedAirshipArchiveInfo info)
	{
		if (info.clueFlags == pendingClueFlags)
		{
			return false;
		}
		info.clueFlags = pendingClueFlags;
		return true;
	}

	public override void OnReset()
	{
		pendingClueFlags = 0;
		base.OnReset();
	}
}
