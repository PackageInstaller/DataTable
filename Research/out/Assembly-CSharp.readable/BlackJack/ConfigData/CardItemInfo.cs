using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class CardItemInfo : IMessage<CardItemInfo>, IMessage, IEquatable<CardItemInfo>, IDeepCloneable<CardItemInfo>
{
	private static readonly MessageParser<CardItemInfo> _parser = new MessageParser<CardItemInfo>(() => new CardItemInfo());

	private UnknownFieldSet _unknownFields;

	public const int CardTypeFieldNumber = 1;

	private SouShenCardType CardType_;

	public const int CardIdFieldNumber = 2;

	private int CardId_;

	public const int NumFieldNumber = 3;

	private int Num_;

	[DebuggerNonUserCode]
	public static MessageParser<CardItemInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(36);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public SouShenCardType CardType
	{
		get
		{
			return CardType_;
		}
		set
		{
			CardType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CardId
	{
		get
		{
			return CardId_;
		}
		set
		{
			CardId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Num
	{
		get
		{
			return Num_;
		}
		set
		{
			Num_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CardItemInfo()
	{
	}

	[DebuggerNonUserCode]
	public CardItemInfo(CardItemInfo p1)
		: this()
	{
		CardType_ = p1.CardType_;
		CardId_ = p1.CardId_;
		Num_ = p1.Num_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CardItemInfo Clone()
	{
		return new CardItemInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as CardItemInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(CardItemInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (CardType != p1.CardType)
		{
			return false;
		}
		if (CardId != p1.CardId)
		{
			return false;
		}
		if (Num != p1.Num)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CardType != SouShenCardType.SouShenCardType_None)
		{
			num ^= CardType.GetHashCode();
		}
		if (CardId != 0)
		{
			num ^= CardId.GetHashCode();
		}
		if (Num != 0)
		{
			num ^= Num.GetHashCode();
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
		if (CardType != SouShenCardType.SouShenCardType_None)
		{
			p1.WriteRawTag(8);
			p1.WriteEnum((int)CardType);
		}
		if (CardId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(CardId);
		}
		if (Num != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Num);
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
		if (CardType != SouShenCardType.SouShenCardType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)CardType);
		}
		if (CardId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CardId);
		}
		if (Num != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Num);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CardItemInfo p1)
	{
		if (p1 != null)
		{
			if (p1.CardType != SouShenCardType.SouShenCardType_None)
			{
				CardType = p1.CardType;
			}
			if (p1.CardId != 0)
			{
				CardId = p1.CardId;
			}
			if (p1.Num != 0)
			{
				Num = p1.Num;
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
			case 8u:
				CardType_ = (SouShenCardType)p1.ReadEnum();
				break;
			case 16u:
				CardId = p1.ReadInt32();
				break;
			case 24u:
				Num = p1.ReadInt32();
				break;
			}
		}
	}
}
