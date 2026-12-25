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
	public CharacterExclusiveMaterialExchangeAck(CharacterExclusiveMaterialExchangeAck p1)
		: this()
	{
		Result_ = p1.Result_;
		CharacterId_ = p1.CharacterId_;
		ExclusiveMaterialId_ = p1.ExclusiveMaterialId_;
		ExchangeCount_ = p1.ExchangeCount_;
		ExchangeTargeItems_ = p1.ExchangeTargeItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CharacterExclusiveMaterialExchangeAck Clone()
	{
		return new CharacterExclusiveMaterialExchangeAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as CharacterExclusiveMaterialExchangeAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(CharacterExclusiveMaterialExchangeAck p1)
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
		if (CharacterId != p1.CharacterId)
		{
			return false;
		}
		if (ExclusiveMaterialId != p1.ExclusiveMaterialId)
		{
			return false;
		}
		if (ExchangeCount != p1.ExchangeCount)
		{
			return false;
		}
		if (!ExchangeTargeItems_.Equals(p1.ExchangeTargeItems_))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (CharacterId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(CharacterId);
		}
		if (ExclusiveMaterialId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(ExclusiveMaterialId);
		}
		if (ExchangeCount != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(ExchangeCount);
		}
		ExchangeTargeItems_.WriteTo(p1, _repeated_ExchangeTargeItems_codec);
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
	public void MergeFrom(CharacterExclusiveMaterialExchangeAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.CharacterId != 0)
			{
				CharacterId = p1.CharacterId;
			}
			if (p1.ExclusiveMaterialId != 0)
			{
				ExclusiveMaterialId = p1.ExclusiveMaterialId;
			}
			if (p1.ExchangeCount != 0)
			{
				ExchangeCount = p1.ExchangeCount;
			}
			ExchangeTargeItems_.Add(p1.ExchangeTargeItems_);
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
				CharacterId = p1.ReadInt32();
				break;
			case 24u:
				ExclusiveMaterialId = p1.ReadInt32();
				break;
			case 32u:
				ExchangeCount = p1.ReadInt32();
				break;
			case 42u:
				ExchangeTargeItems_.AddEntriesFrom(p1, _repeated_ExchangeTargeItems_codec);
				break;
			}
		}
	}
}
