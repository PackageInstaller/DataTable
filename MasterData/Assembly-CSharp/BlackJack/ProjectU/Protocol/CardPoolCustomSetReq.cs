using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class CardPoolCustomSetReq : IMessage<CardPoolCustomSetReq>, IMessage, IEquatable<CardPoolCustomSetReq>, IDeepCloneable<CardPoolCustomSetReq>
{
	private static readonly MessageParser<CardPoolCustomSetReq> _parser = new MessageParser<CardPoolCustomSetReq>(() => new CardPoolCustomSetReq());

	private UnknownFieldSet _unknownFields;

	public const int PoolIdFieldNumber = 1;

	private int PoolId_;

	public const int CustomCardIdsFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_CustomCardIds_codec = FieldCodec.ForInt32(66u);

	private readonly RepeatedField<int> CustomCardIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<CardPoolCustomSetReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SelectCardReflection.Descriptor.MessageTypes.get_Item(12);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public CardPoolCustomSetReq()
	{
	}

	[DebuggerNonUserCode]
	public CardPoolCustomSetReq(CardPoolCustomSetReq _1)
		: this()
	{
		PoolId_ = _1.PoolId_;
		CustomCardIds_ = _1.CustomCardIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CardPoolCustomSetReq Clone()
	{
		return new CardPoolCustomSetReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as CardPoolCustomSetReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(CardPoolCustomSetReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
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
		if (PoolId != 0)
		{
			_1.WriteRawTag(8);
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
	public void MergeFrom(CardPoolCustomSetReq _1)
	{
		if (_1 != null)
		{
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
				PoolId = _1.ReadInt32();
				break;
			case 64u:
			case 66u:
				CustomCardIds_.AddEntriesFrom(_1, _repeated_CustomCardIds_codec);
				break;
			}
		}
	}
}
