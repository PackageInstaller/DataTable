using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Security;
using Google.Protobuf.Collections;

namespace Google.Protobuf;

public static class FieldCodec : Object
{
	private static class WrapperCodecs : Object
	{
		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass3_0<T> : Object where T : struct, ValueType
		{
			public FieldCodec<T> nestedCoded;

			public _003C_003Ec__DisplayClass3_0()
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0x78*/;
			}

			internal Nullable<T> _003CGetReader_003Eb__0(ref ParseContext ctx)
			{
				//IL_000c: Unknown result type (might be due to invalid IL or missing references)
				return new Nullable<T>(Read(ref ctx, nestedCoded));
			}
		}

		private static readonly Dictionary<Type, object> Codecs;

		private static readonly Dictionary<Type, object> Readers;

		internal static FieldCodec<T> GetCodec<T>()
		{
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			object obj = default;
			if (!Codecs.TryGetValue(typeof(T), ref obj))
			{
				Type typeFromHandle = typeof(T);
				throw new InvalidOperationException(String.Concat("Invalid type argument requested for wrapper codec: ", (typeFromHandle != null) ? ((Object)typeFromHandle).ToString() : null));
			}
			return (FieldCodec<T>)obj;
		}

		internal static ValueReader<Nullable<T>> GetReader<T>() where T : struct, ValueType
		{
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			object obj = default;
			if (!Readers.TryGetValue(typeof(T), ref obj))
			{
				Type typeFromHandle = typeof(T);
				throw new InvalidOperationException(String.Concat("Invalid type argument requested for wrapper reader: ", (typeFromHandle != null) ? ((Object)typeFromHandle).ToString() : null));
			}
			if (obj == null)
			{
				return new _003C_003Ec__DisplayClass3_0<T>
				{
					nestedCoded = GetCodec<T>()
				}._003CGetReader_003Eb__0;
			}
			return (ValueReader<Nullable<T>>)obj;
		}

		[SecuritySafeCritical]
		internal static T Read<T>(ref ParseContext ctx, FieldCodec<T> codec)
		{
			int byteLimit = ctx.ReadLength();
			int oldLimit = SegmentedBufferHelper.PushLimit(ref ctx.state, byteLimit);
			T result = codec.DefaultValue;
			uint num;
			while ((num = ctx.ReadTag()) != 0)
			{
				if (num == codec.Tag)
				{
					result = codec.Read(ref ctx);
				}
				else
				{
					ParsingPrimitivesMessages.SkipLastField(ref ctx.buffer, ref ctx.state);
				}
			}
			ParsingPrimitivesMessages.CheckReadEndOfStreamTag(ref ctx.state);
			SegmentedBufferHelper.PopLimit(ref ctx.state, oldLimit);
			return result;
		}

		internal static void Write<T>(ref WriteContext ctx, T value, FieldCodec<T> codec)
		{
			ctx.WriteLength(codec.CalculateSizeWithTag(value));
			codec.WriteTagAndValue(ref ctx, value);
		}

		internal static int CalculateSize<T>(T value, FieldCodec<T> codec)
		{
			int num = codec.CalculateSizeWithTag(value);
			return CodedOutputStream.ComputeLengthSize(num) + num;
		}

