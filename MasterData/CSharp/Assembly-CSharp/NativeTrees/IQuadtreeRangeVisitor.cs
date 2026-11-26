namespace NativeTrees;

public interface IQuadtreeRangeVisitor<T>
{
	bool OnVisit(T obj, AABB2D objBounds, AABB2D queryRange);
}
