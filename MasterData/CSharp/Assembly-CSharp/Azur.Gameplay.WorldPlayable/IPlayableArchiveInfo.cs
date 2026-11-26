using Lens.Framework;

namespace Azur.Gameplay.WorldPlayable;

public interface IPlayableArchiveInfo : IClass
{
	int infoVersion { get; }

	EArchiveInfoType infoType { get; }

	int playableId { get; set; }

	int archiveId { get; set; }
}
