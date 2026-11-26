namespace NativeTrees;

public interface IQuadtreeRayIntersecter<T>
{
	bool IntersectRay(in PrecomputedRay2D ray, T obj, AABB2D objBounds, out float distance);
}