		static WrapperCodecs()
		{
			Dictionary<Type, object> val = new Dictionary<Type, object>();
			val.Add(typeof(Boolean), (object)ForBool(WireFormat.MakeTag(1, WireFormat.WireType.Varint)));
			val.Add(typeof(Int32), (object)ForInt32(WireFormat.MakeTag(1, WireFormat.WireType.Varint)));
			val.Add(typeof(Int64), (object)ForInt64(WireFormat.MakeTag(1, WireFormat.WireType.Varint)));
			val.Add(typeof(UInt32), (object)ForUInt32(WireFormat.MakeTag(1, WireFormat.WireType.Varint)));
			val.Add(typeof(UInt64), (object)ForUInt64(WireFormat.MakeTag(1, WireFormat.WireType.Varint)));
			val.Add(typeof(Single), (object)ForFloat(WireFormat.MakeTag(1, WireFormat.WireType.Fixed32)));
			val.Add(typeof(Double), (object)ForDouble(WireFormat.MakeTag(1, WireFormat.WireType.Fixed64)));
			val.Add(typeof(String), (object)ForString(WireFormat.MakeTag(1, WireFormat.WireType.LengthDelimited)));
			val.Add(typeof(ByteString), (object)ForBytes(WireFormat.MakeTag(1, WireFormat.WireType.LengthDelimited)));
			Codecs = val;
			Dictionary<Type, object> val2 = new Dictionary<Type, object>();
			val2.Add(typeof(Boolean), (object)new ValueReader<Nullable<bool>>(ParsingPrimitivesWrappers.ReadBoolWrapper));
			val2.Add(typeof(Int32), (object)new ValueReader<Nullable<int>>(ParsingPrimitivesWrappers.ReadInt32Wrapper));
			val2.Add(typeof(Int64), (object)new ValueReader<Nullable<long>>(ParsingPrimitivesWrappers.ReadInt64Wrapper));
			val2.Add(typeof(UInt32), (object)new ValueReader<Nullable<uint>>(ParsingPrimitivesWrappers.ReadUInt32Wrapper));
			val2.Add(typeof(UInt64), (object)new ValueReader<Nullable<ulong>>(ParsingPrimitivesWrappers.ReadUInt64Wrapper));
			val2.Add(typeof(Single), (object)(BitConverter.IsLittleEndian ? new ValueReader<Nullable<float>>(ParsingPrimitivesWrappers.ReadFloatWrapperLittleEndian) : new ValueReader<Nullable<float>>(ParsingPrimitivesWrappers.ReadFloatWrapperSlow)));
			val2.Add(typeof(Double), (object)(BitConverter.IsLittleEndian ? new ValueReader<Nullable<double>>(ParsingPrimitivesWrappers.ReadDoubleWrapperLittleEndian) : new ValueReader<Nullable<double>>(ParsingPrimitivesWrappers.ReadDoubleWrapperSlow)));
			val2.Add(typeof(String), (object)null);
			val2.Add(typeof(ByteString), (object)null);
			Readers = val2;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass31_0<T> : Object
	{
		public Func<int, T> fromInt32;

		public Func<T, int> toInt32;

		public _003C_003Ec__DisplayClass31_0()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0x78*/;
		}

		internal T _003CForEnum_003Eb__0(ref ParseContext ctx)
		{
			//IL_0012: Expected VT, but got I4
			return (T)((Func<int, int>)(object)fromInt32).Invoke(ctx.ReadEnum());
		}

		internal void _003CForEnum_003Eb__1(ref WriteContext output, T value)
		{
			output.WriteEnum(toInt32.Invoke(value));
		}

		internal int _003CForEnum_003Eb__2(T value)
		{
			return CodedOutputStream.ComputeEnumSize(toInt32.Invoke(value));
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass32_0<T> : Object where T : class, IMessage<T>
	{
		public MessageParser<T> parser;

		public _003C_003Ec__DisplayClass32_0()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0x78*/;
		}

		internal T _003CForMessage_003Eb__0(ref ParseContext ctx)
		{
			T val = parser.CreateTemplate();
			ctx.ReadMessage(val);
			return val;
		}

		internal void _003CForMessage_003Eb__2(ref ParseContext ctx, ref T v)
		{
			if (v == null)
			{
				v = parser.CreateTemplate();
			}
			ctx.ReadMessage(v);
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass33_0<T> : Object where T : class, IMessage<T>
	{
		public MessageParser<T> parser;

		public _003C_003Ec__DisplayClass33_0()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0x78*/;
		}

		internal T _003CForGroup_003Eb__0(ref ParseContext ctx)
		{
			T val = parser.CreateTemplate();
			ctx.ReadGroup(val);
			return val;
		}

		internal void _003CForGroup_003Eb__2(ref ParseContext ctx, ref T v)
		{
			if (v == null)
			{
				v = parser.CreateTemplate();
			}
			ctx.ReadGroup(v);
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass34_0<T> : Object where T : class
	{
		public FieldCodec<T> nestedCodec;

		public _003C_003Ec__DisplayClass34_0()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0x78*/;
		}

		internal T _003CForClassWrapper_003Eb__0(ref ParseContext ctx)
		{
			return WrapperCodecs.Read(ref ctx, nestedCodec);
		}

		internal void _003CForClassWrapper_003Eb__1(ref WriteContext output, T value)
		{
			WrapperCodecs.Write(ref output, value, nestedCodec);
		}

		internal void _003CForClassWrapper_003Eb__2(ref ParseContext ctx, ref T v)
		{
			v = WrapperCodecs.Read(ref ctx, nestedCodec);
		}

		internal int _003CForClassWrapper_003Eb__4(T value)
		{
			return WrapperCodecs.CalculateSize(value, nestedCodec);
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass35_0<T> : Object where T : struct, ValueType
	{
		public FieldCodec<T> nestedCodec;

		public _003C_003Ec__DisplayClass35_0()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0x78*/;
		}

		internal void _003CForStructWrapper_003Eb__0(ref WriteContext output, Nullable<T> value)
		{
			WrapperCodecs.Write(ref output, value.Value, nestedCodec);
		}

		internal void _003CForStructWrapper_003Eb__1(ref ParseContext ctx, ref Nullable<T> v)
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			v = new Nullable<T>(WrapperCodecs.Read(ref ctx, nestedCodec));
		}

		internal int _003CForStructWrapper_003Eb__3(Nullable<T> value)
		{
			if (value.HasValue)
			{
				return WrapperCodecs.CalculateSize(value.Value, nestedCodec);
			}
			return 0;
		}
	}

	public static FieldCodec<string> ForString(uint tag)
	{
		return ForString(tag, "");
	}

	public static FieldCodec<ByteString> ForBytes(uint tag)
	{
		return ForBytes(tag, ByteString.Empty);
	}

	public static FieldCodec<bool> ForBool(uint tag)
	{
		return ForBool(tag, defaultValue: false);
	}

	public static FieldCodec<int> ForInt32(uint tag)
	{
		return ForInt32(tag, 0);
	}

	public static FieldCodec<int> ForSInt32(uint tag)
	{
		return ForSInt32(tag, 0);
	}

	public static FieldCodec<uint> ForFixed32(uint tag)
	{
		return ForFixed32(tag, 0u);
	}

	public static FieldCodec<int> ForSFixed32(uint tag)
	{
		return ForSFixed32(tag, 0);
	}

	public static FieldCodec<uint> ForUInt32(uint tag)
	{
		return ForUInt32(tag, 0u);
	}

	public static FieldCodec<long> ForInt64(uint tag)
	{
		return ForInt64(tag, 0L);
	}

	public static FieldCodec<long> ForSInt64(uint tag)
	{
		return ForSInt64(tag, 0L);
	}

	public static FieldCodec<ulong> ForFixed64(uint tag)
	{
		return ForFixed64(tag, 0uL);
	}

	public static FieldCodec<long> ForSFixed64(uint tag)
	{
		return ForSFixed64(tag, 0L);
	}

	public static FieldCodec<ulong> ForUInt64(uint tag)
	{
		return ForUInt64(tag, 0uL);
	}

	public static FieldCodec<float> ForFloat(uint tag)
	{
		return ForFloat(tag, 0f);
	}

	public static FieldCodec<double> ForDouble(uint tag)
	{
		return ForDouble(tag, 0.0);
	}

	public static FieldCodec<T> ForEnum<T>(uint tag, Func<T, int> toInt32, Func<int, T> fromInt32)
	{
		return ForEnum<T>(tag, toInt32, fromInt32, default);
	}

	public static FieldCodec<string> ForString(uint tag, string defaultValue)
	{
		return new FieldCodec<string>(delegate(ref ParseContext ctx)
		{
			return ctx.ReadString();
		}, delegate(ref WriteContext ctx, string value)
		{
			ctx.WriteString(value);
		}, CodedOutputStream.ComputeStringSize, tag, defaultValue);
	}

	public static FieldCodec<ByteString> ForBytes(uint tag, ByteString defaultValue)
	{
		return new FieldCodec<ByteString>(delegate(ref ParseContext ctx)
		{
			return ctx.ReadBytes();
		}, delegate(ref WriteContext ctx, ByteString value)
		{
			ctx.WriteBytes(value);
		}, CodedOutputStream.ComputeBytesSize, tag, defaultValue);
	}

	public static FieldCodec<bool> ForBool(uint tag, bool defaultValue)
	{
		return new FieldCodec<bool>(delegate(ref ParseContext ctx)
		{
			return ctx.ReadBool();
		}, delegate(ref WriteContext ctx, bool value)
		{
			ctx.WriteBool(value);
		}, 1, tag, defaultValue);
	}

	public static FieldCodec<int> ForInt32(uint tag, int defaultValue)
	{
		return new FieldCodec<int>(delegate(ref ParseContext ctx)
		{
			return ctx.ReadInt32();
		}, delegate(ref WriteContext output, int value)
		{
			output.WriteInt32(value);
		}, CodedOutputStream.ComputeInt32Size, tag, defaultValue);
	}

	public static FieldCodec<int> ForSInt32(uint tag, int defaultValue)
	{
		return new FieldCodec<int>(delegate(ref ParseContext ctx)
		{
			return ctx.ReadSInt32();
		}, delegate(ref WriteContext output, int value)
		{
			output.WriteSInt32(value);
		}, CodedOutputStream.ComputeSInt32Size, tag, defaultValue);
	}

	public static FieldCodec<uint> ForFixed32(uint tag, uint defaultValue)
	{
		return new FieldCodec<uint>(delegate(ref ParseContext ctx)
		{
			return ctx.ReadFixed32();
		}, delegate(ref WriteContext output, uint value)
		{
			output.WriteFixed32(value);
		}, 4, tag, defaultValue);
	}

	public static FieldCodec<int> ForSFixed32(uint tag, int defaultValue)
	{
		return new FieldCodec<int>(delegate(ref ParseContext ctx)
		{
			return ctx.ReadSFixed32();
		}, delegate(ref WriteContext output, int value)
		{
			output.WriteSFixed32(value);
		}, 4, tag, defaultValue);
	}

	public static FieldCodec<uint> ForUInt32(uint tag, uint defaultValue)
	{
		return new FieldCodec<uint>(delegate(ref ParseContext ctx)
		{
			return ctx.ReadUInt32();
		}, delegate(ref WriteContext output, uint value)
		{
			output.WriteUInt32(value);
		}, CodedOutputStream.ComputeUInt32Size, tag, defaultValue);
	}

	public static FieldCodec<long> ForInt64(uint tag, long defaultValue)
	{
		return new FieldCodec<long>(delegate(ref ParseContext ctx)
		{
			return ctx.ReadInt64();
		}, delegate(ref WriteContext output, long value)
		{
			output.WriteInt64(value);
		}, CodedOutputStream.ComputeInt64Size, tag, defaultValue);
	}

	public static FieldCodec<long> ForSInt64(uint tag, long defaultValue)
	{
		return new FieldCodec<long>(delegate(ref ParseContext ctx)
		{
			return ctx.ReadSInt64();
		}, delegate(ref WriteContext output, long value)
		{
			output.WriteSInt64(value);
		}, CodedOutputStream.ComputeSInt64Size, tag, defaultValue);
	}

	public static FieldCodec<ulong> ForFixed64(uint tag, ulong defaultValue)
	{
		return new FieldCodec<ulong>(delegate(ref ParseContext ctx)
		{
			return ctx.ReadFixed64();
		}, delegate(ref WriteContext output, ulong value)
		{
			output.WriteFixed64(value);
		}, 8, tag, defaultValue);
	}

	public static FieldCodec<long> ForSFixed64(uint tag, long defaultValue)
	{
		return new FieldCodec<long>(delegate(ref ParseContext ctx)
		{
			return ctx.ReadSFixed64();
		}, delegate(ref WriteContext output, long value)
		{
			output.WriteSFixed64(value);
		}, 8, tag, defaultValue);
	}

	public static FieldCodec<ulong> ForUInt64(uint tag, ulong defaultValue)
	{
		return new FieldCodec<ulong>(delegate(ref ParseContext ctx)
		{
			return ctx.ReadUInt64();
		}, delegate(ref WriteContext output, ulong value)
		{
			output.WriteUInt64(value);
		}, CodedOutputStream.ComputeUInt64Size, tag, defaultValue);
	}

	public static FieldCodec<float> ForFloat(uint tag, float defaultValue)
	{
		return new FieldCodec<float>(delegate(ref ParseContext ctx)
		{
			return ctx.ReadFloat();
		}, delegate(ref WriteContext output, float value)
		{
			output.WriteFloat(value);
		}, 4, tag, defaultValue);
	}

	public static FieldCodec<double> ForDouble(uint tag, double defaultValue)
	{
		return new FieldCodec<double>(delegate(ref ParseContext ctx)
		{
			return ctx.ReadDouble();
		}, delegate(ref WriteContext output, double value)
		{
			output.WriteDouble(value);
		}, 8, tag, defaultValue);
	}

	public static FieldCodec<T> ForEnum<T>(uint tag, Func<T, int> toInt32, Func<int, T> fromInt32, T defaultValue)
	{
		_003C_003Ec__DisplayClass31_0<T> CS_0024_003C_003E8__locals5 = new _003C_003Ec__DisplayClass31_0<T>();
		CS_0024_003C_003E8__locals5.fromInt32 = fromInt32;
		CS_0024_003C_003E8__locals5.toInt32 = toInt32;
		return new FieldCodec<T>(delegate(ref ParseContext ctx)
		{
			return CS_0024_003C_003E8__locals5.fromInt32.Invoke(ctx.ReadEnum());
		}, delegate(ref WriteContext output, T value)
		{
			output.WriteEnum(CS_0024_003C_003E8__locals5.toInt32.Invoke(value));
		}, (T value) => CodedOutputStream.ComputeEnumSize(CS_0024_003C_003E8__locals5.toInt32.Invoke(value)), tag, defaultValue);
	}

	public static FieldCodec<T> ForMessage<T>(uint tag, MessageParser<T> parser) where T : class, IMessage<T>
	{
		_003C_003Ec__DisplayClass32_0<T> CS_0024_003C_003E8__locals3 = new _003C_003Ec__DisplayClass32_0<T>();
		CS_0024_003C_003E8__locals3.parser = parser;
		return new FieldCodec<T>(delegate(ref ParseContext ctx)
		{
			T val = CS_0024_003C_003E8__locals3.parser.CreateTemplate();
			ctx.ReadMessage(val);
			return val;
		}, delegate(ref WriteContext output, T value)
		{
			output.WriteMessage(value);
		}, delegate(ref ParseContext ctx, ref T v)
		{
			if (v == null)
			{
				v = CS_0024_003C_003E8__locals3.parser.CreateTemplate();
			}
			ctx.ReadMessage(v);
		}, delegate(ref T v, T v2)
		{
			if (v2 == null)
			{
				return false;
			}
			if (v == null)
			{
				v = v2.Clone();
			}
			else
			{
				v.MergeFrom(v2);
			}
			return true;
		}, (T message) => CodedOutputStream.ComputeMessageSize(message), tag);
	}

	public static FieldCodec<T> ForGroup<T>(uint startTag, uint endTag, MessageParser<T> parser) where T : class, IMessage<T>
	{
		_003C_003Ec__DisplayClass33_0<T> CS_0024_003C_003E8__locals3 = new _003C_003Ec__DisplayClass33_0<T>();
		CS_0024_003C_003E8__locals3.parser = parser;
		return new FieldCodec<T>(delegate(ref ParseContext ctx)
		{
			T val = CS_0024_003C_003E8__locals3.parser.CreateTemplate();
			ctx.ReadGroup(val);
			return val;
		}, delegate(ref WriteContext output, T value)
		{
			output.WriteGroup(value);
		}, delegate(ref ParseContext ctx, ref T v)
		{
			if (v == null)
			{
				v = CS_0024_003C_003E8__locals3.parser.CreateTemplate();
			}
			ctx.ReadGroup(v);
		}, delegate(ref T v, T v2)
		{
			if (v2 == null)
			{
				return v == null;
			}
			if (v == null)
			{
				v = v2.Clone();
			}
			else
			{
				v.MergeFrom(v2);
			}
			return true;
		}, (T message) => CodedOutputStream.ComputeGroupSize(message), startTag, endTag);
	}

	public static FieldCodec<T> ForClassWrapper<T>(uint tag) where T : class
	{
		_003C_003Ec__DisplayClass34_0<T> CS_0024_003C_003E8__locals5 = new _003C_003Ec__DisplayClass34_0<T>();
		CS_0024_003C_003E8__locals5.nestedCodec = WrapperCodecs.GetCodec<T>();
		return new FieldCodec<T>(delegate(ref ParseContext ctx)
		{
			return WrapperCodecs.Read(ref ctx, CS_0024_003C_003E8__locals5.nestedCodec);
		}, delegate(ref WriteContext output, T value)
		{
			WrapperCodecs.Write(ref output, value, CS_0024_003C_003E8__locals5.nestedCodec);
		}, delegate(ref ParseContext ctx, ref T v)
		{
			v = WrapperCodecs.Read(ref ctx, CS_0024_003C_003E8__locals5.nestedCodec);
		}, delegate(ref T v, T v2)
		{
			v = v2;
			return v == null;
		}, (T value) => WrapperCodecs.CalculateSize(value, CS_0024_003C_003E8__locals5.nestedCodec), tag, 0u, null);
	}

	public static FieldCodec<Nullable<T>> ForStructWrapper<T>(uint tag) where T : struct, ValueType
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass35_0<T> CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass35_0<T>();
		CS_0024_003C_003E8__locals4.nestedCodec = WrapperCodecs.GetCodec<T>();
		return new FieldCodec<Nullable<T>>(WrapperCodecs.GetReader<T>(), delegate(ref WriteContext output, Nullable<T> value)
		{
			WrapperCodecs.Write(ref output, value.Value, CS_0024_003C_003E8__locals4.nestedCodec);
		}, delegate(ref ParseContext ctx, ref Nullable<T> v)
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			v = new Nullable<T>(WrapperCodecs.Read(ref ctx, CS_0024_003C_003E8__locals4.nestedCodec));
		}, delegate(ref Nullable<T> v, Nullable<T> v2)
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			if (v2.HasValue)
			{
				v = v2;
			}
			return v.HasValue;
		}, (Nullable<T> value) => value.HasValue ? WrapperCodecs.CalculateSize(value.Value, CS_0024_003C_003E8__locals4.nestedCodec) : 0, tag, 0u, default);
	}
}
public sealed class FieldCodec<T> : Object
{
	internal delegate void InputMerger(ref ParseContext ctx, ref T value);

