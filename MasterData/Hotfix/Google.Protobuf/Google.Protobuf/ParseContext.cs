using System;
using System.Buffers;
using System.Runtime.CompilerServices;
using System.Security;

namespace Google.Protobuf;

[Obsolete("Types with embedded references are not supported in this version of your compiler.", true)]
[SecuritySafeCritical]
public ref struct ParseContext : ValueType
{
	internal const int DefaultRecursionLimit = 100;

	internal const int DefaultSizeLimit = int.MaxValue;

	internal ReadOnlySpan<byte> buffer;

	internal ParserInternalState state;

	internal uint LastTag => state.lastTag;

	internal bool DiscardUnknownFields
	{
		get
		{
			return state.DiscardUnknownFields;
		}
		set
		{
			state.DiscardUnknownFields = value;
		}
	}

	internal ExtensionRegistry ExtensionRegistry
	{
		get
		{
			return state.ExtensionRegistry;
		}
		set
		{
			state.ExtensionRegistry = value;
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static void Initialize(ReadOnlySpan<byte> buffer, out ParseContext ctx)
	{
		ParserInternalState parserInternalState = new ParserInternalState
		{
			sizeLimit = int.MaxValue,
			recursionLimit = 100,
			currentLimit = int.MaxValue,
			bufferSize = buffer.Length
		};
		Initialize(buffer, ref parserInternalState, out ctx);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static void Initialize(ReadOnlySpan<byte> buffer, ref ParserInternalState state, out ParseContext ctx)
	{
		ctx.buffer = buffer;
		ctx.state = state;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static void Initialize(CodedInputStream input, out ParseContext ctx)
	{
		ctx.buffer = new ReadOnlySpan<byte>(input.InternalBuffer);
		ctx.state = input.InternalState;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static void Initialize(ReadOnlySequence<byte> input, out ParseContext ctx)
	{
		Initialize(input, 100, out ctx);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static void Initialize(ReadOnlySequence<byte> input, int recursionLimit, out ParseContext ctx)
	{
		ctx.buffer = default;
		ctx.state = default;
		ctx.state.lastTag = 0u;
		ctx.state.recursionDepth = 0;
		ctx.state.sizeLimit = int.MaxValue;
		ctx.state.recursionLimit = recursionLimit;
		ctx.state.currentLimit = int.MaxValue;
		SegmentedBufferHelper.Initialize(input, out ctx.state.segmentedBufferHelper, out ctx.buffer);
		ctx.state.bufferPos = 0;
		ctx.state.bufferSize = ctx.buffer.Length;
		ctx.state.DiscardUnknownFields = false;
		ctx.state.ExtensionRegistry = null;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public uint ReadTag()
	{
		return ParsingPrimitives.ParseTag(ref buffer, ref state);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public double ReadDouble()
	{
		return ParsingPrimitives.ParseDouble(ref buffer, ref state);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public float ReadFloat()
	{
		return ParsingPrimitives.ParseFloat(ref buffer, ref state);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public unsafe ulong ReadUInt64()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0005: Stack underflow*/ < checked(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(short*)(nint)/*Error near IL_0008: Stack underflow*/;
		/*Error near IL_0008: Unknown opcode: 0xC5*/;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public unsafe long ReadInt64()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0005: Stack underflow*/ < checked(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(short*)(nint)/*Error near IL_0008: Stack underflow*/;
		/*Error near IL_0008: Unknown opcode: 0xC5*/;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public unsafe int ReadInt32()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0005: Stack underflow*/ < checked(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(short*)(nint)/*Error near IL_0008: Stack underflow*/;
		/*Error near IL_0008: Unknown opcode: 0xC5*/;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public unsafe ulong ReadFixed64()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0005: Stack underflow*/ < checked(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(short*)(nint)/*Error near IL_0008: Stack underflow*/;
		/*Error near IL_0008: Unknown opcode: 0xC5*/;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public unsafe uint ReadFixed32()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0005: Stack underflow*/ < checked(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(short*)(nint)/*Error near IL_0008: Stack underflow*/;
		/*Error near IL_0008: Unknown opcode: 0xC5*/;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public bool ReadBool()
	{
		return ParsingPrimitives.ParseRawVarint64(ref buffer, ref state) != 0;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public string ReadString()
	{
		return ParsingPrimitives.ReadString(ref buffer, ref state);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void ReadMessage(IMessage message)
	{
		ParsingPrimitivesMessages.ReadMessage(ref this, message);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void ReadGroup(IMessage message)
	{
		ParsingPrimitivesMessages.ReadGroup(ref this, message);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public ByteString ReadBytes()
	{
		return ParsingPrimitives.ReadBytes(ref buffer, ref state);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public unsafe uint ReadUInt32()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0005: Stack underflow*/ < checked(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(short*)(nint)/*Error near IL_0008: Stack underflow*/;
		/*Error near IL_0008: Unknown opcode: 0xC5*/;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public unsafe int ReadEnum()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0005: Stack underflow*/ < checked(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(short*)(nint)/*Error near IL_0008: Stack underflow*/;
		/*Error near IL_0008: Unknown opcode: 0xC5*/;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public unsafe int ReadSFixed32()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0005: Stack underflow*/ < checked(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(short*)(nint)/*Error near IL_0008: Stack underflow*/;
		/*Error near IL_0008: Unknown opcode: 0xC5*/;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public unsafe long ReadSFixed64()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0005: Stack underflow*/ < checked(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(short*)(nint)/*Error near IL_0008: Stack underflow*/;
		/*Error near IL_0008: Unknown opcode: 0xC5*/;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public int ReadSInt32()
	{
		return ParsingPrimitives.DecodeZigZag32(ParsingPrimitives.ParseRawVarint32(ref buffer, ref state));
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public long ReadSInt64()
	{
		return ParsingPrimitives.DecodeZigZag64(ParsingPrimitives.ParseRawVarint64(ref buffer, ref state));
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public unsafe int ReadLength()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0005: Stack underflow*/ < checked(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(short*)(nint)/*Error near IL_0008: Stack underflow*/;
		/*Error near IL_0008: Unknown opcode: 0xC5*/;
	}

	internal void CopyStateTo(CodedInputStream input)
	{
		input.InternalState = state;
	}

	internal void LoadStateFrom(CodedInputStream input)
	{
		state = input.InternalState;
	}
}
