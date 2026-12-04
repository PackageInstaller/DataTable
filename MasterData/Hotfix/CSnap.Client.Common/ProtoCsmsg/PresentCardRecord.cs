using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class PresentCardRecord : IMessage<PresentCardRecord>, IMessage, IEquatable<PresentCardRecord>, IDeepCloneable<PresentCardRecord>
{
	private static readonly MessageParser<PresentCardRecord> _parser = new MessageParser<PresentCardRecord>(() => new PresentCardRecord());

	private UnknownFieldSet _unknownFields;

	public const int IndexFieldNumber = 1;

	private int index_;

	public const int IdFieldNumber = 2;

	private int id_;

	public const int CardItemIdFieldNumber = 3;

	private int cardItemId_;

	public const int FromUidFieldNumber = 4;

	private uint fromUid_;

	public const int ToUidFieldNumber = 5;

	private uint toUid_;

	public const int CountFieldNumber = 6;

	private int count_;

	public const int TimeFieldNumber = 7;

	private long time_;

	public const int IsNewFieldNumber = 8;

	private bool isNew_;

	[DebuggerNonUserCode]
	public static MessageParser<PresentCardRecord> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ActivityOpenServerCelebrationReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Index
	{
		get
		{
			return index_;
		}
		set
		{
			index_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Id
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
	public int CardItemId
	{
		get
		{
			return cardItemId_;
		}
		set
		{
			cardItemId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FromUid
	{
		get
		{
			return fromUid_;
		}
		set
		{
			fromUid_ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ToUid
	{
		get
		{
			return toUid_;
		}
		set
		{
			toUid_ = value;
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
	public long Time
	{
		get
		{
			return time_;
		}
		set
		{
			time_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsNew
	{
		get
		{
			return isNew_;
		}
		set
		{
			isNew_ = value;
		}
	}

	[DebuggerNonUserCode]
	public PresentCardRecord()
	{
	}

	[DebuggerNonUserCode]
	public PresentCardRecord(PresentCardRecord other)
		: this()
	{
		index_ = other.index_;
		id_ = other.id_;
		cardItemId_ = other.cardItemId_;
		fromUid_ = other.fromUid_;
		toUid_ = other.toUid_;
		count_ = other.count_;
		time_ = other.time_;
		isNew_ = other.isNew_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public PresentCardRecord Clone()
	{
		return new PresentCardRecord(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as PresentCardRecord);
	}

	[DebuggerNonUserCode]
	public bool Equals(PresentCardRecord other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Index != other.Index)
		{
			return false;
		}
		if (Id != other.Id)
		{
			return false;
		}
		if (CardItemId != other.CardItemId)
		{
			return false;
		}
		if (FromUid != other.FromUid)
		{
			return false;
		}
		if (ToUid != other.ToUid)
		{
			return false;
		}
		if (Count != other.Count)
		{
			return false;
		}
		if (Time != other.Time)
		{
			return false;
		}
		if (IsNew != other.IsNew)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Index != 0)
		{
			num ^= Index.GetHashCode();
		}
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (CardItemId != 0)
		{
			num ^= CardItemId.GetHashCode();
		}
		if (FromUid != 0)
		{
			num ^= FromUid.GetHashCode();
		}
		if (ToUid != 0)
		{
			num ^= ToUid.GetHashCode();
		}
		if (Count != 0)
		{
			num ^= Count.GetHashCode();
		}
		if (Time != 0L)
		{
			num ^= Time.GetHashCode();
		}
		if (IsNew)
		{
			num ^= IsNew.GetHashCode();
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
		if (Index != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(Index);
		}
		if (Id != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(Id);
		}
		if (CardItemId != 0)
		{
			output.WriteRawTag(24);
			output.WriteInt32(CardItemId);
		}
		if (FromUid != 0)
		{
			output.WriteRawTag(32);
			output.WriteUInt32(FromUid);
		}
		if (ToUid != 0)
		{
			output.WriteRawTag(40);
			output.WriteUInt32(ToUid);
		}
		if (Count != 0)
		{
			output.WriteRawTag(48);
			output.WriteInt32(Count);
		}
		if (Time != 0L)
		{
			output.WriteRawTag(56);
			output.WriteInt64(Time);
		}
		if (IsNew)
		{
			output.WriteRawTag(64);
			output.WriteBool(IsNew);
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
		if (Index != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Index);
		}
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (CardItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CardItemId);
		}
		if (FromUid != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FromUid);
		}
		if (ToUid != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ToUid);
		}
		if (Count != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Count);
		}
		if (Time != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(Time);
		}
		if (IsNew)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PresentCardRecord other)
	{
		if (other != null)
		{
			if (other.Index != 0)
			{
				Index = other.Index;
			}
			if (other.Id != 0)
			{
				Id = other.Id;
			}
			if (other.CardItemId != 0)
			{
				CardItemId = other.CardItemId;
			}
			if (other.FromUid != 0)
			{
				FromUid = other.FromUid;
			}
			if (other.ToUid != 0)
			{
				ToUid = other.ToUid;
			}
			if (other.Count != 0)
			{
				Count = other.Count;
			}
			if (other.Time != 0L)
			{
				Time = other.Time;
			}
			if (other.IsNew)
			{
				IsNew = other.IsNew;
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
				Index = input.ReadInt32();
				break;
			case 16u:
				Id = input.ReadInt32();
				break;
			case 24u:
				CardItemId = input.ReadInt32();
				break;
			case 32u:
				FromUid = input.ReadUInt32();
				break;
			case 40u:
				ToUid = input.ReadUInt32();
				break;
			case 48u:
				Count = input.ReadInt32();
				break;
			case 56u:
				Time = input.ReadInt64();
				break;
			case 64u:
				IsNew = input.ReadBool();
				break;
			}
		}
	}
}
