using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ExchangeItemInfo : IMessage<ExchangeItemInfo>, IMessage, IEquatable<ExchangeItemInfo>, IDeepCloneable<ExchangeItemInfo>
{
	private static readonly MessageParser<ExchangeItemInfo> _parser = new MessageParser<ExchangeItemInfo>(() => new ExchangeItemInfo());

	private UnknownFieldSet _unknownFields;

	public const int ItemTypeFieldNumber = 1;

	private ItemType ItemType_;

	public const int ItemIdFieldNumber = 2;

	private int ItemId_;

	public const int GoldRateFieldNumber = 3;

	private int GoldRate_;

	[DebuggerNonUserCode]
	public static MessageParser<ExchangeItemInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(90);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ItemType ItemType
	{
		get
		{
			return ItemType_;
		}
		set
		{
			ItemType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ItemId
	{
		get
		{
			return ItemId_;
		}
		set
		{
			ItemId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GoldRate
	{
		get
		{
			return GoldRate_;
		}
		set
		{
			GoldRate_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ExchangeItemInfo()
	{
	}

	[DebuggerNonUserCode]
	public ExchangeItemInfo(ExchangeItemInfo p1)
		: this()
	{
		ItemType_ = p1.ItemType_;
		ItemId_ = p1.ItemId_;
		GoldRate_ = p1.GoldRate_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ExchangeItemInfo Clone()
	{
		return new ExchangeItemInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ExchangeItemInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ExchangeItemInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ItemType != p1.ItemType)
		{
			return false;
		}
		if (ItemId != p1.ItemId)
		{
			return false;
		}
		if (GoldRate != p1.GoldRate)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ItemType != ItemType.ItemType_Unknow)
		{
			num ^= ItemType.GetHashCode();
		}
		if (ItemId != 0)
		{
			num ^= ItemId.GetHashCode();
		}
		if (GoldRate != 0)
		{
			num ^= GoldRate.GetHashCode();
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
		if (ItemType != ItemType.ItemType_Unknow)
		{
			p1.WriteRawTag(8);
			p1.WriteEnum((int)ItemType);
		}
		if (ItemId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ItemId);
		}
		if (GoldRate != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(GoldRate);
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
		if (ItemType != ItemType.ItemType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ItemType);
		}
		if (ItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ItemId);
		}
		if (GoldRate != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GoldRate);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ExchangeItemInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ItemType != ItemType.ItemType_Unknow)
			{
				ItemType = p1.ItemType;
			}
			if (p1.ItemId != 0)
			{
				ItemId = p1.ItemId;
			}
			if (p1.GoldRate != 0)
			{
				GoldRate = p1.GoldRate;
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
				ItemType_ = (ItemType)p1.ReadEnum();
				break;
			case 16u:
				ItemId = p1.ReadInt32();
				break;
			case 24u:
				GoldRate = p1.ReadInt32();
				break;
			}
		}
	}
}
