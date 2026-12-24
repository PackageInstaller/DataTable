public class CircularArray<T>
{
	private int size;

	private T[] segment;

	private uint mask;

	public int Size => size;

	public CircularArray(int sizePoT)
	{
		size = sizePoT;
		segment = new T[sizePoT];
		mask = (uint)(sizePoT - 1);
	}

	public T Get(int i)
	{
		return segment[(uint)i & mask];
	}

	public void Put(int i, T item)
	{
		segment[(uint)i & mask] = item;
	}

	public CircularArray<T> Grow(int b, int t, int newSizePoT)
	{
		CircularArray<T> circularArray = new CircularArray<T>(newSizePoT);
		for (int i = t; i < b; i++)
		{
			circularArray.Put(i, Get(i));
		}
		return circularArray;
	}
}
