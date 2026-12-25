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
	public CardPoolExchangeReq(CardPoolExchangeReq p1)
		: this()
	{
		IsNew_ = p1.IsNew_;
		ExchangeId_ = p1.ExchangeId_;
		FromExchangeId_ = p1.FromExchangeId_;
		ToExchangeId_ = p1.ToExchangeId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CardPoolExchangeReq Clone()
	{
		return new CardPoolExchangeReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as CardPoolExchangeReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(CardPoolExchangeReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (IsNew != p1.IsNew)
		{
			return false;
		}
		if (ExchangeId != p1.ExchangeId)
		{
			return false;
		}
		if (FromExchangeId != p1.FromExchangeId)
		{
			return false;
		}
		if (ToExchangeId != p1.ToExchangeId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (IsNew)
		{
			p1.WriteRawTag(16);
			p1.WriteBool(IsNew);
		}
		if (ExchangeId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(ExchangeId);
		}
		if (FromExchangeId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(FromExchangeId);
		}
		if (ToExchangeId != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(ToExchangeId);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(CardPoolExchangeReq p1)
	{
		if (p1 != null)
		{
			if (p1.IsNew)
			{
				IsNew = p1.IsNew;
			}
			if (p1.ExchangeId != 0)
			{
				ExchangeId = p1.ExchangeId;
			}
			if (p1.FromExchangeId != 0)
			{
				FromExchangeId = p1.FromExchangeId;
			}
			if (p1.ToExchangeId != 0)
			{
				ToExchangeId = p1.ToExchangeId;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				break;
			case 16u:
				IsNew = p1.ReadBool();
				break;
			case 24u:
				ExchangeId = p1.ReadInt32();
				break;
			case 32u:
				FromExchangeId = p1.ReadInt32();
				break;
			case 40u:
				ToExchangeId = p1.ReadInt32();
				break;
			}
		}
	}
}
