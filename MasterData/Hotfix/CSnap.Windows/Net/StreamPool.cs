using System.Collections.Generic;
using Main.Client;

namespace Net;

public class StreamPool : SingletonCtor<StreamPool>
{
	private Dictionary<int, Queue<DoubleEndStream>> _streamQueueDict = new Dictionary<int, Queue<DoubleEndStream>>(10);

	private object lockObj = new object();

	public DoubleEndStream Generate(int size, bool isReverse)
	{
		lock (lockObj)
		{
			if (_streamQueueDict.TryGetValue(size, out var value))
			{
				if (value.Count > 0)
				{
					DoubleEndStream doubleEndStream = value.Dequeue();
					doubleEndStream.Reset(isReverse);
					return doubleEndStream;
				}
				return new DoubleEndStream(size, isReverse);
			}
			return new DoubleEndStream(size, isReverse);
		}
	}

	public void Release(DoubleEndStream stream)
	{
		if (stream == null)
		{
			return;
		}
		lock (lockObj)
		{
			if (_streamQueueDict.TryGetValue((int)stream.capacity, out var value))
			{
				value.Enqueue(stream);
				return;
			}
			value = new Queue<DoubleEndStream>();
			value.Enqueue(stream);
			_streamQueueDict.Add((int)stream.capacity, value);
		}
	}
}
