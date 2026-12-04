using UnityEngine;

namespace CSnap.Core;

public struct FCoverDataHandle
{
	private FOctreeCoverData data;

	public int Index => data.Index;

	public Vector3 Location => data.Location;

	public FCoverDataHandle(FOctreeCoverData inData)
	{
		data = inData;
	}

	public static FCoverDataHandle CreateNew(World world, Vector3 coverPosition)
	{
		ServerCoverHelper.CreateDataHandle(world, coverPosition, out var handle);
		return handle;
	}

	public bool IsValid(World world)
	{
		return ServerCoverUtility.IsValidCoverDataHandle(world, ref this);
	}

	public bool IsTaken(World world)
	{
		return ServerCoverUtility.IsCoverTaken(world, ref this);
	}
}
