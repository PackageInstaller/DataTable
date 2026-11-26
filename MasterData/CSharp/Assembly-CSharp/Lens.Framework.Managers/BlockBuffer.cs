using System;

namespace Lens.Framework.Managers;

public class BlockBuffer<T> : IBlockBuffer<T>, IDisposable
{
	private enum EState
	{
		ReadAhead,
		WriteAhead,
		ReadWriteAreEqual
	}

	private int _blockSize = 1024;

	public T[] Buffer { get; private set; }

	public int Size => Buffer.Length;

	public int BlockSize
	{
		get
		{
			return _blockSize;
		}
		set
		{
			_blockSize = value;
		}
	}

	public int ReadPosition { get; private set; }

	public int WritePosition { get; private set; }

	private EState State
	{
		get
		{
			if (ReadPosition > WritePosition)
			{
				return EState.ReadAhead;
			}
			if (ReadPosition < WritePosition)
			{
				return EState.WriteAhead;
			}
			return EState.ReadWriteAreEqual;
		}
	}

	public BlockBuffer(int size = 1024)
	{
		Buffer = new T[size];
	}

	public BlockBuffer(T[] buffer)
	{
		Buffer = buffer;
		MoveWritePosition(buffer.Length);
	}

	public void MoveReadPostion(int length)
	{
		ReadPosition += length;
	}

	public void MoveWritePosition(int length)
	{
		WritePosition += length;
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
		Read(array, 0, length);
		return array;
	}

	public void Read(T[] destinationArray, int destinationIndex, int length)
	{
		System.Buffer.BlockCopy(Buffer, ReadPosition, destinationArray, destinationIndex, length);
		ReadPosition += length;
	}

	public void Write(T[] sourceArray)
	{
		Write(sourceArray, 0, sourceArray.Length);
	}

	public void Write(T[] sourceArray, int sourceIndex, int length)
	{
		int num = WritePosition + length;
		if (Size >= num)
		{
			System.Buffer.BlockCopy(sourceArray, sourceIndex, Buffer, WritePosition, length);
			WritePosition += length;
			return;
		}
		int num2 = sourceArray.Length / BlockSize;
		int num3 = sourceArray.Length % BlockSize;
		int num4 = WritePosition + 1;
		if (Size - num4 < num3)
		{
			num2++;
		}
		int num5 = num2 * BlockSize;
		T[] array = new T[Size + num5];
		System.Buffer.BlockCopy(Buffer, ReadPosition, array, 0, WritePosition - ReadPosition);
		System.Buffer.BlockCopy(sourceArray, sourceIndex, array, WritePosition - ReadPosition, length);
		WritePosition = WritePosition - ReadPosition + length;
		Buffer = array;
	}

	public void ResetIndex()
	{
		switch (State)
		{
		case EState.ReadAhead:
			ReadPosition = 0;
			break;
		case EState.WriteAhead:
		{
			int num2 = WritePosition - ReadPosition;
			for (int i = 0; i < num2; i++)
			{
				Buffer[i] = Buffer[ReadPosition + i];
			}
			ReadPosition = 0;
			WritePosition = num2;
			break;
		}
		case EState.ReadWriteAreEqual:
		{
			int readPosition = (WritePosition = 0);
			ReadPosition = readPosition;
			break;
		}
		}
	}

	public void Dispose()
	{
		Buffer = null;
	}
}
