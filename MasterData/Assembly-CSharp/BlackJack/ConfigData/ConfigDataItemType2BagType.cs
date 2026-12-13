using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataItemType2BagType : IMessage<ConfigDataItemType2BagType>, IMessage, IEquatable<ConfigDataItemType2BagType>, IDeepCloneable<ConfigDataItemType2BagType>
{
	private static readonly MessageParser<ConfigDataItemType2BagType> _parser = new MessageParser<ConfigDataItemType2BagType>(() => new ConfigDataItemType2BagType());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ItemTypeFieldNumber = 3;

	private ItemType ItemType_;

	public const int BagTypeFieldNumber = 4;

	private BagType BagType_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataItemType2BagType> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataItemType2BagTypeReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ID
	{
		get
		{
			return ID_;
		}
		set
		{
			ID_ = value;
		}
	}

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
	public BagType BagType
	{
		get
		{
			return BagType_;
		}
		set
		{
			BagType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataItemType2BagType()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataItemType2BagType(ConfigDataItemType2BagType _1)
		: this()
	{
		ID_ = _1.ID_;
		ItemType_ = _1.ItemType_;
		BagType_ = _1.BagType_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataItemType2BagType Clone()
	{
		return new ConfigDataItemType2BagType(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataItemType2BagType);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataItemType2BagType _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ID != _1.ID)
		{
			return false;
		}
		if (ItemType != _1.ItemType)
		{
			return false;
		}
		if (BagType != _1.BagType)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ID != 0)
		{
			num ^= ID.GetHashCode();
		}
		if (ItemType != ItemType.ItemType_Unknow)
		{
			num ^= ItemType.GetHashCode();
		}
		if (BagType != BagType.BagType_None)
		{
			num ^= BagType.GetHashCode();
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
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (ItemType != ItemType.ItemType_Unknow)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)ItemType);
		}
		if (BagType != BagType.BagType_None)
		{
			_1.WriteRawTag(32);
			_1.WriteEnum((int)BagType);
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
		if (ID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ID);
		}
		if (ItemType != ItemType.ItemType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ItemType);
		}
		if (BagType != BagType.BagType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)BagType);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataItemType2BagType _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.ItemType != ItemType.ItemType_Unknow)
			{
				ItemType = _1.ItemType;
			}
			if (_1.BagType != BagType.BagType_None)
			{
				BagType = _1.BagType;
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
			case 16u:
				ID = _1.ReadInt32();
				break;
			case 24u:
				ItemType_ = (ItemType)_1.ReadEnum();
				break;
			case 32u:
				BagType_ = (BagType)_1.ReadEnum();
				break;
			}
		}
	}
}
