using System;
using Unity.Collections;

namespace VirtualTexture;

public struct VTMinHeap : IDisposable
{
	private NativeArray<int> _heap;

	private NativeArray<int> _positionMap;

	private NativeArray<int> _lruKeys;

	private int _count;

	private int _capacity;

	public int Count => _count;

	public bool IsCreated => _heap.IsCreated;

	public VTMinHeap(int capacity, Allocator allocator)
	{
		_capacity = capacity;
		_count = 0;
		_heap = new NativeArray<int>(capacity, allocator, NativeArrayOptions.UninitializedMemory);
		_positionMap = new NativeArray<int>(capacity, allocator, NativeArrayOptions.UninitializedMemory);
		_lruKeys = new NativeArray<int>(capacity, allocator, NativeArrayOptions.UninitializedMemory);
		for (int i = 0; i < capacity; i++)
		{
			_positionMap.set_Item(i, -1);
			_lruKeys.set_Item(i, int.MinValue);
		}
	}

	public int Peek()
	{
		if (_count <= 0)
		{
			return -1;
		}
		return _heap.get_Item(0);
	}

	public int Pop()
	{
		if (_count == 0)
		{
			return -1;
		}
		int num = _heap.get_Item(0);
		_positionMap.set_Item(num, -1);
		int num2 = _count - 1;
		if (num2 > 0)
		{
			_heap.set_Item(0, _heap.get_Item(num2));
			_positionMap.set_Item(_heap.get_Item(0), 0);
			SiftDown(0);
		}
		_count--;
		return num;
	}

	public void Push(int tileIndex, int lruKey)
	{
		if (_positionMap.get_Item(tileIndex) >= 0)
		{
			UpdatePriority(tileIndex, lruKey);
			return;
		}
		_heap.set_Item(_count, tileIndex);
		_lruKeys.set_Item(tileIndex, lruKey);
		_positionMap.set_Item(tileIndex, _count);
		SiftUp(_count);
		_count++;
	}

	public void UpdatePriority(int tileIndex, int newLruKey)
	{
		int num = _positionMap.get_Item(tileIndex);
		if (num >= 0)
		{
			int num2 = _lruKeys.get_Item(tileIndex);
			_lruKeys.set_Item(tileIndex, newLruKey);
			if (newLruKey < num2)
			{
				SiftUp(num);
			}
			else if (newLruKey > num2)
			{
				SiftDown(num);
			}
		}
	}

	public void Remove(int tileIndex)
	{
		int num = _positionMap.get_Item(tileIndex);
		if (num < 0)
		{
			return;
		}
		_positionMap.set_Item(tileIndex, -1);
		int num2 = _count - 1;
		if (num == num2)
		{
			_count--;
			return;
		}
		int num3 = _heap.get_Item(num2);
		_heap.set_Item(num, num3);
		_positionMap.set_Item(num3, num);
		_count--;
		int num4 = _lruKeys.get_Item(num3);
		int index = (num - 1) / 2;
		if (num > 0 && num4 < _lruKeys.get_Item(_heap.get_Item(index)))
		{
			SiftUp(num);
		}
		else
		{
			SiftDown(num);
		}
	}

	public void SetLruKey(int tileIndex, int lruKey)
	{
		_lruKeys.set_Item(tileIndex, lruKey);
	}

	public int GetLruKey(int tileIndex)
	{
		return _lruKeys.get_Item(tileIndex);
	}

	public bool Contains(int tileIndex)
	{
		return _positionMap.get_Item(tileIndex) >= 0;
	}

	public int GetHeapPosition(int tileIndex)
	{
		return _positionMap.get_Item(tileIndex);
	}

	public static int EncodeLruKey(int frameCount, int mip)
	{
		return (frameCount << 4) | (mip & 0xF);
	}

	public static int DecodeFrame(int lruKey)
	{
		return lruKey >> 4;
	}

	public static int DecodeMip(int lruKey)
	{
		return lruKey & 0xF;
	}

	private void SiftUp(int heapIndex)
	{
		while (heapIndex > 0)
		{
			int num = (heapIndex - 1) / 2;
			int num2 = _heap.get_Item(heapIndex);
			int num3 = _heap.get_Item(num);
			if (_lruKeys.get_Item(num2) < _lruKeys.get_Item(num3))
			{
				_heap.set_Item(heapIndex, num3);
				_heap.set_Item(num, num2);
				_positionMap.set_Item(num2, num);
				_positionMap.set_Item(num3, heapIndex);
				heapIndex = num;
				continue;
			}
			break;
		}
	}

	private void SiftDown(int heapIndex)
	{
		int num = _count / 2;
		while (heapIndex < num)
		{
			int num2 = heapIndex * 2 + 1;
			int num3 = num2 + 1;
			int num4 = _heap.get_Item(heapIndex);
			int num5 = _heap.get_Item(num2);
			if (num3 < _count && _lruKeys.get_Item(_heap.get_Item(num3)) < _lruKeys.get_Item(num5))
			{
				num2 = num3;
				num5 = _heap.get_Item(num2);
			}
			if (_lruKeys.get_Item(num4) > _lruKeys.get_Item(num5))
			{
				_heap.set_Item(heapIndex, num5);
				_heap.set_Item(num2, num4);
				_positionMap.set_Item(num4, num2);
				_positionMap.set_Item(num5, heapIndex);
				heapIndex = num2;
				continue;
			}
			break;
		}
	}

	public void Clear()
	{
		for (int i = 0; i < _count; i++)
		{
			_positionMap.set_Item(_heap.get_Item(i), -1);
		}
		_count = 0;
	}

	public void Dispose()
	{
		if (_heap.IsCreated)
		{
			_heap.Dispose();
		}
		if (_positionMap.IsCreated)
		{
			_positionMap.Dispose();
		}
		if (_lruKeys.IsCreated)
		{
			_lruKeys.Dispose();
		}
	}

	public NativeArray<int> GetHeapArray()
	{
		return _heap;
	}

	public NativeArray<int> GetPositionMapArray()
	{
		return _positionMap;
	}

	public NativeArray<int> GetLruKeysArray()
	{
		return _lruKeys;
	}

	public int GetCount()
	{
		return _count;
	}

	public void SetCount(int count)
	{
		_count = count;
	}

	public void RebuildHeap()
	{
		for (int num = (_count - 2) / 2; num >= 0; num--)
		{
			SiftDown(num);
		}
	}

	public void SetLruKeyNoResize(int tileIndex, int lruKey)
	{
		if (tileIndex >= 0 && tileIndex < _lruKeys.Length)
		{
			_lruKeys.set_Item(tileIndex, lruKey);
		}
	}

	public void BatchSiftDown(NativeParallelHashSet<int> updatedTileIndices)
	{
		foreach (int item in updatedTileIndices)
		{
			int num = _positionMap.get_Item(item);
			if (num >= 0)
			{
				SiftDown(num);
			}
		}
	}

	public void BatchSiftDown(NativeArray<int> updatedTileIndices, int count)
	{
		for (int i = 0; i < count; i++)
		{
			int index = updatedTileIndices.get_Item(i);
			int num = _positionMap.get_Item(index);
			if (num >= 0)
			{
				SiftDown(num);
			}
		}
	}
}
