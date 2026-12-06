using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Globalization;
using System.Text;
using Google.Protobuf.Reflection;

namespace Google.Protobuf.WellKnownTypes;

public sealed class Timestamp : Object, IMessage<Timestamp>, IMessage, IEquatable<Timestamp>, IDeepCloneable<Timestamp>, IBufferMessage, ICustomDiagnosticMessage, IComparable<Timestamp>
{
	private static readonly MessageParser<Timestamp> _parser = new MessageParser<Timestamp>(() => new Timestamp());

	private UnknownFieldSet _unknownFields;

	public const int SecondsFieldNumber = 1;

	private long seconds_;

	public const int NanosFieldNumber = 2;

	private int nanos_;

	private static readonly DateTime UnixEpoch = new DateTime(1970, 1, 1, 0, 0, 0, (DateTimeKind)1);

	private const long BclSecondsAtUnixEpoch = 62135596800L;

	internal const long UnixSecondsAtBclMaxValue = 253402300799L;

	internal const long UnixSecondsAtBclMinValue = -62135596800L;

	internal const int MaxNanos = 999999999;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<Timestamp> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => TimestampReflection.Descriptor.MessageTypes[0];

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
	public Timestamp()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0x78*/;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Timestamp(Timestamp other)
		: this()
	{
		seconds_ = other.seconds_;
		nanos_ = other.nanos_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Timestamp Clone()
	{
		return new Timestamp(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as Timestamp);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(Timestamp other)
	{
		if ((object)other == null)
		{
			return false;
		}
		if ((object)other == this)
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
	public void MergeFrom(Timestamp other)
	{
		if (!(other == null))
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

	private static bool IsNormalized(long seconds, int nanoseconds)
	{
		if (nanoseconds >= 0 && nanoseconds <= 999999999 && seconds >= -62135596800L)
		{
			return seconds <= 253402300799L;
		}
		return false;
	}

	public static Duration operator -(Timestamp lhs, Timestamp rhs)
	{
		ProtoPreconditions.CheckNotNull(lhs, "lhs");
		ProtoPreconditions.CheckNotNull(rhs, "rhs");
		return checked(Duration.Normalize(lhs.Seconds - rhs.Seconds, lhs.Nanos - rhs.Nanos));
	}

	public static Timestamp operator +(Timestamp lhs, Duration rhs)
	{
		ProtoPreconditions.CheckNotNull(lhs, "lhs");
		ProtoPreconditions.CheckNotNull(rhs, "rhs");
		return checked(Normalize(lhs.Seconds + rhs.Seconds, lhs.Nanos + rhs.Nanos));
	}

	public static Timestamp operator -(Timestamp lhs, Duration rhs)
	{
		ProtoPreconditions.CheckNotNull(lhs, "lhs");
		ProtoPreconditions.CheckNotNull(rhs, "rhs");
		return checked(Normalize(lhs.Seconds - rhs.Seconds, lhs.Nanos - rhs.Nanos));
	}

	public DateTime ToDateTime()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		if (!IsNormalized(Seconds, Nanos))
		{
			throw new InvalidOperationException("Timestamp contains invalid values: Seconds={Seconds}; Nanos={Nanos}");
		}
		DateTime val = UnixEpoch;
		val = val.AddSeconds((double)Seconds);
		return val.AddTicks((long)(Nanos / 100));
	}

	public DateTimeOffset ToDateTimeOffset()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		return new DateTimeOffset(ToDateTime(), TimeSpan.Zero);
	}

	public static Timestamp FromDateTime(DateTime dateTime)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if ((int)dateTime.Kind != 1)
		{
			throw new ArgumentException("Conversion from DateTime to Timestamp requires the DateTime kind to be Utc", "dateTime");
		}
		long num = dateTime.Ticks / 10000000;
		int nanos = (int)(dateTime.Ticks % 10000000) * 100;
		return new Timestamp
		{
			Seconds = num - 62135596800L,
			Nanos = nanos
		};
	}

	public static Timestamp FromDateTimeOffset(DateTimeOffset dateTimeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return FromDateTime(dateTimeOffset.UtcDateTime);
	}

	internal static Timestamp Normalize(long seconds, int nanoseconds)
	{
		int num = nanoseconds / 1000000000;
		seconds += num;
		nanoseconds -= num * 1000000000;
		if (nanoseconds < 0)
		{
			nanoseconds += 1000000000;
			seconds--;
		}
		return new Timestamp
		{
			Seconds = seconds,
			Nanos = nanoseconds
		};
	}

	internal static string ToJson(long seconds, int nanoseconds, bool diagnosticOnly)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected Obj, but got Unknown
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		if (IsNormalized(seconds, nanoseconds))
		{
			DateTime unixEpoch = UnixEpoch;
			DateTime val = unixEpoch.AddSeconds((double)seconds);
			StringBuilder val2 = new StringBuilder();
			val2.Append('"');
			val2.Append(val.ToString("yyyy'-'MM'-'dd'T'HH:mm:ss", (IFormatProvider)(object)CultureInfo.InvariantCulture));
			Duration.AppendNanoseconds(val2, nanoseconds);
			val2.Append("Z\"");
			return ((Object)val2).ToString();
		}
		if (diagnosticOnly)
		{
			return String.Format((IFormatProvider)(object)CultureInfo.InvariantCulture, "{{ \"@warning\": \"Invalid Timestamp\", \"seconds\": \"{0}\", \"nanos\": {1} }}", (object)seconds, (object)nanoseconds);
		}
		throw new InvalidOperationException("Non-normalized timestamp value");
	}

	public int CompareTo(Timestamp other)
	{
		if (!(other == null))
		{
			if (Seconds >= other.Seconds)
			{
				if (Seconds <= other.Seconds)
				{
					if (Nanos >= other.Nanos)
					{
						if (Nanos <= other.Nanos)
						{
							return 0;
						}
						return 1;
					}
					return -1;
				}
				return 1;
			}
			return -1;
		}
		return 1;
	}

	public static bool operator <(Timestamp a, Timestamp b)
	{
		return a.CompareTo(b) < 0;
	}

	public static bool operator >(Timestamp a, Timestamp b)
	{
		return a.CompareTo(b) > 0;
	}

	public static bool operator <=(Timestamp a, Timestamp b)
	{
		return a.CompareTo(b) <= 0;
	}

	public static bool operator >=(Timestamp a, Timestamp b)
	{
		return a.CompareTo(b) >= 0;
	}

	public static bool operator ==(Timestamp a, Timestamp b)
	{
		if ((object)a != b)
		{
			if ((object)a != null)
			{
				return a.Equals(b);
			}
			if ((object)b != null)
			{
				return false;
			}
			return true;
		}
		return true;
	}

	public static bool operator !=(Timestamp a, Timestamp b)
	{
		return !(a == b);
	}

	public string ToDiagnosticString()
	{
		return ToJson(Seconds, Nanos, diagnosticOnly: true);
	}

	static Timestamp()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
	}
}
