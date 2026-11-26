namespace NativeTrees;

public interface IQuadtreeNearestVisitor<T>
{
	bool OnVist(T obj);
}