	internal delegate bool ValuesMerger(ref T value, T other);

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass38_0 : Object
	{
		public int fixedSize;

		public _003C_003Ec__DisplayClass38_0()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0x78*/;
		}

		internal int _003C_002Ector_003Eb__0(T _)
		{
			return fixedSize;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass39_0 : Object
	{
		public ValueReader<T> reader;

		public _003C_003Ec__DisplayClass39_0()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0x78*/;
		}

		internal void _003C_002Ector_003Eb__0(ref ParseContext ctx, ref T v)
		{
			v = reader(ref ctx);
		}
	}

	private static readonly EqualityComparer<T> EqualityComparer;

	private static readonly T DefaultDefault;

	private static readonly bool TypeSupportsPacking;

	private readonly int tagSize;

	internal bool PackedRepeatedField { get; }

	internal ValueWriter<T> ValueWriter { get; }

	internal Func<T, int> ValueSizeCalculator { get; }

	internal ValueReader<T> ValueReader { get; }

	internal InputMerger ValueMerger { get; }

	internal ValuesMerger FieldMerger { get; }

	internal int FixedSize { get; }

	internal uint Tag { get; }

	internal uint EndTag { get; }

	internal T DefaultValue { get; }

	static FieldCodec()
	{
		EqualityComparer = ProtobufEqualityComparers.GetEqualityComparer<T>();
		TypeSupportsPacking = default(T) != null;
		if (typeof(T) == typeof(String))
		{
			DefaultDefault = (T)(object)"";
		}
		else if (typeof(T) == typeof(ByteString))
		{
			DefaultDefault = (T)(object)ByteString.Empty;
		}
	}

