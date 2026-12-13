using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class BusinessCardSelectAck : IMessage<BusinessCardSelectAck>, IMessage, IEquatable<BusinessCardSelectAck>, IDeepCloneable<BusinessCardSelectAck>
{
	private static readonly MessageParser<BusinessCardSelectAck> _parser = new MessageParser<BusinessCardSelectAck>(() => new BusinessCardSelectAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int TargetUserIdFieldNumber = 2;

	private string TargetUserId_ = "";

	public const int BusinessCardFieldNumber = 3;

	private ProBusinessCard BusinessCard_;

	[DebuggerNonUserCode]
	public static MessageParser<BusinessCardSelectAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FriendReflection.Descriptor.MessageTypes.get_Item(23);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string TargetUserId
	{
		get
		{
			return TargetUserId_;
		}
		set
		{
			TargetUserId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ProBusinessCard BusinessCard
	{
		get
		{
			return BusinessCard_;
		}
		set
		{
			BusinessCard_ = value;
		}
	}

	[DebuggerNonUserCode]
	public BusinessCardSelectAck()
	{
	}

	[DebuggerNonUserCode]
	public BusinessCardSelectAck(BusinessCardSelectAck _1)
		: this()
	{
		Result_ = _1.Result_;
		TargetUserId_ = _1.TargetUserId_;
		BusinessCard_ = ((_1.BusinessCard_ != null) ? _1.BusinessCard_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BusinessCardSelectAck Clone()
	{
		return new BusinessCardSelectAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as BusinessCardSelectAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(BusinessCardSelectAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
		}
		if (TargetUserId != _1.TargetUserId)
		{
			return false;
		}
		if (!object.Equals(BusinessCard, _1.BusinessCard))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (TargetUserId.Length != 0)
		{
			num ^= TargetUserId.GetHashCode();
		}
		if (BusinessCard_ != null)
		{
			num ^= BusinessCard.GetHashCode();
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (TargetUserId.Length != 0)
		{
			_1.WriteRawTag(18);
			_1.WriteString(TargetUserId);
		}
		if (BusinessCard_ != null)
		{
			_1.WriteRawTag(26);
			_1.WriteMessage(BusinessCard);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (TargetUserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(TargetUserId);
		}
		if (BusinessCard_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BusinessCard);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BusinessCardSelectAck _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Result != 0)
		{
			Result = _1.Result;
		}
		if (_1.TargetUserId.Length != 0)
		{
			TargetUserId = _1.TargetUserId;
		}
		if (_1.BusinessCard_ != null)
		{
			if (BusinessCard_ == null)
			{
				BusinessCard_ = new ProBusinessCard();
			}
			BusinessCard.MergeFrom(_1.BusinessCard);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				break;
			case 8u:
				Result = _1.ReadInt32();
				break;
			case 18u:
				TargetUserId = _1.ReadString();
				break;
			case 26u:
				if (BusinessCard_ == null)
				{
					BusinessCard_ = new ProBusinessCard();
				}
				_1.ReadMessage(BusinessCard_);
				break;
			}
		}
	}
}
