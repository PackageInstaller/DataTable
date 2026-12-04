using System.Collections.Generic;

namespace IQIGame.Onigao.GamePlay;

public sealed class HomeLandWallAttachmentRuntime
{
	public int DecorationEntityId { get; }

	public HomeLandWallAttachmentRequest Request { get; internal set; }

	public bool IsValid { get; internal set; }

	internal List<HomeLandWallSurfaceCellKey> OccupiedCells { get; } = new List<HomeLandWallSurfaceCellKey>();

	internal HomeLandWallAttachmentRuntime(int decorationEntityId, HomeLandWallAttachmentRequest request)
	{
		DecorationEntityId = decorationEntityId;
		Request = request;
	}
}
