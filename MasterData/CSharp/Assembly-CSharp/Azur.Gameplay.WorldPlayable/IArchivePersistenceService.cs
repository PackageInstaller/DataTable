using System;

namespace Azur.Gameplay.WorldPlayable;

internal interface IArchivePersistenceService
{
	PlayableArchiveStore archiveStore { get; set; }

	void Clear();

	void Update();

	bool TryPersistentArchiveInfo(int playableId, int archiveId);

	void FlushAllPendInfoPersistence();

	void SyncPlayableServerArchiveInfo(uint playableId, Action<bool> callBack);

	void FlushAllPendInfoSync();
}
