namespace Lens.Gameplay.PriorityQueue;

public interface IDequeueCheckProvider
{
	bool CheckDequeueable(PriorityQueue queue, PriorityItem item);
}
