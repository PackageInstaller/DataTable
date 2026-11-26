using System;
using System.Collections.Generic;

namespace Lens.Framework.GCOptimize;

public sealed class StreamBufferPool
{
	private const int BUFFER_POOL_SIZE = 500;

	private static Dictionary<int, Queue<StreamBuffer>> streamPool = new Dictionary<int, Queue<StreamBuffer>>();

	private static Dictionary<int, Queue<byte[]>> bufferPool = new Dictionary<int, Queue<byte[]>>();

	private static volatile int streamCount = 0;

	private static volatile int bufferCount = 0;

	public static StreamBuffer GetStream(int expectedSize, bool canWrite, bool canRead)
	{
		if (expectedSize <= 0)
		{
			throw new Exception("expectedSize must > 0!");
		}
		Queue<StreamBuffer> value = null;
		StreamBuffer streamBuffer = null;
		lock (streamPool)
		{
			if (!streamPool.TryGetValue(expectedSize, out value))
			{
				value = new Queue<StreamBuffer>();
				streamPool.Add(expectedSize, value);
			}
			if (value.Count > 0)
			{
				streamCount--;
				streamBuffer = value.Dequeue();
				streamBuffer.SetOperate(canWrite, canRead);
			}
		}
		if (streamBuffer == null)
		{
			streamBuffer = new StreamBuffer(expectedSize, canWrite, canRead);
		}
		return streamBuffer;
	}

	public static void RecycleStream(StreamBuffer stream)
	{
		if (stream == null || stream.size == 0)
		{
			return;
		}
		Queue<StreamBuffer> value = null;
		lock (streamPool)
		{
			if (!streamPool.TryGetValue(stream.size, out value))
			{
				value = new Queue<StreamBuffer>();
				streamPool.Add(stream.size, value);
			}
			stream.ClearBuffer();
			stream.Reset();
			streamCount++;
			value.Enqueue(stream);
		}
	}

	public static byte[] GetBuffer(int expectedSize)
	{
		byte[] array = null;
		lock (bufferPool)
		{
			Queue<byte[]> value = null;
			if (!bufferPool.TryGetValue(expectedSize, out value))
			{
				value = new Queue<byte[]>();
				bufferPool.Add(expectedSize, value);
			}
			if (value.Count > 0)
			{
				bufferCount--;
				array = value.Dequeue();
			}
		}
		if (array == null)
		{
			array = new byte[expectedSize];
		}
		return array;
	}

	public static byte[] DeepCopy(byte[] bytes)
	{
		if (bytes == null)
		{
			return null;
		}
		if (bytes.Length == 0)
		{
			return new byte[0];
		}
		byte[] buffer = GetBuffer(bytes.Length);
		Buffer.BlockCopy(bytes, 0, buffer, 0, bytes.Length);
		return buffer;
	}

	public static void RecycleBuffer(byte[] buffer)
	{
		if (buffer == null || buffer.Length == 0 || bufferCount > 500)
		{
			return;
		}
		Queue<byte[]> value = null;
		lock (bufferPool)
		{
			if (!bufferPool.TryGetValue(buffer.Length, out value))
			{
				value = new Queue<byte[]>();
				bufferPool.Add(buffer.Length, value);
			}
			for (int i = 0; i < buffer.Length; i++)
			{
				buffer[i] = 0;
			}
			bufferCount++;
			value.Enqueue(buffer);
		}
	}
}
