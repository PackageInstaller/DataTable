using Unity.Mathematics;

namespace NativeTrees;

public interface IOctreeDistanceProvider<T>
{
	float DistanceSquared(float3 point, T obj, AABB bounds);
}
