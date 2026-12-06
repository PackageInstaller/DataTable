using System;
using System.Security;

namespace Google.Protobuf;

[SecuritySafeCritical]
internal static class ParsingPrimitivesWrappers : Object
{
	internal static Nullable<float> ReadFloatWrapperLittleEndian(ref ReadOnlySpan<byte> buffer, ref ParserInternalState state)
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		if (state.bufferPos + 6 <= state.bufferSize)
		{
			switch ((int)buffer.get_Item(state.bufferPos))
			{
			case 0:
				state.bufferPos++;
				return new Nullable<float>(0f);
			case 5:
				if (buffer.get_Item(state.bufferPos + 1) == 13)
				{
					state.bufferPos += 2;
					return new Nullable<float>(ParsingPrimitives.ParseFloat(ref buffer, ref state));
				}
				goto default;
			default:
				return ReadFloatWrapperSlow(ref buffer, ref state);
			}
		}
		return ReadFloatWrapperSlow(ref buffer, ref state);
	}

	internal static Nullable<float> ReadFloatWrapperSlow(ref ReadOnlySpan<byte> buffer, ref ParserInternalState state)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		int num = ParsingPrimitives.ParseLength(ref buffer, ref state);
		if (num == 0)
		{
			return new Nullable<float>(0f);
		}
		int num2 = state.totalBytesRetired + state.bufferPos + num;
		float num3 = 0f;
		do
		{
			if (ParsingPrimitives.ParseTag(ref buffer, ref state) == 13)
			{
				num3 = ParsingPrimitives.ParseFloat(ref buffer, ref state);
			}
			else
			{
				ParsingPrimitivesMessages.SkipLastField(ref buffer, ref state);
			}
		}
		while (state.totalBytesRetired + state.bufferPos < num2);
		return new Nullable<float>(num3);
	}

	internal static Nullable<double> ReadDoubleWrapperLittleEndian(ref ReadOnlySpan<byte> buffer, ref ParserInternalState state)
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		if (state.bufferPos + 10 <= state.bufferSize)
		{
			switch ((int)buffer.get_Item(state.bufferPos))
			{
			case 0:
				state.bufferPos++;
				return new Nullable<double>(0.0);
			case 9:
				if (buffer.get_Item(state.bufferPos + 1) == 9)
				{
					state.bufferPos += 2;
					return new Nullable<double>(ParsingPrimitives.ParseDouble(ref buffer, ref state));
				}
				goto default;
			default:
				return ReadDoubleWrapperSlow(ref buffer, ref state);
			}
		}
		return ReadDoubleWrapperSlow(ref buffer, ref state);
	}

	internal static Nullable<double> ReadDoubleWrapperSlow(ref ReadOnlySpan<byte> buffer, ref ParserInternalState state)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		int num = ParsingPrimitives.ParseLength(ref buffer, ref state);
		if (num == 0)
		{
			return new Nullable<double>(0.0);
		}
		int num2 = state.totalBytesRetired + state.bufferPos + num;
		double num3 = 0.0;
		do
		{
			if (ParsingPrimitives.ParseTag(ref buffer, ref state) == 9)
			{
				num3 = ParsingPrimitives.ParseDouble(ref buffer, ref state);
			}
			else
			{
				ParsingPrimitivesMessages.SkipLastField(ref buffer, ref state);
			}
		}
		while (state.totalBytesRetired + state.bufferPos < num2);
		return new Nullable<double>(num3);
	}

	internal static Nullable<bool> ReadBoolWrapper(ref ReadOnlySpan<byte> buffer, ref ParserInternalState state)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		Nullable<ulong> val = ReadUInt64Wrapper(ref buffer, ref state);
		ulong num = 0uL;
		return new Nullable<bool>(!((val.GetValueOrDefault() == num) & val.HasValue));
	}

	internal static Nullable<uint> ReadUInt32Wrapper(ref ReadOnlySpan<byte> buffer, ref ParserInternalState state)
	{
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		if (state.bufferPos + 12 <= state.bufferSize)
		{
			int bufferPos = state.bufferPos;
			int num = buffer.get_Item(state.bufferPos++);
			if (num == 0)
			{
				return new Nullable<uint>(0u);
			}
			if (num >= 128)
			{
				state.bufferPos = bufferPos;
				return ReadUInt32WrapperSlow(ref buffer, ref state);
			}
			int num2 = state.bufferPos + num;
			if (buffer.get_Item(state.bufferPos++) != 8)
			{
				state.bufferPos = bufferPos;
				return ReadUInt32WrapperSlow(ref buffer, ref state);
			}
			uint num3 = ParsingPrimitives.ParseRawVarint32(ref buffer, ref state);
			if (state.bufferPos != num2)
			{
				state.bufferPos = bufferPos;
				return ReadUInt32WrapperSlow(ref buffer, ref state);
			}
			return new Nullable<uint>(num3);
		}
		return ReadUInt32WrapperSlow(ref buffer, ref state);
	}

	internal static Nullable<uint> ReadUInt32WrapperSlow(ref ReadOnlySpan<byte> buffer, ref ParserInternalState state)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		int num = ParsingPrimitives.ParseLength(ref buffer, ref state);
		if (num == 0)
		{
			return new Nullable<uint>(0u);
		}
		int num2 = state.totalBytesRetired + state.bufferPos + num;
		uint num3 = 0u;
		do
		{
			if (ParsingPrimitives.ParseTag(ref buffer, ref state) == 8)
			{
				num3 = ParsingPrimitives.ParseRawVarint32(ref buffer, ref state);
			}
			else
			{
				ParsingPrimitivesMessages.SkipLastField(ref buffer, ref state);
			}
		}
		while (state.totalBytesRetired + state.bufferPos < num2);
		return new Nullable<uint>(num3);
	}

	internal static Nullable<int> ReadInt32Wrapper(ref ReadOnlySpan<byte> buffer, ref ParserInternalState state)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		Nullable<uint> val = ReadUInt32Wrapper(ref buffer, ref state);
		if (!val.HasValue)
		{
			return default;
		}
		return new Nullable<int>((int)val.GetValueOrDefault());
	}

	internal static Nullable<ulong> ReadUInt64Wrapper(ref ReadOnlySpan<byte> buffer, ref ParserInternalState state)
	{
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		if (state.bufferPos + 12 <= state.bufferSize)
		{
			int bufferPos = state.bufferPos;
			int num = buffer.get_Item(state.bufferPos++);
			if (num == 0)
			{
				return new Nullable<ulong>(0uL);
			}
			if (num >= 128)
			{
				state.bufferPos = bufferPos;
				return ReadUInt64WrapperSlow(ref buffer, ref state);
			}
			int num2 = state.bufferPos + num;
			if (buffer.get_Item(state.bufferPos++) != 8)
			{
				state.bufferPos = bufferPos;
				return ReadUInt64WrapperSlow(ref buffer, ref state);
			}
			ulong num3 = ParsingPrimitives.ParseRawVarint64(ref buffer, ref state);
			if (state.bufferPos != num2)
			{
				state.bufferPos = bufferPos;
				return ReadUInt64WrapperSlow(ref buffer, ref state);
			}
			return new Nullable<ulong>(num3);
		}
		return ReadUInt64WrapperSlow(ref buffer, ref state);
	}

	internal static Nullable<ulong> ReadUInt64WrapperSlow(ref ReadOnlySpan<byte> buffer, ref ParserInternalState state)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		int num = ParsingPrimitives.ParseLength(ref buffer, ref state);
		if (num == 0)
		{
			return new Nullable<ulong>(0uL);
		}
		int num2 = state.totalBytesRetired + state.bufferPos + num;
		ulong num3 = 0uL;
		do
		{
			if (ParsingPrimitives.ParseTag(ref buffer, ref state) == 8)
			{
				num3 = ParsingPrimitives.ParseRawVarint64(ref buffer, ref state);
			}
			else
			{
				ParsingPrimitivesMessages.SkipLastField(ref buffer, ref state);
			}
		}
		while (state.totalBytesRetired + state.bufferPos < num2);
		return new Nullable<ulong>(num3);
	}

	internal static Nullable<long> ReadInt64Wrapper(ref ReadOnlySpan<byte> buffer, ref ParserInternalState state)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		Nullable<ulong> val = ReadUInt64Wrapper(ref buffer, ref state);
		if (!val.HasValue)
		{
			return default;
		}
		return new Nullable<long>((long)val.GetValueOrDefault());
	}

	internal static Nullable<float> ReadFloatWrapperLittleEndian(ref ParseContext ctx)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		return ReadFloatWrapperLittleEndian(ref ctx.buffer, ref ctx.state);
	}

	internal static Nullable<float> ReadFloatWrapperSlow(ref ParseContext ctx)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		return ReadFloatWrapperSlow(ref ctx.buffer, ref ctx.state);
	}

	internal static Nullable<double> ReadDoubleWrapperLittleEndian(ref ParseContext ctx)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		return ReadDoubleWrapperLittleEndian(ref ctx.buffer, ref ctx.state);
	}

	internal static Nullable<double> ReadDoubleWrapperSlow(ref ParseContext ctx)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		return ReadDoubleWrapperSlow(ref ctx.buffer, ref ctx.state);
	}

	internal static Nullable<bool> ReadBoolWrapper(ref ParseContext ctx)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		return ReadBoolWrapper(ref ctx.buffer, ref ctx.state);
	}

	internal static Nullable<uint> ReadUInt32Wrapper(ref ParseContext ctx)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		return ReadUInt32Wrapper(ref ctx.buffer, ref ctx.state);
	}

	internal static Nullable<int> ReadInt32Wrapper(ref ParseContext ctx)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		return ReadInt32Wrapper(ref ctx.buffer, ref ctx.state);
	}

	internal static Nullable<ulong> ReadUInt64Wrapper(ref ParseContext ctx)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		return ReadUInt64Wrapper(ref ctx.buffer, ref ctx.state);
	}

	internal static Nullable<ulong> ReadUInt64WrapperSlow(ref ParseContext ctx)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		return ReadUInt64WrapperSlow(ref ctx.buffer, ref ctx.state);
	}

	internal static Nullable<long> ReadInt64Wrapper(ref ParseContext ctx)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		return ReadInt64Wrapper(ref ctx.buffer, ref ctx.state);
	}
}
