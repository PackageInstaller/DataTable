using System;

namespace Azur.Gameplay.EditorTool.DensityDetection;

public struct DensityDetectionMemberIndex : IEquatable<DensityDetectionMemberIndex>
{
	public int ID;

	public int Index;

	bool IEquatable<DensityDetectionMemberIndex>.Equals(DensityDetectionMemberIndex other)
	{
		if (ID == other.ID)
		{
			return Index == other.Index;
		}
		return false;
	}
}
