using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class CardPoolExchangeReq : IMessage<CardPoolExchangeReq>, IMessage, IEquatable<CardPoolExchangeReq>, IDeepCloneable<CardPoolExchangeReq>
{
	private static readonly MessageParser<CardPoolExchangeReq> _parser = new MessageParser<CardPoolExchangeReq>(() => new CardPoolExchangeReq());

	private UnknownFieldSet _unknownFields;

	public const int IsNewFieldNumber = 2;

	private bool IsNew_;

	public const int ExchangeIdFieldNumber = 3;

	private int ExchangeId_;

	public const int FromExchangeIdFieldNumber = 4;

	private int FromExchangeId_;

	public const int ToExchangeIdFieldNumber = 5;

	private int ToExchangeId_;

	[DebuggerNonUserCode]
	public static MessageParser<CardPoolExchangeReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SelectCardReflection.Descriptor.MessageTypes.get_Item(10);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public bool IsNew
	{
		get
		{
			return IsNew_;
		}
		set
		{
			IsNew_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ExchangeId
	{
		get
		{
			return ExchangeId_;
		}
		set
		{
			ExchangeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FromExchangeId
	{
		get
		{
			return FromExchangeId_;
		}
		set
		{
			FromExchangeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ToExchangeId
	{
		get
		{
			return ToExchangeId_;
		}
		set
		{
			ToExchangeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CardPoolExchangeReq()
	{
	}

	[DebuggerNonUserCode]
	public CardPoolExchangeReq(CardPoolExchangeReq _1)
		: this()
	{
		IsNew_ = _1.IsNew_;
		ExchangeId_ = _1.ExchangeId_;
		FromExchangeId_ = _1.FromExchangeId_;
		ToExchangeId_ = _1.ToExchangeId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CardPoolExchangeReq Clone()
	{
		return new CardPoolExchangeReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as CardPoolExchangeReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(CardPoolExchangeReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (IsNew != _1.IsNew)
		{
			return false;
		}
		if (ExchangeId != _1.ExchangeId)
		{
			return false;
		}
		if (FromExchangeId != _1.FromExchangeId)
		{
			return false;
		}
		if (ToExchangeId != _1.ToExchangeId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (IsNew)
		{
			num ^= IsNew.GetHashCode();
		}
		if (ExchangeId != 0)
		{
			num ^= ExchangeId.GetHashCode();
		}
		if (FromExchangeId != 0)
		{
			num ^= FromExchangeId.GetHashCode();
		}
		if (ToExchangeId != 0)
		{
			num ^= ToExchangeId.GetHashCode();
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
		if (IsNew)
		{
			_1.WriteRawTag(16);
			_1.WriteBool(IsNew);
		}
		if (ExchangeId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(ExchangeId);
		}
		if (FromExchangeId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(FromExchangeId);
		}
		if (ToExchangeId != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(ToExchangeId);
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
		if (IsNew)
		{
			num += 2;
		}
		if (ExchangeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ExchangeId);
		}
		if (FromExchangeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FromExchangeId);
		}
		if (ToExchangeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ToExchangeId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CardPoolExchangeReq _1)
	{
		if (_1 != null)
		{
			if (_1.IsNew)
			{
				IsNew = _1.IsNew;
			}
			if (_1.ExchangeId != 0)
			{
				ExchangeId = _1.ExchangeId;
			}
			if (_1.FromExchangeId != 0)
			{
				FromExchangeId = _1.FromExchangeId;
			}
			if (_1.ToExchangeId != 0)
			{
				ToExchangeId = _1.ToExchangeId;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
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
			case 16u:
				IsNew = _1.ReadBool();
				break;
			case 24u:
				ExchangeId = _1.ReadInt32();
				break;
			case 32u:
				FromExchangeId = _1.ReadInt32();
				break;
			case 40u:
				ToExchangeId = _1.ReadInt32();
				break;
			}
		}
	}
}