	internal static bool IsPackedRepeatedField(uint tag)
	{
		if (TypeSupportsPacking)
		{
			return WireFormat.GetTagWireType(tag) == WireFormat.WireType.LengthDelimited;
		}
		return false;
	}

	internal FieldCodec(ValueReader<T> reader, ValueWriter<T> writer, int fixedSize, uint tag, T defaultValue)
	{
		_003C_003Ec__DisplayClass38_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass38_0
		{
			fixedSize = fixedSize
		};
		this._002Ector(reader, writer, (Func<T, int>)((T _) => CS_0024_003C_003E8__locals2.fixedSize), tag, defaultValue);
		FixedSize = CS_0024_003C_003E8__locals2.fixedSize;
	}

	internal FieldCodec(ValueReader<T> reader, ValueWriter<T> writer, Func<T, int> sizeCalculator, uint tag, T defaultValue)
	{
		_003C_003Ec__DisplayClass39_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass39_0
		{
			reader = reader
		};
		this._002Ector(CS_0024_003C_003E8__locals2.reader, writer, (InputMerger)delegate(ref ParseContext ctx, ref T v)
		{
			v = CS_0024_003C_003E8__locals2.reader(ref ctx);
		}, (ValuesMerger)delegate(ref T v, T v2)
		{
			v = v2;
			return true;
		}, sizeCalculator, tag, 0u, defaultValue);
	}

