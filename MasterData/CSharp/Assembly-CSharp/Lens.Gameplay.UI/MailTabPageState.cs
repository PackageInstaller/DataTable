using System.Collections.Generic;

namespace Lens.Gameplay.UI;

public sealed class MailTabPageState
{
	public readonly List<ulong> MailIds = new List<ulong>();

	public byte[] NextCursor;

	public bool HasMore;

	public ulong SnapshotVersion;

	public bool Dirty = true;

	public bool Loading;

	public bool IsLoaded;

	public int LoadedPageCount;

	public uint RequestSequence;

	public void Reset()
	{
		MailIds.Clear();
		NextCursor = null;
		HasMore = false;
		SnapshotVersion = 0uL;
		Dirty = true;
		Loading = false;
		IsLoaded = false;
		LoadedPageCount = 0;
		RequestSequence++;
	}
}
