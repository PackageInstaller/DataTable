using System;
using System.Collections.Generic;

namespace GF.DarKov;

[Serializable]
public sealed class DarKovMapEventSyncBatch
{
	public ulong Revision;

	public uint StateSeq;

	public bool IsFullSnapshot;

	public readonly List<DarKovMapEventSyncEntry> ActiveEntries = new List<DarKovMapEventSyncEntry>();

	public readonly List<ulong> RemovedRuntimeIds = new List<ulong>();
}
