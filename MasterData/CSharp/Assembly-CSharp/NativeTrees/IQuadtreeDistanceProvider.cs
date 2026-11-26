using Unity.Mathematics;

namespace NativeTrees;

public interface IQuadtreeDistanceProvider<T>
{
	float DistanceSquared(float2 point, T obj, AABB2D bounds);
}
