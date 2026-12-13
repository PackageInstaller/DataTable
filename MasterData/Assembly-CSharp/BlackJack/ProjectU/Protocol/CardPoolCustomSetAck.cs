using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class CardPoolCustomSetAck : IMessage<CardPoolCustomSetAck>, IMessage, IEquatable<CardPoolCustomSetAck>, IDeepCloneable<CardPoolCustomSetAck>
{
	private static readonly MessageParser<CardPoolCustomSetAck> _parser = new MessageParser<CardPoolCustomSetAck>(() => new CardPoolCustomSetAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int PoolIdFieldNumber = 2;

	private int PoolId_;

	public const int CustomCardIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_CustomCardIds_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> CustomCardIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<CardPoolCustomSetAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SelectCardReflection.Descriptor.MessageTypes.get_Item(13);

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
	public int PoolId
	{
		get
		{
			return PoolId_;
		}
		set
		{
			PoolId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> CustomCardIds => CustomCardIds_;

	[DebuggerNonUserCode]
	public CardPoolCustomSetAck()
	{
	}

	[DebuggerNonUserCode]
	public CardPoolCustomSetAck(CardPoolCustomSetAck _1)
		: this()
	{
		Result_ = _1.Result_;
		PoolId_ = _1.PoolId_;
		CustomCardIds_ = _1.CustomCardIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CardPoolCustomSetAck Clone()
	{
		return new CardPoolCustomSetAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as CardPoolCustomSetAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(CardPoolCustomSetAck _1)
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
		if (PoolId != _1.PoolId)
		{
			return false;
		}
		if (!CustomCardIds_.Equals(_1.CustomCardIds_))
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
		if (PoolId != 0)
		{
			num ^= PoolId.GetHashCode();
		}
		num ^= CustomCardIds_.GetHashCode();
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
		if (PoolId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(PoolId);
		}
		CustomCardIds_.WriteTo(_1, _repeated_CustomCardIds_codec);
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
		if (PoolId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PoolId);
		}
		num += CustomCardIds_.CalculateSize(_repeated_CustomCardIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CardPoolCustomSetAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.PoolId != 0)
			{
				PoolId = _1.PoolId;
			}
			CustomCardIds_.Add(_1.CustomCardIds_);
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
				PoolId = _1.ReadInt32();
				break;
			case 24u:
			case 26u:
				CustomCardIds_.AddEntriesFrom(_1, _repeated_CustomCardIds_codec);
				break;
			}
		}
	}
}
