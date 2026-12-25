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

	public string Name => ConfigDataUtils._0024Shb(NameStrKey);

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateRandomStoreItemInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateRandomStoreItemInfo(ConfigDataTearlessGateRandomStoreItemInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		ItemType_ = p1.ItemType_;
		ItemId_ = p1.ItemId_;
		Count_ = p1.Count_;
		NeedItems_ = p1.NeedItems_.Clone();
		SellNumMax_ = p1.SellNumMax_;
		DisplayOrder_ = p1.DisplayOrder_;
		NameStrKey_ = p1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateRandomStoreItemInfo Clone()
	{
		return new ConfigDataTearlessGateRandomStoreItemInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataTearlessGateRandomStoreItemInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTearlessGateRandomStoreItemInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ID != p1.ID)
		{
			return false;
		}
		if (ItemType != p1.ItemType)
		{
			return false;
		}
		if (ItemId != p1.ItemId)
		{
			return false;
		}
		if (Count != p1.Count)
		{
			return false;
		}
		if (!NeedItems_.Equals(p1.NeedItems_))
		{
			return false;
		}
		if (SellNumMax != p1.SellNumMax)
		{
			return false;
		}
		if (DisplayOrder != p1.DisplayOrder)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (ItemType != ItemType.ItemType_Unknow)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)ItemType);
		}
		if (ItemId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(ItemId);
		}
		if (Count != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(Count);
		}
		NeedItems_.WriteTo(p1, _repeated_NeedItems_codec);
		if (SellNumMax != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(SellNumMax);
		}
		if (DisplayOrder != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(DisplayOrder);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(74);
			p1.WriteString(NameStrKey);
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
	public void MergeFrom(ConfigDataTearlessGateRandomStoreItemInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.ItemType != ItemType.ItemType_Unknow)
		{
			ItemType = p1.ItemType;
		}
		if (p1.ItemId != 0)
		{
			ItemId = p1.ItemId;
		}
		if (p1.Count != 0)
		{
			Count = p1.Count;
		}
		if (NeedItems_ == CommonFields.DefaultItemInfos)
		{
			NeedItems_ = CommonFields.TempItemInfos;
			NeedItems_.Add(p1.NeedItems_);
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
			NeedItems_.Add(p1.NeedItems_);
		}
		if (p1.SellNumMax != 0)
		{
			SellNumMax = p1.SellNumMax;
		}
		if (p1.DisplayOrder != 0)
		{
			DisplayOrder = p1.DisplayOrder;
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
			case 16u:
				ID = p1.ReadInt32();
				break;
			case 24u:
				ItemType_ = (ItemType)p1.ReadEnum();
				break;
			case 32u:
				ItemId = p1.ReadInt32();
				break;
			case 40u:
				Count = p1.ReadInt32();
				break;
			case 50u:
				if (NeedItems_ == CommonFields.DefaultItemInfos)
				{
					NeedItems_ = CommonFields.TempItemInfos;
					NeedItems_.AddEntriesFrom(p1, _repeated_NeedItems_codec);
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
					NeedItems_.AddEntriesFrom(p1, _repeated_NeedItems_codec);
				}
				break;
			case 56u:
				SellNumMax = p1.ReadInt32();
				break;
			case 64u:
				DisplayOrder = p1.ReadInt32();
				break;
			case 74u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
