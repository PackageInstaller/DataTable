using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataTearlessGateRandomStoreItemInfo : IMessage<ConfigDataTearlessGateRandomStoreItemInfo>, IMessage, IEquatable<ConfigDataTearlessGateRandomStoreItemInfo>, IDeepCloneable<ConfigDataTearlessGateRandomStoreItemInfo>
{
	private static readonly MessageParser<ConfigDataTearlessGateRandomStoreItemInfo> _parser = new MessageParser<ConfigDataTearlessGateRandomStoreItemInfo>(() => new ConfigDataTearlessGateRandomStoreItemInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ItemTypeFieldNumber = 3;

	private ItemType ItemType_;

	public const int ItemIdFieldNumber = 4;

	private int ItemId_;

	public const int CountFieldNumber = 5;

	private int Count_;

	public const int NeedItemsFieldNumber = 6;

	private static readonly FieldCodec<ItemInfo> _repeated_NeedItems_codec = FieldCodec.ForMessage(50u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> NeedItems_ = CommonFields.DefaultItemInfos;

	public const int SellNumMaxFieldNumber = 7;

	private int SellNumMax_;

	public const int DisplayOrderFieldNumber = 8;

	private int DisplayOrder_;

	public const int NameStrKeyFieldNumber = 9;

	private string NameStrKey_ = "";

	public ItemInfo ItemInfo { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataTearlessGateRandomStoreItemInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataTearlessGateRandomStoreItemInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int Count
	{
		get
		{
			return Count_;
		}
		set
		{
			Count_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ItemInfo> NeedItems => NeedItems_;

	[DebuggerNonUserCode]
	public int SellNumMax
	{
		get
		{
			return SellNumMax_;
		}
		set
		{
			SellNumMax_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DisplayOrder
	{
		get
		{
			return DisplayOrder_;
		}
		set
		{
			DisplayOrder_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string NameStrKey
	{
		get
		{
			return NameStrKey_;
		}
		set
		{
			NameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Name => ConfigDataUtils._0024kGb(NameStrKey);

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateRandomStoreItemInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateRandomStoreItemInfo(ConfigDataTearlessGateRandomStoreItemInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		ItemType_ = _1.ItemType_;
		ItemId_ = _1.ItemId_;
		Count_ = _1.Count_;
		NeedItems_ = _1.NeedItems_.Clone();
		SellNumMax_ = _1.SellNumMax_;
		DisplayOrder_ = _1.DisplayOrder_;
		NameStrKey_ = _1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateRandomStoreItemInfo Clone()
	{
		return new ConfigDataTearlessGateRandomStoreItemInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataTearlessGateRandomStoreItemInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTearlessGateRandomStoreItemInfo _1)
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
		if (ItemId != _1.ItemId)
		{
			return false;
		}
		if (Count != _1.Count)
		{
			return false;
		}
		if (!NeedItems_.Equals(_1.NeedItems_))
		{
			return false;
		}
		if (SellNumMax != _1.SellNumMax)
		{
			return false;
		}
		if (DisplayOrder != _1.DisplayOrder)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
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
		if (ItemId != 0)
		{
			num ^= ItemId.GetHashCode();
		}
		if (Count != 0)
		{
			num ^= Count.GetHashCode();
		}
		num ^= NeedItems_.GetHashCode();
		if (SellNumMax != 0)
		{
			num ^= SellNumMax.GetHashCode();
		}
		if (DisplayOrder != 0)
		{
			num ^= DisplayOrder.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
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
		if (ItemId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(ItemId);
		}
		if (Count != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(Count);
		}
		NeedItems_.WriteTo(_1, _repeated_NeedItems_codec);
		if (SellNumMax != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(SellNumMax);
		}
		if (DisplayOrder != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(DisplayOrder);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(74);
			_1.WriteString(NameStrKey);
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
		if (ItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ItemId);
		}
		if (Count != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Count);
		}
		num += NeedItems_.CalculateSize(_repeated_NeedItems_codec);
		if (SellNumMax != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SellNumMax);
		}
		if (DisplayOrder != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DisplayOrder);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataTearlessGateRandomStoreItemInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.ItemType != ItemType.ItemType_Unknow)
		{
			ItemType = _1.ItemType;
		}
		if (_1.ItemId != 0)
		{
			ItemId = _1.ItemId;
		}
		if (_1.Count != 0)
		{
			Count = _1.Count;
		}
		if (NeedItems_ == CommonFields.DefaultItemInfos)
		{
			NeedItems_ = CommonFields.TempItemInfos;
			NeedItems_.Add(_1.NeedItems_);
			if (NeedItems_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				NeedItems_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			NeedItems_.Add(_1.NeedItems_);
		}
		if (_1.SellNumMax != 0)
		{
			SellNumMax = _1.SellNumMax;
		}
		if (_1.DisplayOrder != 0)
		{
			DisplayOrder = _1.DisplayOrder;
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
				ItemId = _1.ReadInt32();
				break;
			case 40u:
				Count = _1.ReadInt32();
				break;
			case 50u:
				if (NeedItems_ == CommonFields.DefaultItemInfos)
				{
					NeedItems_ = CommonFields.TempItemInfos;
					NeedItems_.AddEntriesFrom(_1, _repeated_NeedItems_codec);
					if (NeedItems_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						NeedItems_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					NeedItems_.AddEntriesFrom(_1, _repeated_NeedItems_codec);
				}
				break;
			case 56u:
				SellNumMax = _1.ReadInt32();
				break;
			case 64u:
				DisplayOrder = _1.ReadInt32();
				break;
			case 74u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
