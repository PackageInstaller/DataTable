using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Globalization;
using System.Text;
using Google.Protobuf.Reflection;

namespace Google.Protobuf.WellKnownTypes;

public sealed class Duration : Object, IMessage<Duration>, IMessage, IEquatable<Duration>, IDeepCloneable<Duration>, IBufferMessage, ICustomDiagnosticMessage
{
	private static readonly MessageParser<Duration> _parser = new MessageParser<Duration>(() => new Duration());

	private UnknownFieldSet _unknownFields;

	public const int SecondsFieldNumber = 1;

	private long seconds_;

	public const int NanosFieldNumber = 2;

	private int nanos_;

	public const int NanosecondsPerSecond = 1000000000;

	public const int NanosecondsPerTick = 100;

	public const long MaxSeconds = 315576000000L;

	public const long MinSeconds = -315576000000L;

	internal const int MaxNanoseconds = 999999999;

	internal const int MinNanoseconds = -999999999;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<Duration> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => DurationReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long Seconds
	{
		get
		{
			return seconds_;
		}
		set
		{
			seconds_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Nanos
	{
		get
		{
			return nanos_;
		}
		set
		{
			nanos_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Duration()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0x78*/;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Duration(Duration other)
		: this()
	{
		seconds_ = other.seconds_;
		nanos_ = other.nanos_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Duration Clone()
	{
		return new Duration(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as Duration);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(Duration other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Seconds != other.Seconds)
		{
			return false;
		}
		if (Nanos != other.Nanos)
		{
			return false;
		}
		return Object.Equals((object)_unknownFields, (object)other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public unsafe override int GetHashCode()
	{
		int num = 1;
		if (Seconds != 0L)
		{
			int num2 = num;
			long seconds = Seconds;
			num = num2 ^ ((Int64*)(&seconds))->GetHashCode();
		}
		if (Nanos != 0)
		{
			int num3 = num;
			int nanos = Nanos;
			num = num3 ^ ((Int32*)(&nanos))->GetHashCode();
		}
		if (_unknownFields != null)
		{
			num ^= ((Object)_unknownFields).GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return String.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream output)
	{
		output.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext output)
	{
		if (Seconds != 0L)
		{
			output.WriteRawTag(8);
			output.WriteInt64(Seconds);
		}
		if (Nanos != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(Nanos);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(ref output);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (Seconds != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(Seconds);
		}
		if (Nanos != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Nanos);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(Duration other)
	{
		if (other != null)
		{
			if (other.Seconds != 0L)
			{
				Seconds = other.Seconds;
			}
			if (other.Nanos != 0)
			{
				Nanos = other.Nanos;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream input)
	{
		input.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				break;
			case 8u:
				Seconds = input.ReadInt64();
				break;
			case 16u:
				Nanos = input.ReadInt32();
				break;
			}
		}
	}

	internal static bool IsNormalized(long seconds, int nanoseconds)
	{
		if (seconds < -315576000000L || seconds > 315576000000L || nanoseconds < -999999999 || nanoseconds > 999999999)
		{
			return false;
		}
		return Math.Sign(seconds) * Math.Sign(nanoseconds) != -1;
	}

	public TimeSpan ToTimeSpan()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		if (!IsNormalized(Seconds, Nanos))
		{
			throw new InvalidOperationException("Duration was not a valid normalized duration");
		}
		checked
		{
			return TimeSpan.FromTicks(Seconds * 10000000 + unchecked(Nanos / 100));
		}
	}

	public static Duration FromTimeSpan(TimeSpan timeSpan)
	{
		long ticks = timeSpan.Ticks;
		long seconds = ticks / 10000000;
		checked
		{
			int nanos = (int)unchecked(ticks % 10000000) * 100;
			return new Duration
			{
				Seconds = seconds,
				Nanos = nanos
			};
		}
	}

	public static Duration operator -(Duration value)
	{
		ProtoPreconditions.CheckNotNull(value, "value");
		return checked(Normalize(-value.Seconds, -value.Nanos));
	}

	public static Duration operator +(Duration lhs, Duration rhs)
	{
		ProtoPreconditions.CheckNotNull(lhs, "lhs");
		ProtoPreconditions.CheckNotNull(rhs, "rhs");
		return checked(Normalize(lhs.Seconds + rhs.Seconds, lhs.Nanos + rhs.Nanos));
	}

	public static Duration operator -(Duration lhs, Duration rhs)
	{
		ProtoPreconditions.CheckNotNull(lhs, "lhs");
		ProtoPreconditions.CheckNotNull(rhs, "rhs");
		return checked(Normalize(lhs.Seconds - rhs.Seconds, lhs.Nanos - rhs.Nanos));
	}

	internal static Duration Normalize(long seconds, int nanoseconds)
	{
		int num = nanoseconds / 1000000000;
		seconds += num;
		nanoseconds -= num * 1000000000;
		if (seconds < 0 && nanoseconds > 0)
		{
			seconds++;
			nanoseconds -= 1000000000;
		}
		else if (seconds > 0 && nanoseconds < 0)
		{
			seconds--;
			nanoseconds += 1000000000;
		}
		return new Duration
		{
			Seconds = seconds,
			Nanos = nanoseconds
		};
	}

	internal unsafe static string ToJson(long seconds, int nanoseconds, bool diagnosticOnly)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected Obj, but got Unknown
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		if (IsNormalized(seconds, nanoseconds))
		{
			StringBuilder val = new StringBuilder();
			val.Append('"');
			if (seconds == 0L && nanoseconds < 0)
			{
				val.Append('-');
			}
			val.Append(((Int64*)(&seconds))->ToString("d", (IFormatProvider)(object)CultureInfo.InvariantCulture));
			AppendNanoseconds(val, Math.Abs(nanoseconds));
			val.Append("s\"");
			return ((Object)val).ToString();
		}
		if (diagnosticOnly)
		{
			return String.Format((IFormatProvider)(object)CultureInfo.InvariantCulture, "{{ \"@warning\": \"Invalid Duration\", \"seconds\": \"{0}\", \"nanos\": {1} }}", (object)seconds, (object)nanoseconds);
		}
		throw new InvalidOperationException("Non-normalized duration value");
	}

	public string ToDiagnosticString()
	{
		return ToJson(Seconds, Nanos, diagnosticOnly: true);
	}

	internal unsafe static void AppendNanoseconds(StringBuilder builder, int nanos)
	{
		if (nanos != 0)
		{
			builder.Append('.');
			int num;
			if (nanos % 1000000 == 0)
			{
				num = nanos / 1000000;
				builder.Append(((Int32*)(&num))->ToString("d3", (IFormatProvider)(object)CultureInfo.InvariantCulture));
			}
			else if (nanos % 1000 == 0)
			{
				num = nanos / 1000;
				builder.Append(((Int32*)(&num))->ToString("d6", (IFormatProvider)(object)CultureInfo.InvariantCulture));
			}
			else
			{
				builder.Append(((Int32*)(&nanos))->ToString("d9", (IFormatProvider)(object)CultureInfo.InvariantCulture));
			}
		}
	}
}
