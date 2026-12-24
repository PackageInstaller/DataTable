public class LockFreeWorkStealingDeque<T>
{
	public static readonly T Empty;

	public static readonly T Abort;

	private CircularArray<T> activeArray;

	private volatile int bottom;

	private volatile int top;

	public int Capacity => activeArray.Size;

	public LockFreeWorkStealingDeque(int capacity)
	{
		capacity = Mathf.NextPowerOfTwo(capacity);
		activeArray = new CircularArray<T>(capacity);
		bottom = 0;
		top = 0;
	}

	public void Push(T item)
	{
		int num = bottom;
		int num2 = top;
		CircularArray<T> circularArray = activeArray;
		if (num - num2 >= circularArray.Size - 1)
		{
			circularArray = (activeArray = circularArray.Grow(num, num2, circularArray.Size * 2));
		}
		circularArray.Put(num, item);
		bottom = num + 1;
	}

	public void PushTop(T item)
	{
		int num = bottom;
		int num2 = top;
		CircularArray<T> circularArray = activeArray;
		if (num - num2 >= circularArray.Size - 1)
		{
			circularArray = (activeArray = circularArray.Grow(num, num2, circularArray.Size * 2));
		}
		int i = num2 - 1;
		circularArray.Put(i, item);
		top = i;
	}

	public bool Steal(out T item)
	{
		int num = top;
		int num2 = bottom;
		CircularArray<T> circularArray = activeArray;
		if (num2 - num <= 0)
		{
			item = Empty;
			return false;
		}
		T val = circularArray.Get(num);
		if (Interlocked.CompareExchange(ref top, num + 1, num) != num)
		{
			item = Abort;
			return false;
		}
		item = val;
		return true;
	}

	public bool Pop(out T item)
	{
		int num = bottom;
		CircularArray<T> circularArray = activeArray;
		num = (bottom = num - 1);
		int num2 = top;
		int num3 = num - num2;
		if (num3 < 0)
		{
			bottom = num2;
			item = Empty;
			return false;
		}
		T val = circularArray.Get(num);
		if (num3 > 0)
		{
			item = val;
			return true;
		}
		bool result = true;
		if (Interlocked.CompareExchange(ref top, num2 + 1, num2) != num2)
		{
			item = Empty;
			result = false;
		}
		else
		{
			item = val;
		}
		bottom = num2 + 1;
		return result;
	}
}
