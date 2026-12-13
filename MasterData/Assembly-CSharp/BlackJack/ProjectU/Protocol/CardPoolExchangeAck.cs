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
	public CardPoolExchangeAck(CardPoolExchangeAck _1)
		: this()
	{
		Result_ = _1.Result_;
		IsNew_ = _1.IsNew_;
		ExchangeId_ = _1.ExchangeId_;
		FromExchangeId_ = _1.FromExchangeId_;
		ToExchangeId_ = _1.ToExchangeId_;
		OutputItems_ = _1.OutputItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CardPoolExchangeAck Clone()
	{
		return new CardPoolExchangeAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as CardPoolExchangeAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(CardPoolExchangeAck _1)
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
		if (!OutputItems_.Equals(_1.OutputItems_))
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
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
		OutputItems_.WriteTo(_1, _repeated_OutputItems_codec);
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
	public void MergeFrom(CardPoolExchangeAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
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
			OutputItems_.Add(_1.OutputItems_);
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
			case 8u:
				Result = _1.ReadInt32();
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
			case 50u:
				OutputItems_.AddEntriesFrom(_1, _repeated_OutputItems_codec);
				break;
			}
		}
	}
}
