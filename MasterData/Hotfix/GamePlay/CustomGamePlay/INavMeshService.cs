using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;

namespace CustomGamePlay;

public interface INavMeshService : IService
{
	bool TryGetSpawnPoint(float3 NearByPoint, out float3 spawnPoint);

	float3 GetClosetPoint(float3 point);

	bool GetClosePoint(ref float3 point);

	bool SamplePosition(float3 sourcePosition, out float3 hitPosition, float maxDistance = 2f, int areaMask = 1);

	bool CalculatePath(float3 from, float3 to, ref List<float3> paths, int areaMask = 5);

	bool CalculateSamplePath(float3 from, float3 to, ref List<float3> paths, int areaMask = 5);
}
