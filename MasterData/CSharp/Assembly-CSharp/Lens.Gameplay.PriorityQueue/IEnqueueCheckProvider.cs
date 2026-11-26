namespace Lens.Gameplay.PriorityQueue;

public interface IEnqueueCheckProvider
{
	bool CheckEnqueueable(PriorityQueue queue, string name);
}
