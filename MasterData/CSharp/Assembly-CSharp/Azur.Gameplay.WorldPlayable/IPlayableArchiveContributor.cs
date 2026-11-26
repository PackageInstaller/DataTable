using System;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.WorldPlayable;

public interface IPlayableArchiveContributor : IClass
{
	bool isInitialized { get; }

	int archiveId { get; }

	int playableId { get; }

	EArchiveCleanMode cleanMode { get; }

	EArchiveInfoType infoType { get; }

	PlayableArchiveConfig archiveConfig { get; }

	IPlayableArchiveInfo GetArchiveInfo();

	void Init(PlayableUnit unit, PlayableArchiveConfig config, Action<IPlayableArchiveContributor> OnApplyArchive, Action<IPlayableArchiveContributor> OnRecordArchive);

	void ApplyArchive();

	void RecordArchive();

	void DeleteArchive();
}
