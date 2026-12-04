using System.Collections.Generic;

namespace IQIGame.Onigao.GamePlay;

public sealed class HomeLandVirtualWallSection
{
	private readonly List<HomeLandVirtualWallSpan> _spans = new List<HomeLandVirtualWallSpan>();

	public int Floor { get; }

	public HomeLandWallEdgeAxis Axis { get; }

	public int Line2 { get; }

	public int NetworkId { get; }

	public int HeightUnits { get; }

	public HomeLandWallSurfaceSide Sides { get; }

	public IReadOnlyList<HomeLandVirtualWallSpan> Spans => _spans;

	internal HomeLandVirtualWallSection(HomeLandVirtualWallSpan firstSpan)
	{
		Floor = firstSpan.Floor;
		Axis = firstSpan.Axis;
		Line2 = ((firstSpan.Axis == HomeLandWallEdgeAxis.Horizontal) ? firstSpan.Start2.y : firstSpan.Start2.x);
		NetworkId = firstSpan.NetworkId;
		HeightUnits = firstSpan.HeightUnits;
		Sides = firstSpan.Sides;
		_spans.Add(firstSpan);
	}

	internal void AddSpan(HomeLandVirtualWallSpan span)
	{
		_spans.Add(span);
	}
}
