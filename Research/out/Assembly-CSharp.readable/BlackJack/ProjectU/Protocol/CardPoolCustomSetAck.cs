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
	public CardPoolCustomSetAck(CardPoolCustomSetAck p1)
		: this()
	{
		Result_ = p1.Result_;
		PoolId_ = p1.PoolId_;
		CustomCardIds_ = p1.CustomCardIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CardPoolCustomSetAck Clone()
	{
		return new CardPoolCustomSetAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as CardPoolCustomSetAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(CardPoolCustomSetAck p1)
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
		if (PoolId != p1.PoolId)
		{
			return false;
		}
		if (!CustomCardIds_.Equals(p1.CustomCardIds_))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (PoolId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(PoolId);
		}
		CustomCardIds_.WriteTo(p1, _repeated_CustomCardIds_codec);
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
	public void MergeFrom(CardPoolCustomSetAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.PoolId != 0)
			{
				PoolId = p1.PoolId;
			}
			CustomCardIds_.Add(p1.CustomCardIds_);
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
				PoolId = p1.ReadInt32();
				break;
			case 24u:
			case 26u:
				CustomCardIds_.AddEntriesFrom(p1, _repeated_CustomCardIds_codec);
				break;
			}
		}
	}
}
