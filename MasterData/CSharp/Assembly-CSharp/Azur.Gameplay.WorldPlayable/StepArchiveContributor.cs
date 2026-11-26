namespace Azur.Gameplay.WorldPlayable;

public class StepArchiveContributor : ArchiveContributorBase<StepArchiveInfo>
{
	protected override void OnApplyArchive(StepArchiveInfo info)
	{
	}

	protected override bool OnRecordArchive(StepArchiveInfo info)
	{
		return false;
	}
}
