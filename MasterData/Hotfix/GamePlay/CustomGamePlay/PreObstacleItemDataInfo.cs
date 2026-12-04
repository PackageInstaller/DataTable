using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

public class PreObstacleItemDataInfo : IResetable
{
	public uint CasterId;

	public float3 Position;

	public quaternion Rotation;

	public int ObstacleItemId;

	public float Maxdistance;

	public float Mindistance;

	public bool CurShowVFX;

	public bool Datalocked;

	public void Reset()
	{
		CasterId = 0u;
		Position = float3.zero;
		Rotation = quaternion.identity;
		ObstacleItemId = 0;
		Maxdistance = 0f;
		Mindistance = 0f;
		CurShowVFX = false;
		Datalocked = false;
	}
}
