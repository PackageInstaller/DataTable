using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ItemExchangeInfo : IMessage<ItemExchangeInfo>, IMessage, IEquatable<ItemExchangeInfo>, IDeepCloneable<ItemExchangeInfo>
{
	private static readonly MessageParser<ItemExchangeInfo> _parser = new MessageParser<ItemExchangeInfo>(() => new ItemExchangeInfo());

	private UnknownFieldSet _unknownFields;

	public const int ItemTypeFieldNumber = 1;

	private ItemType ItemType_;

	public const int ItemIdFieldNumber = 2;

	private int ItemId_;

	[DebuggerNonUserCode]
	public static MessageParser<ItemExchangeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(126);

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
	public ItemExchangeInfo()
	{
	}

	[DebuggerNonUserCode]
	public ItemExchangeInfo(ItemExchangeInfo _1)
		: this()
	{
		ItemType_ = _1.ItemType_;
		ItemId_ = _1.ItemId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ItemExchangeInfo Clone()
	{
		return new ItemExchangeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ItemExchangeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ItemExchangeInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ItemType != _1.ItemType)
		{
			return false;
		}
		if (ItemId != _1.ItemId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
		if (ItemType != ItemType.ItemType_Unknow)
		{
			_1.WriteRawTag(8);
			_1.WriteEnum((int)ItemType);
		}
		if (ItemId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ItemId);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ItemExchangeInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ItemType != ItemType.ItemType_Unknow)
			{
				ItemType = _1.ItemType;
			}
			if (_1.ItemId != 0)
			{
				ItemId = _1.ItemId;
			}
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
				ItemType_ = (ItemType)_1.ReadEnum();
				break;
			case 16u:
				ItemId = _1.ReadInt32();
				break;
			}
		}
	}
}
