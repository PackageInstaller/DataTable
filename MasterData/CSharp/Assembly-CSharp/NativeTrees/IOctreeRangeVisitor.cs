namespace NativeTrees;

public interface IOctreeRangeVisitor<T>
{
	bool OnVisit(T obj, AABB objBounds, AABB queryRange);
}
