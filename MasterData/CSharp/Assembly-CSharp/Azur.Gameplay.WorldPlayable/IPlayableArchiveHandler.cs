namespace Azur.Gameplay.WorldPlayable;

public interface IPlayableArchiveHandler
{
	bool IsInterestIn(EArchiveInfoType infoType);

	void ApplyArchive(IPlayableArchiveInfo info);

	void RecordArchive(IPlayableArchiveInfo info);
}
