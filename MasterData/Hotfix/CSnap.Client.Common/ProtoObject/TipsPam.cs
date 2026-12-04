using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class TipsPam : IMessage<TipsPam>, IMessage, IEquatable<TipsPam>, IDeepCloneable<TipsPam>
{
	private static readonly MessageParser<TipsPam> _parser = new MessageParser<TipsPam>(() => new TipsPam());

	private UnknownFieldSet _unknownFields;

	public const int TypFieldNumber = 1;

	private int typ_;

	public const int StrFieldNumber = 2;

	private string str_ = "";

	public const int I32FieldNumber = 3;

	private int i32_;

	public const int I64FieldNumber = 4;

	private long i64_;

	public const int PosFieldNumber = 5;

	private Vector3 pos_;

	public const int ItemsFieldNumber = 6;

	private static readonly MapField<int, long>.Codec _map_items_codec = new MapField<int, long>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt64(16u), 50u);

	private readonly MapField<int, long> items_ = new MapField<int, long>();

	[DebuggerNonUserCode]
	public static MessageParser<TipsPam> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Typ
	{
		get
		{
			return typ_;
		}
		set
		{
			typ_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string Str
	{
		get
		{
			return str_;
		}
		set
		{
			str_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int I32
	{
		get
		{
			return i32_;
		}
		set
		{
			i32_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long I64
	{
		get
		{
			return i64_;
		}
		set
		{
			i64_ = value;
		}
	}

	[DebuggerNonUserCode]
	public Vector3 Pos
	{
		get
		{
			return pos_;
		}
		set
		{
			pos_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<int, long> Items => items_;

	[DebuggerNonUserCode]
	public TipsPam()
	{
	}

	[DebuggerNonUserCode]
	public TipsPam(TipsPam other)
		: this()
	{
		typ_ = other.typ_;
		str_ = other.str_;
		i32_ = other.i32_;
		i64_ = other.i64_;
		pos_ = ((other.pos_ != null) ? other.pos_.Clone() : null);
		items_ = other.items_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public TipsPam Clone()
	{
		return new TipsPam(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as TipsPam);
	}

	[DebuggerNonUserCode]
	public bool Equals(TipsPam other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Typ != other.Typ)
		{
			return false;
		}
		if (Str != other.Str)
		{
			return false;
		}
		if (I32 != other.I32)
		{
			return false;
		}
		if (I64 != other.I64)
		{
			return false;
		}
		if (!object.Equals(Pos, other.Pos))
		{
			return false;
		}
		if (!Items.Equals(other.Items))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Typ != 0)
		{
			num ^= Typ.GetHashCode();
		}
		if (Str.Length != 0)
		{
			num ^= Str.GetHashCode();
		}
		if (I32 != 0)
		{
			num ^= I32.GetHashCode();
		}
		if (I64 != 0L)
		{
			num ^= I64.GetHashCode();
		}
		if (pos_ != null)
		{
			num ^= Pos.GetHashCode();
		}
		num ^= Items.GetHashCode();
		if (_unknownFields != null)
		{
			num ^= _unknownFields.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return JsonFormatter.ToDiagnosticString(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream output)
	{
		if (Typ != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(Typ);
		}
		if (Str.Length != 0)
		{
			output.WriteRawTag(18);
			output.WriteString(Str);
		}
		if (I32 != 0)
		{
			output.WriteRawTag(24);
			output.WriteInt32(I32);
		}
		if (I64 != 0L)
		{
			output.WriteRawTag(32);
			output.WriteInt64(I64);
		}
		if (pos_ != null)
		{
			output.WriteRawTag(42);
			output.WriteMessage(Pos);
		}
		items_.WriteTo(output, _map_items_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Typ != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Typ);
		}
		if (Str.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Str);
		}
		if (I32 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(I32);
		}
		if (I64 != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(I64);
		}
		if (pos_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Pos);
		}
		num += items_.CalculateSize(_map_items_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(TipsPam other)
	{
		if (other == null)
		{
			return;
		}
		if (other.Typ != 0)
		{
			Typ = other.Typ;
		}
		if (other.Str.Length != 0)
		{
			Str = other.Str;
		}
		if (other.I32 != 0)
		{
			I32 = other.I32;
		}
		if (other.I64 != 0L)
		{
			I64 = other.I64;
		}
		if (other.pos_ != null)
		{
			if (pos_ == null)
			{
				Pos = new Vector3();
			}
			Pos.MergeFrom(other.Pos);
		}
		items_.Add(other.items_);
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
				break;
			case 8u:
				Typ = input.ReadInt32();
				break;
			case 18u:
				Str = input.ReadString();
				break;
			case 24u:
				I32 = input.ReadInt32();
				break;
			case 32u:
				I64 = input.ReadInt64();
				break;
			case 42u:
				if (pos_ == null)
				{
					Pos = new Vector3();
				}
				input.ReadMessage(Pos);
				break;
			case 50u:
				items_.AddEntriesFrom(input, _map_items_codec);
				break;
			}
		}
	}
}
