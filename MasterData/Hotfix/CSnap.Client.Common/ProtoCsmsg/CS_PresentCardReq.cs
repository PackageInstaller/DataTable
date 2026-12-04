using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class CS_PresentCardReq : IMessage<CS_PresentCardReq>, IMessage, IEquatable<CS_PresentCardReq>, IDeepCloneable<CS_PresentCardReq>
{
	private static readonly MessageParser<CS_PresentCardReq> _parser = new MessageParser<CS_PresentCardReq>(() => new CS_PresentCardReq());

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int id_;

	public const int ToUidFieldNumber = 2;

	private uint toUid_;

	public const int CardItemIdFieldNumber = 3;

	private int cardItemId_;

	[DebuggerNonUserCode]
	public static MessageParser<CS_PresentCardReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ActivityOpenServerCelebrationReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public CS_PresentCardReq()
	{
	}

	[DebuggerNonUserCode]
	public CS_PresentCardReq(CS_PresentCardReq other)
		: this()
	{
		id_ = other.id_;
		toUid_ = other.toUid_;
		cardItemId_ = other.cardItemId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_PresentCardReq Clone()
	{
		return new CS_PresentCardReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_PresentCardReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_PresentCardReq other)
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
		if (ToUid != other.ToUid)
		{
			return false;
		}
		if (CardItemId != other.CardItemId)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (ToUid != 0)
		{
			num ^= ToUid.GetHashCode();
		}
		if (CardItemId != 0)
		{
			num ^= CardItemId.GetHashCode();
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
		if (Id != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(Id);
		}
		if (ToUid != 0)
		{
			output.WriteRawTag(16);
			output.WriteUInt32(ToUid);
		}
		if (CardItemId != 0)
		{
			output.WriteRawTag(24);
			output.WriteInt32(CardItemId);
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
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (ToUid != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ToUid);
		}
		if (CardItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CardItemId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CS_PresentCardReq other)
	{
		if (other != null)
		{
			if (other.Id != 0)
			{
				Id = other.Id;
			}
			if (other.ToUid != 0)
			{
				ToUid = other.ToUid;
			}
			if (other.CardItemId != 0)
			{
				CardItemId = other.CardItemId;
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
				Id = input.ReadInt32();
				break;
			case 16u:
				ToUid = input.ReadUInt32();
				break;
			case 24u:
				CardItemId = input.ReadInt32();
				break;
			}
		}
	}
}
