using System;
using CSnap.Math;

namespace CSnap.Client;

public class DownloadAverageCalculator
{
	private readonly float[] _buffer;

	private readonly int _capacity;

	private int _count;

	private int _head;

	private int _tail;

	private float _sum;

	public int Count => _count;

	public DownloadAverageCalculator(int capacity)
	{
		if (capacity <= 0)
		{
			throw new ArgumentException("容量必须大于0", "capacity");
		}
		_capacity = capacity;
		_buffer = new float[capacity];
		_count = 0;
		_head = 0;
		_tail = 0;
		_sum = 0f;
	}

	public void AddValue(float value)
	{
		lock (_buffer)
		{
			if (_count < _capacity)
			{
				_buffer[_head] = value;
				_head = (_head + 1) % _capacity;
				_count++;
				_sum += value;
			}
			else
			{
				float num = _buffer[_tail];
				_sum -= num;
				_buffer[_tail] = value;
				_tail = (_tail + 1) % _capacity;
				_head = (_head + 1) % _capacity;
				_sum += value;
			}
		}
	}

	public float GetAverage()
	{
		lock (_buffer)
		{
			if (_count == 0)
			{
				return 0f;
			}
			return math.abs(_sum / (float)_count);
		}
	}

	private float[] GetBufferValues()
	{
		float[] array = new float[_count];
		if (_count > 0)
		{
			int num = _tail;
			for (int i = 0; i < _count; i++)
			{
				array[i] = _buffer[num];
				num = (num + 1) % _capacity;
			}
		}
		return array;
	}

	public void Clear()
	{
		lock (_buffer)
		{
			Array.Clear(_buffer, 0, _buffer.Length);
			_count = 0;
			_head = 0;
			_tail = 0;
			_sum = 0f;
		}
	}
}
