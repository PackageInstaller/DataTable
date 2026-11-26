namespace Lens.Gameplay.PriorityQueue;

public interface ISortProvider
{
	int Compare(PriorityItem item1, PriorityItem item2);
}
