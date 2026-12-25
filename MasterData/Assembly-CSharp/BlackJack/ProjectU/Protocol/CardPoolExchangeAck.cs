using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class CardPoolExchangeAck : IMessage<CardPoolExchangeAck>, IMessage, IEquatable<CardPoolExchangeAck>, IDeepCloneable<CardPoolExchangeAck>
{
	private static readonly MessageParser<CardPoolExchangeAck> _parser = new MessageParser<CardPoolExchangeAck>(() => new CardPoolExchangeAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int IsNewFieldNumber = 2;

	private bool IsNew_;

	public const int ExchangeIdFieldNumber = 3;

	private int ExchangeId_;

	public const int FromExchangeIdFieldNumber = 4;

	private int FromExchangeId_;

	public const int ToExchangeIdFieldNumber = 5;

	private int ToExchangeId_;

	public const int OutputItemsFieldNumber = 6;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_OutputItems_codec = FieldCodec.ForMessage(50u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> OutputItems_ = new RepeatedField<ProBagItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<CardPoolExchangeAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SelectCardReflection.Descriptor.MessageTypes.get_Item(11);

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
	public RepeatedField<ProBagItemInfo> OutputItems => OutputItems_;

	[DebuggerNonUserCode]
	public CardPoolExchangeAck()
	{
	}

	[DebuggerNonUserCode]
	public CardPoolExchangeAck(CardPoolExchangeAck p1)
		: this()
	{
		Result_ = p1.Result_;
		IsNew_ = p1.IsNew_;
		ExchangeId_ = p1.ExchangeId_;
		FromExchangeId_ = p1.FromExchangeId_;
		ToExchangeId_ = p1.ToExchangeId_;
		OutputItems_ = p1.OutputItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CardPoolExchangeAck Clone()
	{
		return new CardPoolExchangeAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as CardPoolExchangeAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(CardPoolExchangeAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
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
		if (!OutputItems_.Equals(p1.OutputItems_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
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
		num ^= OutputItems_.GetHashCode();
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
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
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
		OutputItems_.WriteTo(p1, _repeated_OutputItems_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
		num += OutputItems_.CalculateSize(_repeated_OutputItems_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CardPoolExchangeAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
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
			OutputItems_.Add(p1.OutputItems_);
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
			case 8u:
				Result = p1.ReadInt32();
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
			case 50u:
				OutputItems_.AddEntriesFrom(p1, _repeated_OutputItems_codec);
				break;
			}
		}
	}
}
