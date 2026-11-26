namespace NativeTrees;

public interface IOctreeNearestVisitor<T>
{
	bool OnVist(T obj);
}
