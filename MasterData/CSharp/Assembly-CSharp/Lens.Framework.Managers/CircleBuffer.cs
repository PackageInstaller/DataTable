using System;

namespace Lens.Framework.Managers;

public class CircleBuffer<T> : ICircleBuffer<T>, IDisposable
{
	public T[] Buffer { get; private set; }

	public int Capacity => Buffer.Length;

	public int ReadPosition { get; private set; }

	public int WritePosition { get; private set; }

	public CircleBuffer(int capacity = 1024)
	{
		Buffer = new T[capacity];
	}

	public void MoveReadPostion(int length)
	{
		ReadPosition += length;
		int num = ReadPosition / Capacity;
		ReadPosition -= num * Capacity;
	}

	public void MoveWritePosition(int length)
	{
		WritePosition += length;
		int num = WritePosition / Capacity;
		WritePosition -= num * Capacity;
	}

	public void MoveReadPositionTo(int index)
	{
		ReadPosition = index;
	}

	public void MoveWritePostionTo(int index)
	{
		WritePosition = index;
	}

	public T[] Read(int length)
	{
		T[] array = new T[length];
		for (int i = 0; i < length; i++)
		{
			array[i] = Buffer[ReadPosition];
			MoveReadPostion(1);
		}
		return array;
	}

	public void Read(T[] destinationArray, int destinationIndex, int length)
	{
		for (int i = destinationIndex; i < length; i++)
		{
			destinationArray[i] = Buffer[ReadPosition];
			MoveReadPostion(1);
		}
	}

	public void Write(T[] sourceArray)
	{
		for (int i = 0; i < sourceArray.Length; i++)
		{
			Buffer[WritePosition] = sourceArray[i];
			MoveWritePosition(1);
		}
	}

	public void Write(T[] sourceArray, int sourceIndex, int length)
	{
		for (int i = sourceIndex; i < length; i++)
		{
			Buffer[WritePosition] = sourceArray[i];
			MoveWritePosition(1);
		}
	}

	public void Dispose()
	{
		Buffer = null;
	}
}
