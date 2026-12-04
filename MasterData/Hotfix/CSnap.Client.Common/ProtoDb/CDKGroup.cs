using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public sealed class CDKGroup : IMessage<CDKGroup>, IMessage, IEquatable<CDKGroup>, IDeepCloneable<CDKGroup>
{
	private static readonly MessageParser<CDKGroup> _parser = new MessageParser<CDKGroup>(() => new CDKGroup());

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private ulong id_;

	public const int OperatorFieldNumber = 2;

	private string operator_ = "";

	public const int PrefixFieldNumber = 3;

	private string prefix_ = "";

	public const int TimestampFieldNumber = 4;

	private long timestamp_;

	public const int KtypeFieldNumber = 5;

	private int ktype_;

	public const int CountFieldNumber = 6;

	private int count_;

	public const int ExpireFieldNumber = 7;

	private long expire_;

	public const int ItemsFieldNumber = 8;

	private static readonly MapField<int, long>.Codec _map_items_codec = new MapField<int, long>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt64(16u), 66u);

	private readonly MapField<int, long> items_ = new MapField<int, long>();

	public const int NameFieldNumber = 9;

	private string name_ = "";

	public const int KeysFieldNumber = 10;

	private static readonly FieldCodec<CDKData> _repeated_keys_codec = FieldCodec.ForMessage(82u, CDKData.Parser);

	private readonly RepeatedField<CDKData> keys_ = new RepeatedField<CDKData>();

	public const int StartTimeFieldNumber = 11;

	private long startTime_;

	[DebuggerNonUserCode]
	public static MessageParser<CDKGroup> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CdkReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ulong Id
	{
		get
		{
			return id_;
		}
		set
		{
			id_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string Operator
	{
		get
		{
			return operator_;
		}
		set
		{
			operator_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string Prefix
	{
		get
		{
			return prefix_;
		}
		set
		{
			prefix_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public long Timestamp
	{
		get
		{
			return timestamp_;
		}
		set
		{
			timestamp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Ktype
	{
		get
		{
			return ktype_;
		}
		set
		{
			ktype_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Count
	{
		get
		{
			return count_;
		}
		set
		{
			count_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long Expire
	{
		get
		{
			return expire_;
		}
		set
		{
			expire_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<int, long> Items => items_;

	[DebuggerNonUserCode]
	public string Name
	{
		get
		{
			return name_;
		}
		set
		{
			name_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<CDKData> Keys => keys_;

	[DebuggerNonUserCode]
	public long StartTime
	{
		get
		{
			return startTime_;
		}
		set
		{
			startTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CDKGroup()
	{
	}

	[DebuggerNonUserCode]
	public CDKGroup(CDKGroup other)
		: this()
	{
		id_ = other.id_;
		operator_ = other.operator_;
		prefix_ = other.prefix_;
		timestamp_ = other.timestamp_;
		ktype_ = other.ktype_;
		count_ = other.count_;
		expire_ = other.expire_;
		items_ = other.items_.Clone();
		name_ = other.name_;
		keys_ = other.keys_.Clone();
		startTime_ = other.startTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CDKGroup Clone()
	{
		return new CDKGroup(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CDKGroup);
	}

	[DebuggerNonUserCode]
	public bool Equals(CDKGroup other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Id != other.Id)
		{
			return false;
		}
		if (Operator != other.Operator)
		{
			return false;
		}
		if (Prefix != other.Prefix)
		{
			return false;
		}
		if (Timestamp != other.Timestamp)
		{
			return false;
		}
		if (Ktype != other.Ktype)
		{
			return false;
		}
		if (Count != other.Count)
		{
			return false;
		}
		if (Expire != other.Expire)
		{
			return false;
		}
		if (!Items.Equals(other.Items))
		{
			return false;
		}
		if (Name != other.Name)
		{
			return false;
		}
		if (!keys_.Equals(other.keys_))
		{
			return false;
		}
		if (StartTime != other.StartTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Id != 0L)
		{
			num ^= Id.GetHashCode();
		}
		if (Operator.Length != 0)
		{
			num ^= Operator.GetHashCode();
		}
		if (Prefix.Length != 0)
		{
			num ^= Prefix.GetHashCode();
		}
		if (Timestamp != 0L)
		{
			num ^= Timestamp.GetHashCode();
		}
		if (Ktype != 0)
		{
			num ^= Ktype.GetHashCode();
		}
		if (Count != 0)
		{
			num ^= Count.GetHashCode();
		}
		if (Expire != 0L)
		{
			num ^= Expire.GetHashCode();
		}
		num ^= Items.GetHashCode();
		if (Name.Length != 0)
		{
			num ^= Name.GetHashCode();
		}
		num ^= keys_.GetHashCode();
		if (StartTime != 0L)
		{
			num ^= StartTime.GetHashCode();
		}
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
		if (Id != 0L)
		{
			output.WriteRawTag(8);
			output.WriteUInt64(Id);
		}
		if (Operator.Length != 0)
		{
			output.WriteRawTag(18);
			output.WriteString(Operator);
		}
		if (Prefix.Length != 0)
		{
			output.WriteRawTag(26);
			output.WriteString(Prefix);
		}
		if (Timestamp != 0L)
		{
			output.WriteRawTag(32);
			output.WriteInt64(Timestamp);
		}
		if (Ktype != 0)
		{
			output.WriteRawTag(40);
			output.WriteInt32(Ktype);
		}
		if (Count != 0)
		{
			output.WriteRawTag(48);
			output.WriteInt32(Count);
		}
		if (Expire != 0L)
		{
			output.WriteRawTag(56);
			output.WriteInt64(Expire);
		}
		items_.WriteTo(output, _map_items_codec);
		if (Name.Length != 0)
		{
			output.WriteRawTag(74);
			output.WriteString(Name);
		}
		keys_.WriteTo(output, _repeated_keys_codec);
		if (StartTime != 0L)
		{
			output.WriteRawTag(88);
			output.WriteInt64(StartTime);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Id != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(Id);
		}
		if (Operator.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Operator);
		}
		if (Prefix.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Prefix);
		}
		if (Timestamp != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(Timestamp);
		}
		if (Ktype != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Ktype);
		}
		if (Count != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Count);
		}
		if (Expire != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(Expire);
		}
		num += items_.CalculateSize(_map_items_codec);
		if (Name.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Name);
		}
		num += keys_.CalculateSize(_repeated_keys_codec);
		if (StartTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(StartTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CDKGroup other)
	{
		if (other != null)
		{
			if (other.Id != 0L)
			{
				Id = other.Id;
			}
			if (other.Operator.Length != 0)
			{
				Operator = other.Operator;
			}
			if (other.Prefix.Length != 0)
			{
				Prefix = other.Prefix;
			}
			if (other.Timestamp != 0L)
			{
				Timestamp = other.Timestamp;
			}
			if (other.Ktype != 0)
			{
				Ktype = other.Ktype;
			}
			if (other.Count != 0)
			{
				Count = other.Count;
			}
			if (other.Expire != 0L)
			{
				Expire = other.Expire;
			}
			items_.Add(other.items_);
			if (other.Name.Length != 0)
			{
				Name = other.Name;
			}
			keys_.Add(other.keys_);
			if (other.StartTime != 0L)
			{
				StartTime = other.StartTime;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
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
				Id = input.ReadUInt64();
				break;
			case 18u:
				Operator = input.ReadString();
				break;
			case 26u:
				Prefix = input.ReadString();
				break;
			case 32u:
				Timestamp = input.ReadInt64();
				break;
			case 40u:
				Ktype = input.ReadInt32();
				break;
			case 48u:
				Count = input.ReadInt32();
				break;
			case 56u:
				Expire = input.ReadInt64();
				break;
			case 66u:
				items_.AddEntriesFrom(input, _map_items_codec);
				break;
			case 74u:
				Name = input.ReadString();
				break;
			case 82u:
				keys_.AddEntriesFrom(input, _repeated_keys_codec);
				break;
			case 88u:
				StartTime = input.ReadInt64();
				break;
			}
		}
	}
}
