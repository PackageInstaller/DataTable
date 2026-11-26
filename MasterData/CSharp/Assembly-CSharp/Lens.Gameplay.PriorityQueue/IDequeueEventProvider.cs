namespace Lens.Gameplay.PriorityQueue;

public interface IDequeueEventProvider
{
	void OnDequeue(PriorityItem item);
}