	internal FieldCodec(ValueReader<T> reader, ValueWriter<T> writer, InputMerger inputMerger, ValuesMerger valuesMerger, Func<T, int> sizeCalculator, uint tag, uint endTag = 0u)
		: this(reader, writer, inputMerger, valuesMerger, sizeCalculator, tag, endTag, DefaultDefault)
	{
	}

	internal FieldCodec(ValueReader<T> reader, ValueWriter<T> writer, InputMerger inputMerger, ValuesMerger valuesMerger, Func<T, int> sizeCalculator, uint tag, uint endTag, T defaultValue)
	{
		ValueReader = reader;
		ValueWriter = writer;
		ValueMerger = inputMerger;
		FieldMerger = valuesMerger;
		ValueSizeCalculator = sizeCalculator;
		FixedSize = 0;
		Tag = tag;
		EndTag = endTag;
		DefaultValue = defaultValue;
		tagSize = CodedOutputStream.ComputeRawVarint32Size(tag);
		if (endTag != 0)
		{
			tagSize += CodedOutputStream.ComputeRawVarint32Size(endTag);
		}
		PackedRepeatedField = IsPackedRepeatedField(tag);
	}

	public void WriteTagAndValue(CodedOutputStream output, T value)
	{
		WriteContext.Initialize(output, out var ctx);
		try
		{
			WriteTagAndValue(ref ctx, value);
		}
		finally
		{
			ctx.CopyStateTo(output);
		}
	}

	public void WriteTagAndValue(ref WriteContext ctx, T value)
	{
		if (!IsDefault(value))
		{
			ctx.WriteTag(Tag);
			ValueWriter(ref ctx, value);
			if (EndTag != 0)
			{
				ctx.WriteTag(EndTag);
			}
		}
	}

	public T Read(CodedInputStream input)
	{
		ParseContext.Initialize(input, out var ctx);
		try
		{
			return ValueReader(ref ctx);
		}
		finally
		{
			ctx.CopyStateTo(input);
		}
	}

	public T Read(ref ParseContext ctx)
	{
		return ValueReader(ref ctx);
	}

	public int CalculateSizeWithTag(T value)
	{
		if (!IsDefault(value))
		{
			return ValueSizeCalculator.Invoke(value) + tagSize;
		}
		return 0;
	}

	internal int CalculateUnconditionalSizeWithTag(T value)
	{
		return ValueSizeCalculator.Invoke(value) + tagSize;
	}

	private bool IsDefault(T value)
	{
		return EqualityComparer.Equals(value, DefaultValue);
	}
}
