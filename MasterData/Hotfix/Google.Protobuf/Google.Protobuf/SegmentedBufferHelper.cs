using System;
using System.Buffers;
using System.IO;
using System.Runtime.CompilerServices;
using System.Security;

namespace Google.Protobuf;

[SecuritySafeCritical]
internal struct SegmentedBufferHelper : ValueType
{
	private Nullable<int> totalLength;

	private ReadOnlySequence<byte>.Enumerator readOnlySequenceEnumerator;

	private CodedInputStream codedInputStream;

	public Nullable<int> TotalLength
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return totalLength;
		}
	}

	public CodedInputStream CodedInputStream => codedInputStream;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void Initialize(CodedInputStream codedInputStream, out SegmentedBufferHelper instance)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		instance.totalLength = ((codedInputStream.InternalInputStream == null) ? new Nullable<int>(codedInputStream.InternalBuffer.Length) : default(Nullable<int>));
		instance.readOnlySequenceEnumerator = default;
		instance.codedInputStream = codedInputStream;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void Initialize(ReadOnlySequence<byte> sequence, out SegmentedBufferHelper instance, out ReadOnlySpan<byte> firstSpan)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		instance.codedInputStream = null;
		ReadOnlyMemory<byte> readOnlyMemory;
		if (sequence.IsSingleSegment)
		{
			readOnlyMemory = sequence.First;
			firstSpan = readOnlyMemory.Span;
			instance.totalLength = new Nullable<int>(firstSpan.Length);
			instance.readOnlySequenceEnumerator = default;
		}
		else
		{
			instance.readOnlySequenceEnumerator = sequence.GetEnumerator();
			instance.totalLength = new Nullable<int>((int)sequence.Length);
			instance.readOnlySequenceEnumerator.MoveNext();
			readOnlyMemory = instance.readOnlySequenceEnumerator.Current;
			firstSpan = readOnlyMemory.Span;
		}
	}

	public bool RefillBuffer(ref ReadOnlySpan<byte> buffer, ref ParserInternalState state, bool mustSucceed)
	{
		if (codedInputStream != null)
		{
			return RefillFromCodedInputStream(ref buffer, ref state, mustSucceed);
		}
		return RefillFromReadOnlySequence(ref buffer, ref state, mustSucceed);
	}

	public static int PushLimit(ref ParserInternalState state, int byteLimit)
	{
		if (byteLimit < 0)
		{
			throw InvalidProtocolBufferException.NegativeSize();
		}
		byteLimit += state.totalBytesRetired + state.bufferPos;
		int currentLimit = state.currentLimit;
		if (byteLimit > currentLimit)
		{
			throw InvalidProtocolBufferException.TruncatedMessage();
		}
		state.currentLimit = byteLimit;
		RecomputeBufferSizeAfterLimit(ref state);
		return currentLimit;
	}

	public static void PopLimit(ref ParserInternalState state, int oldLimit)
	{
		state.currentLimit = oldLimit;
		RecomputeBufferSizeAfterLimit(ref state);
	}

	public static bool IsReachedLimit(ref ParserInternalState state)
	{
		if (state.currentLimit == int.MaxValue)
		{
			return false;
		}
		return state.totalBytesRetired + state.bufferPos >= state.currentLimit;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool IsAtEnd(ref ReadOnlySpan<byte> buffer, ref ParserInternalState state)
	{
		if (state.bufferPos == state.bufferSize)
		{
			return !state.segmentedBufferHelper.RefillBuffer(ref buffer, ref state, mustSucceed: false);
		}
		return false;
	}

	private bool RefillFromReadOnlySequence(ref ReadOnlySpan<byte> buffer, ref ParserInternalState state, bool mustSucceed)
	{
		CheckCurrentBufferIsEmpty(ref state);
		if (state.totalBytesRetired + state.bufferSize == state.currentLimit)
		{
			if (mustSucceed)
			{
				throw InvalidProtocolBufferException.TruncatedMessage();
			}
			return false;
		}
		state.totalBytesRetired += state.bufferSize;
		state.bufferPos = 0;
		state.bufferSize = 0;
		while (readOnlySequenceEnumerator.MoveNext())
		{
			buffer = readOnlySequenceEnumerator.Current.Span;
			state.bufferSize = buffer.Length;
			if (buffer.Length != 0)
			{
				break;
			}
		}
		if (state.bufferSize == 0)
		{
			if (mustSucceed)
			{
				throw InvalidProtocolBufferException.TruncatedMessage();
			}
			return false;
		}
		RecomputeBufferSizeAfterLimit(ref state);
		int num = state.totalBytesRetired + state.bufferSize + state.bufferSizeAfterLimit;
		if (num < 0 || num > state.sizeLimit)
		{
			throw InvalidProtocolBufferException.SizeLimitExceeded();
		}
		return true;
	}

	private bool RefillFromCodedInputStream(ref ReadOnlySpan<byte> buffer, ref ParserInternalState state, bool mustSucceed)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		CheckCurrentBufferIsEmpty(ref state);
		if (state.totalBytesRetired + state.bufferSize == state.currentLimit)
		{
			if (mustSucceed)
			{
				throw InvalidProtocolBufferException.TruncatedMessage();
			}
			return false;
		}
		Stream internalInputStream = codedInputStream.InternalInputStream;
		state.totalBytesRetired += state.bufferSize;
		state.bufferPos = 0;
		state.bufferSize = ((internalInputStream != null) ? internalInputStream.Read(codedInputStream.InternalBuffer, 0, buffer.Length) : 0);
		if (state.bufferSize < 0)
		{
			throw new InvalidOperationException("Stream.Read returned a negative count");
		}
		if (state.bufferSize == 0)
		{
			if (mustSucceed)
			{
				throw InvalidProtocolBufferException.TruncatedMessage();
			}
			return false;
		}
		RecomputeBufferSizeAfterLimit(ref state);
		int num = state.totalBytesRetired + state.bufferSize + state.bufferSizeAfterLimit;
		if (num < 0 || num > state.sizeLimit)
		{
			throw InvalidProtocolBufferException.SizeLimitExceeded();
		}
		return true;
	}

	private static void RecomputeBufferSizeAfterLimit(ref ParserInternalState state)
	{
		state.bufferSize += state.bufferSizeAfterLimit;
		int num = state.totalBytesRetired + state.bufferSize;
		if (num > state.currentLimit)
		{
			state.bufferSizeAfterLimit = num - state.currentLimit;
			state.bufferSize -= state.bufferSizeAfterLimit;
		}
		else
		{
			state.bufferSizeAfterLimit = 0;
		}
	}

	private static void CheckCurrentBufferIsEmpty(ref ParserInternalState state)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (state.bufferPos < state.bufferSize)
		{
			throw new InvalidOperationException("RefillBuffer() called when buffer wasn't empty.");
		}
	}
}
