using System;
using System.Buffers;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Unity.Mathematics;
using Unity.Profiling;

namespace Lens.Gameplay.Managers.WorldScene.Utils;

public class StreamReadScheduler : IDisposable
{
	private class BatchTask
	{
		public int2 Pos;

		public int4 Group;

		public List<(int start, int length, int bias)> Ranges = new List<(int, int, int)>();

		public Action<int2, int4, byte[]> Callback;

		public CancellationToken Token;

		public byte[] Buffer;
	}

	private Stream _stream;

	private readonly BlockingCollection<BatchTask> _queue = new BlockingCollection<BatchTask>();

	private readonly CancellationTokenSource _cts = new CancellationTokenSource();

	private readonly Task _worker;

	private readonly SynchronizationContext _mainContext;

	private readonly ConcurrentDictionary<(int2, int4), CancellationTokenSource> _batchTokens = new ConcurrentDictionary<(int2, int4), CancellationTokenSource>();

	private const int k_SharedPoolMaxBufferBytes = 1048576;

	private const int k_MaxPooledBufferBytes = 2097152;

	private const int k_MaxBuffersPerBucket = 2;

	private static readonly int[] k_PrewarmBufferTiers = new int[5] { 131072, 262144, 524288, 1048576, 2097152 };

	private readonly ArrayPool<byte> m_LargeBufferPool = ArrayPool<byte>.Create(2097152, 2);

	private static readonly ProfilerMarker<int> s_RentMarker = new ProfilerMarker<int>("[Batch] Rent", "RequestBytes");

	private static readonly ProfilerMarker<int> s_AddMarker = new ProfilerMarker<int>("[Batch] Add", "BufferBytes");

	private static readonly ProfilerMarker s_PrewarmBufferPoolMarker = new ProfilerMarker("[Batch] PrewarmBufferPool");

	public StreamReadScheduler(string path)
	{
		FileStream stream = File.OpenRead(path);
		_stream = stream;
		_mainContext = SynchronizationContext.Current ?? throw new InvalidOperationException("必须在主线程创建调度器");
		_worker = Task.Run((Action)ProcessQueue);
	}

	[MethodImpl((MethodImplOptions)256)]
	private byte[] RentBuffer(int minimumLength)
	{
		if (minimumLength > 1048576)
		{
			return m_LargeBufferPool.Rent(minimumLength);
		}
		return ArrayPool<byte>.Shared.Rent(minimumLength);
	}

	[MethodImpl((MethodImplOptions)256)]
	private void ReturnBuffer(byte[] buffer)
	{
		if (buffer.Length <= 1048576)
		{
			ArrayPool<byte>.Shared.Return(buffer);
		}
		else
		{
			m_LargeBufferPool.Return(buffer);
		}
	}

	public void PrewarmBufferPool()
	{
		using (s_PrewarmBufferPoolMarker.Auto())
		{
			byte[][] array = new byte[2][];
			int num = 0;
			int[] array2 = k_PrewarmBufferTiers;
			foreach (int minimumLength in array2)
			{
				int j = 0;
				try
				{
					for (; j < 2; j++)
					{
						array[j] = RentBuffer(minimumLength);
						num++;
					}
				}
				finally
				{
					for (int k = 0; k < j; k++)
					{
						ReturnBuffer(array[k]);
					}
				}
			}
		}
	}

	public void ReadBatch((int start, int length)[] ranges, int2 pos, int4 group, Action<int2, int4, byte[]> callback)
	{
		(int2, int4) key = (pos, group);
		if (_batchTokens.ContainsKey(key))
		{
			return;
		}
		CancellationTokenSource cancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(_cts.Token);
		_batchTokens.set_Item(key, cancellationTokenSource);
		int num = 0;
		BatchTask batchTask = new BatchTask
		{
			Pos = pos,
			Group = group,
			Callback = callback,
			Token = cancellationTokenSource.Token
		};
		for (int i = 0; i < ranges.Length; i++)
		{
			var (item, num2) = ranges[i];
			batchTask.Ranges.Add((item, num2, num));
			num += num2;
		}
		using (s_RentMarker.Auto(num))
		{
			batchTask.Buffer = RentBuffer(num);
		}
		using (s_AddMarker.Auto(batchTask.Buffer.Length))
		{
			_queue.Add(batchTask);
		}
	}

	public void Cancel(int2 pos, int group)
	{
		(int2, int) tuple = (pos, group);
		ConcurrentDictionary<(int2, int4), CancellationTokenSource> batchTokens = _batchTokens;
		(int2, int) tuple2 = tuple;
		if (batchTokens.TryRemove((tuple2.Item1, tuple2.Item2), out var value))
		{
			value.Cancel();
			value.Dispose();
		}
	}

	private void ProcessQueue()
	{
		try
		{
			while (!_cts.IsCancellationRequested)
			{
				BatchTask batch;
				try
				{
					batch = _queue.Take(_cts.Token);
				}
				catch (OperationCanceledException)
				{
					break;
				}
				if (batch.Token.IsCancellationRequested)
				{
					ReturnBuffer(batch.Buffer);
					continue;
				}
				foreach (var (num, num2, num3) in batch.Ranges)
				{
					_stream.Seek(num, SeekOrigin.Begin);
					int num4;
					for (int i = 0; i < num2; i += num4)
					{
						num4 = _stream.Read(batch.Buffer, num3 + i, num2 - i);
						if (num4 == 0)
						{
							break;
						}
					}
					if (!batch.Token.IsCancellationRequested)
					{
						continue;
					}
					ReturnBuffer(batch.Buffer);
					goto IL_01bb;
				}
				(int2 Pos, int4 Group) key = (Pos: batch.Pos, Group: batch.Group);
				if (!batch.Token.IsCancellationRequested && _batchTokens.ContainsKey(key))
				{
					_mainContext.Post((object _) =>
					{
						try
						{
							if (!batch.Token.IsCancellationRequested && _batchTokens.ContainsKey(key))
							{
								batch.Callback?.Invoke(batch.Pos, batch.Group, batch.Buffer);
							}
						}
						finally
						{
							ReturnBuffer(batch.Buffer);
							if (_batchTokens.TryRemove((batch.Pos, batch.Group), out var value2))
							{
								value2.Dispose();
							}
						}
					}, null);
				}
				else
				{
					ReturnBuffer(batch.Buffer);
					if (_batchTokens.TryRemove((batch.Pos, batch.Group), out var value))
					{
						value.Dispose();
					}
				}
				IL_01bb:;
			}
		}
		catch (OperationCanceledException)
		{
		}
	}

	public void Dispose()
	{
		_cts.Cancel();
		try
		{
			_worker.Wait();
		}
		catch
		{
		}
		_cts.Dispose();
		BatchTask item;
		while (_queue.TryTake(out item))
		{
			ReturnBuffer(item.Buffer);
		}
		_queue.Dispose();
		foreach (KeyValuePair<(int2, int4), CancellationTokenSource> batchToken in _batchTokens)
		{
			batchToken.Value.Dispose();
		}
		_batchTokens.Clear();
		if (_stream != null)
		{
			_stream.Dispose();
			_stream = null;
		}
	}
}
