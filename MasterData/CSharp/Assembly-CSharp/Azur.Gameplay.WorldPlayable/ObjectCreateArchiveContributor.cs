namespace Azur.Gameplay.WorldPlayable;

public class ObjectCreateArchiveContributor : ArchiveContributorBase<ObjectInstanceCreateArchiveInfo>
{
	protected override void OnApplyArchive(ObjectInstanceCreateArchiveInfo info)
	{
		_ = playableUnit.useNewPlayableFramework;
	}

	protected override bool OnRecordArchive(ObjectInstanceCreateArchiveInfo info)
	{
		return false;
	}
}
