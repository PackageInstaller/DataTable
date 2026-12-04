using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_PresentCardRsp : IMessage<SC_PresentCardRsp>, IMessage, IEquatable<SC_PresentCardRsp>, IDeepCloneable<SC_PresentCardRsp>
{
	private static readonly MessageParser<SC_PresentCardRsp> _parser = new MessageParser<SC_PresentCardRsp>(() => new SC_PresentCardRsp());

	private UnknownFieldSet _unknownFields;

	public const int ErrCodeFieldNumber = 1;

	private int errCode_;

	public const int ToUidFieldNumber = 2;

	private uint toUid_;

	public const int CardItemIdFieldNumber = 3;

	private int cardItemId_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_PresentCardRsp> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ActivityOpenServerCelebrationReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ErrCode
	{
		get
		{
			return errCode_;
		}
		set
		{
			errCode_ = value;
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
	public SC_PresentCardRsp()
	{
	}

	[DebuggerNonUserCode]
	public SC_PresentCardRsp(SC_PresentCardRsp other)
		: this()
	{
		errCode_ = other.errCode_;
		toUid_ = other.toUid_;
		cardItemId_ = other.cardItemId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_PresentCardRsp Clone()
	{
		return new SC_PresentCardRsp(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_PresentCardRsp);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_PresentCardRsp other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ErrCode != other.ErrCode)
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
		if (ErrCode != 0)
		{
			num ^= ErrCode.GetHashCode();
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
		if (ErrCode != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(ErrCode);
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
		if (ErrCode != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ErrCode);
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
	public void MergeFrom(SC_PresentCardRsp other)
	{
		if (other != null)
		{
			if (other.ErrCode != 0)
			{
				ErrCode = other.ErrCode;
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
				ErrCode = input.ReadInt32();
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
