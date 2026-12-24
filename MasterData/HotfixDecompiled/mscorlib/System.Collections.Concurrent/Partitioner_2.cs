namespace System.Collections.Concurrent
{
	public static class Partitioner
	{
		private abstract class DynamicPartitionEnumerator_Abstract<TSource, TSourceReader> : IEnumerator<KeyValuePair<long, TSource>>, IDisposable, IEnumerator
		{
			protected readonly TSourceReader _sharedReader;

			protected static int s_defaultMaxChunkSize = GetDefaultChunkSize<TSource>();

			protected SharedInt _currentChunkSize;

			protected SharedInt _localOffset;

			private int _doublingCountdown;

			protected readonly int _maxChunkSize;

			protected readonly SharedLong _sharedIndex;

			protected abstract bool HasNoElementsLeft { get; }

			public abstract KeyValuePair<long, TSource> Current { get; }

			object IEnumerator.Current => Current;

			protected DynamicPartitionEnumerator_Abstract(TSourceReader sharedReader, SharedLong sharedIndex, bool useSingleChunking)
			{
				_sharedReader = sharedReader;
				_sharedIndex = sharedIndex;
				_maxChunkSize = (useSingleChunking ? 1 : s_defaultMaxChunkSize);
			}

			protected abstract bool GrabNextChunk(int requestedChunkSize);

			public abstract void Dispose();

			public void Reset()
			{
				throw new NotSupportedException();
			}

			public bool MoveNext()
			{
				if (_localOffset == null)
				{
					_localOffset = new SharedInt(-1);
					_currentChunkSize = new SharedInt(0);
					_doublingCountdown = 3;
				}
				if (_localOffset.Value < _currentChunkSize.Value - 1)
				{
					_localOffset.Value++;
					return true;
				}
				int requestedChunkSize;
				if (_currentChunkSize.Value == 0)
				{
					requestedChunkSize = 1;
				}
				else if (_doublingCountdown > 0)
				{
					requestedChunkSize = _currentChunkSize.Value;
				}
				else
				{
					requestedChunkSize = Math.Min(_currentChunkSize.Value * 2, _maxChunkSize);
					_doublingCountdown = 3;
				}
				_doublingCountdown--;
				if (GrabNextChunk(requestedChunkSize))
				{
					_localOffset.Value = 0;
					return true;
				}
				return false;
			}
		}

		private class DynamicPartitionerForIEnumerable<TSource> : OrderablePartitioner<TSource>
		{
			private class InternalPartitionEnumerable : IEnumerable<KeyValuePair<long, TSource>>, IEnumerable, IDisposable
			{
				private readonly IEnumerator<TSource> _sharedReader;

				private SharedLong _sharedIndex;

				private volatile KeyValuePair<long, TSource>[] _fillBuffer;

				private volatile int _fillBufferSize;

				private volatile int _fillBufferCurrentPosition;

				private volatile int _activeCopiers;

				private SharedBool _hasNoElementsLeft;

				private SharedBool _sourceDepleted;

				private object _sharedLock;

				private bool _disposed;

				private SharedInt _activePartitionCount;

				private readonly bool _useSingleChunking;

				internal InternalPartitionEnumerable(IEnumerator<TSource> sharedReader, bool useSingleChunking, bool isStaticPartitioning)
				{
					_sharedReader = sharedReader;
					_sharedIndex = new SharedLong(-1L);
					_hasNoElementsLeft = new SharedBool(value: false);
					_sourceDepleted = new SharedBool(value: false);
					_sharedLock = new object();
					_useSingleChunking = useSingleChunking;
					if (!_useSingleChunking)
					{
						_fillBuffer = new KeyValuePair<long, TSource>[((PlatformHelper.ProcessorCount <= 4) ? 1 : 4) * GetDefaultChunkSize<TSource>()];
					}
					if (isStaticPartitioning)
					{
						_activePartitionCount = new SharedInt(0);
					}
					else
					{
						_activePartitionCount = null;
					}
				}

				public IEnumerator<KeyValuePair<long, TSource>> GetEnumerator()
				{
					if (_disposed)
					{
						throw new ObjectDisposedException("Can not call GetEnumerator on partitions after the source enumerable is disposed");
					}
					return new InternalPartitionEnumerator(_sharedReader, _sharedIndex, _hasNoElementsLeft, _activePartitionCount, this, _useSingleChunking);
				}

				IEnumerator IEnumerable.GetEnumerator()
				{
					return GetEnumerator();
				}

				private void TryCopyFromFillBuffer(KeyValuePair<long, TSource>[] destArray, int requestedChunkSize, ref int actualNumElementsGrabbed)
				{
					actualNumElementsGrabbed = 0;
					KeyValuePair<long, TSource>[] fillBuffer = _fillBuffer;
					if (fillBuffer != null && _fillBufferCurrentPosition < _fillBufferSize)
					{
						Interlocked.Increment(ref _activeCopiers);
						int num = Interlocked.Add(ref _fillBufferCurrentPosition, requestedChunkSize);
						int num2 = num - requestedChunkSize;
						if (num2 < _fillBufferSize)
						{
							actualNumElementsGrabbed = ((num < _fillBufferSize) ? num : (_fillBufferSize - num2));
							Array.Copy(fillBuffer, num2, destArray, 0, actualNumElementsGrabbed);
						}
						Interlocked.Decrement(ref _activeCopiers);
					}
				}

				internal bool GrabChunk(KeyValuePair<long, TSource>[] destArray, int requestedChunkSize, ref int actualNumElementsGrabbed)
				{
					actualNumElementsGrabbed = 0;
					if (_hasNoElementsLeft.Value)
					{
						return false;
					}
					if (_useSingleChunking)
					{
						return GrabChunk_Single(destArray, requestedChunkSize, ref actualNumElementsGrabbed);
					}
					return GrabChunk_Buffered(destArray, requestedChunkSize, ref actualNumElementsGrabbed);
				}

				internal bool GrabChunk_Single(KeyValuePair<long, TSource>[] destArray, int requestedChunkSize, ref int actualNumElementsGrabbed)
				{
					lock (_sharedLock)
					{
						if (_hasNoElementsLeft.Value)
						{
							return false;
						}
						try
						{
							if (_sharedReader.MoveNext())
							{
								_sharedIndex.Value = checked(_sharedIndex.Value + 1);
								destArray[0] = new KeyValuePair<long, TSource>(_sharedIndex.Value, _sharedReader.Current);
								actualNumElementsGrabbed = 1;
								return true;
							}
							_sourceDepleted.Value = true;
							_hasNoElementsLeft.Value = true;
							return false;
						}
						catch
						{
							_sourceDepleted.Value = true;
							_hasNoElementsLeft.Value = true;
							throw;
						}
					}
				}

				internal bool GrabChunk_Buffered(KeyValuePair<long, TSource>[] destArray, int requestedChunkSize, ref int actualNumElementsGrabbed)
				{
					TryCopyFromFillBuffer(destArray, requestedChunkSize, ref actualNumElementsGrabbed);
					if (actualNumElementsGrabbed == requestedChunkSize)
					{
						return true;
					}
					if (_sourceDepleted.Value)
					{
						_hasNoElementsLeft.Value = true;
						_fillBuffer = null;
						return actualNumElementsGrabbed > 0;
					}
					lock (_sharedLock)
					{
						if (_sourceDepleted.Value)
						{
							return actualNumElementsGrabbed > 0;
						}
						try
						{
							if (_activeCopiers > 0)
							{
								SpinWait spinWait = default;
								while (_activeCopiers > 0)
								{
									spinWait.SpinOnce();
								}
							}
							while (actualNumElementsGrabbed < requestedChunkSize)
							{
								if (_sharedReader.MoveNext())
								{
									_sharedIndex.Value = checked(_sharedIndex.Value + 1);
									destArray[actualNumElementsGrabbed] = new KeyValuePair<long, TSource>(_sharedIndex.Value, _sharedReader.Current);
									actualNumElementsGrabbed++;
									continue;
								}
								_sourceDepleted.Value = true;
								break;
							}
							KeyValuePair<long, TSource>[] fillBuffer = _fillBuffer;
							if (!_sourceDepleted.Value && fillBuffer != null && _fillBufferCurrentPosition >= fillBuffer.Length)
							{
								for (int i = 0; i < fillBuffer.Length; i++)
								{
									if (_sharedReader.MoveNext())
									{
										_sharedIndex.Value = checked(_sharedIndex.Value + 1);
										fillBuffer[i] = new KeyValuePair<long, TSource>(_sharedIndex.Value, _sharedReader.Current);
										continue;
									}
									_sourceDepleted.Value = true;
									_fillBufferSize = i;
									break;
								}
								_fillBufferCurrentPosition = 0;
							}
						}
						catch
						{
							_sourceDepleted.Value = true;
							_hasNoElementsLeft.Value = true;
							throw;
						}
					}
					return actualNumElementsGrabbed > 0;
				}

				public void Dispose()
				{
					if (!_disposed)
					{
						_disposed = true;
						_sharedReader.Dispose();
					}
				}
			}

			private class InternalPartitionEnumerator : DynamicPartitionEnumerator_Abstract<TSource, IEnumerator<TSource>>
			{
				private KeyValuePair<long, TSource>[] _localList;

				private readonly SharedBool _hasNoElementsLeft;

				private readonly SharedInt _activePartitionCount;

				private InternalPartitionEnumerable _enumerable;

				protected override bool HasNoElementsLeft => _hasNoElementsLeft.Value;

				public override KeyValuePair<long, TSource> Current
				{
					get
					{
						if (_currentChunkSize == null)
						{
							throw new InvalidOperationException("MoveNext must be called at least once before calling Current.");
						}
						return _localList[_localOffset.Value];
					}
				}

				internal InternalPartitionEnumerator(IEnumerator<TSource> sharedReader, SharedLong sharedIndex, SharedBool hasNoElementsLeft, SharedInt activePartitionCount, InternalPartitionEnumerable enumerable, bool useSingleChunking)
					: base(sharedReader, sharedIndex, useSingleChunking)
				{
					_hasNoElementsLeft = hasNoElementsLeft;
					_enumerable = enumerable;
					_activePartitionCount = activePartitionCount;
					if (_activePartitionCount != null)
					{
						Interlocked.Increment(ref _activePartitionCount.Value);
					}
				}

				protected override bool GrabNextChunk(int requestedChunkSize)
				{
					if (HasNoElementsLeft)
					{
						return false;
					}
					if (_localList == null)
					{
						_localList = new KeyValuePair<long, TSource>[_maxChunkSize];
					}
					return _enumerable.GrabChunk(_localList, requestedChunkSize, ref _currentChunkSize.Value);
				}

				public override void Dispose()
				{
					if (_activePartitionCount != null && Interlocked.Decrement(ref _activePartitionCount.Value) == 0)
					{
						_enumerable.Dispose();
					}
				}
			}

			private IEnumerable<TSource> _source;

			private readonly bool _useSingleChunking;

			public override bool SupportsDynamicPartitions => true;

			internal DynamicPartitionerForIEnumerable(IEnumerable<TSource> source, EnumerablePartitionerOptions partitionerOptions)
				: base(true, false, true)
			{
				_source = source;
				_useSingleChunking = (partitionerOptions & EnumerablePartitionerOptions.NoBuffering) != 0;
			}

			public override IEnumerable<KeyValuePair<long, TSource>> GetOrderableDynamicPartitions()
			{
				return new InternalPartitionEnumerable(_source.GetEnumerator(), _useSingleChunking, isStaticPartitioning: false);
			}
		}

		private class SharedInt
		{
			internal volatile int Value;

			internal SharedInt(int value)
			{
				Value = value;
			}
		}

		private class SharedBool
		{
			internal volatile bool Value;

			internal SharedBool(bool value)
			{
				Value = value;
			}
		}

		private class SharedLong
		{
			internal long Value;

			internal SharedLong(long value)
			{
				Value = value;
			}
		}

		public static OrderablePartitioner<TSource> Create<TSource>(IEnumerable<TSource> source)
		{
			return Create(source, EnumerablePartitionerOptions.None);
		}

		public static OrderablePartitioner<TSource> Create<TSource>(IEnumerable<TSource> source, EnumerablePartitionerOptions partitionerOptions)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			if ((partitionerOptions & ~EnumerablePartitionerOptions.NoBuffering) != 0)
			{
				throw new ArgumentOutOfRangeException("partitionerOptions");
			}
			return new DynamicPartitionerForIEnumerable<TSource>(source, partitionerOptions);
		}

		private static int GetDefaultChunkSize<TSource>()
		{
			if (default(TSource) != null || Nullable.GetUnderlyingType(typeof(TSource)) != null)
			{
				return 128;
			}
			return 512 / IntPtr.Size;
		}
	}
}
