namespace NativeTrees;

public interface IOctreeRayIntersecter<T>
{
	bool IntersectRay(in PrecomputedRay ray, T obj, AABB objBounds, out float distance);
}
