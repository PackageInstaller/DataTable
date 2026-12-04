using System.Collections.Generic;

namespace IQIGame.Onigao.GamePlay;

public sealed class HomeLandWallTopologyChangeSet
{
	public int Version { get; internal set; }

	public IReadOnlyList<HomeLandWallSpanId> AddedSpans { get; internal set; }

	public IReadOnlyList<HomeLandWallSpanId> RemovedSpans { get; internal set; }

	public IReadOnlyList<int> AffectedPieceEntityIds { get; internal set; }

	public IReadOnlyList<int> InvalidatedDecorationIds { get; internal set; }

	public IReadOnlyList<int> RevalidatedDecorationIds { get; internal set; }
}
