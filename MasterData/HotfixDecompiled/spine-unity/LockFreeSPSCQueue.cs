public class LockFreeSPSCQueue<T>
{
	private readonly int capacity;

	private readonly T[] circularBuffer;

	private int headIndex;

	private int tailIndex;

	public LockFreeSPSCQueue(int allocatedCapacity)
	{
		capacity = allocatedCapacity;
		circularBuffer = new T[allocatedCapacity];
		headIndex = (tailIndex = 0);
	}

	public bool Enqueue(T item)
	{
		int num = Thread.VolatileRead(ref headIndex);
		int num2 = (num + 1) % capacity;
		if (num2 == Thread.VolatileRead(ref tailIndex))
		{
			return false;
		}
		circularBuffer[num] = item;
		Thread.VolatileWrite(ref headIndex, num2);
		return true;
	}

	public bool Dequeue(out T item)
	{
		int num = Thread.VolatileRead(ref tailIndex);
		if (num == Thread.VolatileRead(ref headIndex))
		{
			item = default;
			return false;
		}
		item = circularBuffer[num];
		int value = (num + 1) % capacity;
		Thread.VolatileWrite(ref tailIndex, value);
		return true;
	}
}
