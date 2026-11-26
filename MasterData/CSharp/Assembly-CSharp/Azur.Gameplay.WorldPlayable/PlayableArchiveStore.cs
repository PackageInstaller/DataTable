using System.Collections.Generic;
using Lens.Framework;

namespace Azur.Gameplay.WorldPlayable;

public class PlayableArchiveStore
{
	public const int MAX_SAVE_DATA_BYTE_SIZE = 9000;

	public const int MAX_SAVE_DATA_COUNT_PER_MESSAGE = 20;

	private Dictionary<uint, PlayableArchiveStoreSub> m_ArchiveSubStoreDic = new Dictionary<uint, PlayableArchiveStoreSub>();

	internal IArchivePersistenceService persistenceService { get; private set; }

	public PlayableArchiveStore()
	{
		persistenceService = new ArchiveServerPersistenceService();
		persistenceService.archiveStore = this;
	}

	public void Clear()
	{
		foreach (PlayableArchiveStoreSub value in m_ArchiveSubStoreDic.Values)
		{
			if (value != null)
			{
				ClassManager.Free(value);
			}
		}
		m_ArchiveSubStoreDic.Clear();
		persistenceService.Clear();
	}

	public bool TryGetArchiveInfo(uint playId, int archiveId, EArchiveInfoType infoType, out IPlayableArchiveInfo info)
	{
		info = null;
		if (m_ArchiveSubStoreDic.TryGetValue(playId, out var value))
		{
			return value.TryGetArchiveInfo(archiveId, infoType, out info);
		}
		return false;
	}

	internal bool TryGetArchiveStoreSub(uint playId, out PlayableArchiveStoreSub storeSub, bool autoAdd = false)
	{
		storeSub = null;
		if (playId == 0)
		{
			return false;
		}
		if (m_ArchiveSubStoreDic.TryGetValue(playId, out storeSub))
		{
			return true;
		}
		if (autoAdd)
		{
			storeSub = ClassManager.Get<PlayableArchiveStoreSub>();
			storeSub.Init(playId);
			m_ArchiveSubStoreDic.Add(playId, storeSub);
			return true;
		}
		return false;
	}
}
