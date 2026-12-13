using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class CharacterExclusiveMaterialExchangeAck : IMessage<CharacterExclusiveMaterialExchangeAck>, IMessage, IEquatable<CharacterExclusiveMaterialExchangeAck>, IDeepCloneable<CharacterExclusiveMaterialExchangeAck>
{
	private static readonly MessageParser<CharacterExclusiveMaterialExchangeAck> _parser = new MessageParser<CharacterExclusiveMaterialExchangeAck>(() => new CharacterExclusiveMaterialExchangeAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int CharacterIdFieldNumber = 2;

	private int CharacterId_;

	public const int ExclusiveMaterialIdFieldNumber = 3;

	private int ExclusiveMaterialId_;

	public const int ExchangeCountFieldNumber = 4;

	private int ExchangeCount_;

	public const int ExchangeTargeItemsFieldNumber = 5;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_ExchangeTargeItems_codec = FieldCodec.ForMessage(42u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> ExchangeTargeItems_ = new RepeatedField<ProBagItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<CharacterExclusiveMaterialExchangeAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CharacterReflection.Descriptor.MessageTypes.get_Item(89);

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
	public int CharacterId
	{
		get
		{
			return CharacterId_;
		}
		set
		{
			CharacterId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ExclusiveMaterialId
	{
		get
		{
			return ExclusiveMaterialId_;
		}
		set
		{
			ExclusiveMaterialId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ExchangeCount
	{
		get
		{
			return ExchangeCount_;
		}
		set
		{
			ExchangeCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> ExchangeTargeItems => ExchangeTargeItems_;

	[DebuggerNonUserCode]
	public CharacterExclusiveMaterialExchangeAck()
	{
	}

	[DebuggerNonUserCode]
	public CharacterExclusiveMaterialExchangeAck(CharacterExclusiveMaterialExchangeAck _1)
		: this()
	{
		Result_ = _1.Result_;
		CharacterId_ = _1.CharacterId_;
		ExclusiveMaterialId_ = _1.ExclusiveMaterialId_;
		ExchangeCount_ = _1.ExchangeCount_;
		ExchangeTargeItems_ = _1.ExchangeTargeItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CharacterExclusiveMaterialExchangeAck Clone()
	{
		return new CharacterExclusiveMaterialExchangeAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as CharacterExclusiveMaterialExchangeAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(CharacterExclusiveMaterialExchangeAck _1)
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
		if (CharacterId != _1.CharacterId)
		{
			return false;
		}
		if (ExclusiveMaterialId != _1.ExclusiveMaterialId)
		{
			return false;
		}
		if (ExchangeCount != _1.ExchangeCount)
		{
			return false;
		}
		if (!ExchangeTargeItems_.Equals(_1.ExchangeTargeItems_))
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
		if (CharacterId != 0)
		{
			num ^= CharacterId.GetHashCode();
		}
		if (ExclusiveMaterialId != 0)
		{
			num ^= ExclusiveMaterialId.GetHashCode();
		}
		if (ExchangeCount != 0)
		{
			num ^= ExchangeCount.GetHashCode();
		}
		num ^= ExchangeTargeItems_.GetHashCode();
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
		if (CharacterId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(CharacterId);
		}
		if (ExclusiveMaterialId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(ExclusiveMaterialId);
		}
		if (ExchangeCount != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(ExchangeCount);
		}
		ExchangeTargeItems_.WriteTo(_1, _repeated_ExchangeTargeItems_codec);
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
		if (CharacterId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharacterId);
		}
		if (ExclusiveMaterialId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ExclusiveMaterialId);
		}
		if (ExchangeCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ExchangeCount);
		}
		num += ExchangeTargeItems_.CalculateSize(_repeated_ExchangeTargeItems_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CharacterExclusiveMaterialExchangeAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.CharacterId != 0)
			{
				CharacterId = _1.CharacterId;
			}
			if (_1.ExclusiveMaterialId != 0)
			{
				ExclusiveMaterialId = _1.ExclusiveMaterialId;
			}
			if (_1.ExchangeCount != 0)
			{
				ExchangeCount = _1.ExchangeCount;
			}
			ExchangeTargeItems_.Add(_1.ExchangeTargeItems_);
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
				CharacterId = _1.ReadInt32();
				break;
			case 24u:
				ExclusiveMaterialId = _1.ReadInt32();
				break;
			case 32u:
				ExchangeCount = _1.ReadInt32();
				break;
			case 42u:
				ExchangeTargeItems_.AddEntriesFrom(_1, _repeated_ExchangeTargeItems_codec);
				break;
			}
		}
	}
}
