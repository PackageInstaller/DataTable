using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataStoreInfo : IMessage<ConfigDataStoreInfo>, IMessage, IEquatable<ConfigDataStoreInfo>, IDeepCloneable<ConfigDataStoreInfo>
{
	private static readonly MessageParser<ConfigDataStoreInfo> _parser = new MessageParser<ConfigDataStoreInfo>(() => new ConfigDataStoreInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int StoreIDFieldNumber = 3;

	private StoreId StoreID_;

	public const int DisableFieldNumber = 4;

	private bool Disable_;

	public const int TypeFieldNumber = 5;

	private StoreType Type_;

	public const int StoreNameFieldNumber = 6;

	private string StoreName_ = "";

	public const int ActivityIDFieldNumber = 7;

	private int ActivityID_;

	public const int ItemRecycleRuleFieldNumber = 8;

	private static readonly FieldCodec<ExchangeItemInfo> _repeated_ItemRecycleRule_codec = FieldCodec.ForMessage(66u, ExchangeItemInfo.Parser);

	private RepeatedField<ExchangeItemInfo> ItemRecycleRule_ = CommonFields.DefaultExchangeItemInfos;

	public const int ItemRecycleExchangeInfoFieldNumber = 9;

	private static readonly FieldCodec<ItemExchangeInfo> _repeated_ItemRecycleExchangeInfo_codec = FieldCodec.ForMessage(74u, ItemExchangeInfo.Parser);

	private RepeatedField<ItemExchangeInfo> ItemRecycleExchangeInfo_ = CommonFields.DefaultItemExchangeInfos;

	public const int ItemRecycleMailFieldNumber = 10;

	private int ItemRecycleMail_;

	public const int NpcPathFieldNumber = 11;

	private string NpcPath_ = "";

	public const int NpcCharIdFieldNumber = 12;

	private int NpcCharId_;

	public const int EnterDialogIdFieldNumber = 13;

	private int EnterDialogId_;

	public const int ItemCurrencyShowFieldNumber = 14;

	private static readonly FieldCodec<ExchangeItemInfo> _repeated_ItemCurrencyShow_codec = FieldCodec.ForMessage(114u, ExchangeItemInfo.Parser);

	private RepeatedField<ExchangeItemInfo> ItemCurrencyShow_ = CommonFields.DefaultExchangeItemInfos;

	public const int SweepIdFieldNumber = 15;

	private int SweepId_;

	public const int ShowStoreNameStrKeyFieldNumber = 16;

	private string ShowStoreNameStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataStoreInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataStoreInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public StoreId StoreID
	{
		get
		{
			return StoreID_;
		}
		set
		{
			StoreID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool Disable
	{
		get
		{
			return Disable_;
		}
		set
		{
			Disable_ = value;
		}
	}

	[DebuggerNonUserCode]
	public StoreType Type
	{
		get
		{
			return Type_;
		}
		set
		{
			Type_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string StoreName
	{
		get
		{
			return StoreName_;
		}
		set
		{
			StoreName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int ActivityID
	{
		get
		{
			return ActivityID_;
		}
		set
		{
			ActivityID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ExchangeItemInfo> ItemRecycleRule => ItemRecycleRule_;

	[DebuggerNonUserCode]
	public RepeatedField<ItemExchangeInfo> ItemRecycleExchangeInfo => ItemRecycleExchangeInfo_;

	[DebuggerNonUserCode]
	public int ItemRecycleMail
	{
		get
		{
			return ItemRecycleMail_;
		}
		set
		{
			ItemRecycleMail_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string NpcPath
	{
		get
		{
			return NpcPath_;
		}
		set
		{
			NpcPath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int NpcCharId
	{
		get
		{
			return NpcCharId_;
		}
		set
		{
			NpcCharId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EnterDialogId
	{
		get
		{
			return EnterDialogId_;
		}
		set
		{
			EnterDialogId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ExchangeItemInfo> ItemCurrencyShow => ItemCurrencyShow_;

	[DebuggerNonUserCode]
	public int SweepId
	{
		get
		{
			return SweepId_;
		}
		set
		{
			SweepId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string ShowStoreNameStrKey
	{
		get
		{
			return ShowStoreNameStrKey_;
		}
		set
		{
			ShowStoreNameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string ShowStoreName => ConfigDataUtils._0024Shb(ShowStoreNameStrKey);

	[DebuggerNonUserCode]
	public ConfigDataStoreInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataStoreInfo(ConfigDataStoreInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		StoreID_ = p1.StoreID_;
		Disable_ = p1.Disable_;
		Type_ = p1.Type_;
		StoreName_ = p1.StoreName_;
		ActivityID_ = p1.ActivityID_;
		ItemRecycleRule_ = p1.ItemRecycleRule_.Clone();
		ItemRecycleExchangeInfo_ = p1.ItemRecycleExchangeInfo_.Clone();
		ItemRecycleMail_ = p1.ItemRecycleMail_;
		NpcPath_ = p1.NpcPath_;
		NpcCharId_ = p1.NpcCharId_;
		EnterDialogId_ = p1.EnterDialogId_;
		ItemCurrencyShow_ = p1.ItemCurrencyShow_.Clone();
		SweepId_ = p1.SweepId_;
		ShowStoreNameStrKey_ = p1.ShowStoreNameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataStoreInfo Clone()
	{
		return new ConfigDataStoreInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataStoreInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataStoreInfo p1)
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
		if (StoreID != p1.StoreID)
		{
			return false;
		}
		if (Disable != p1.Disable)
		{
			return false;
		}
		if (Type != p1.Type)
		{
			return false;
		}
		if (StoreName != p1.StoreName)
		{
			return false;
		}
		if (ActivityID != p1.ActivityID)
		{
			return false;
		}
		if (!ItemRecycleRule_.Equals(p1.ItemRecycleRule_))
		{
			return false;
		}
		if (!ItemRecycleExchangeInfo_.Equals(p1.ItemRecycleExchangeInfo_))
		{
			return false;
		}
		if (ItemRecycleMail != p1.ItemRecycleMail)
		{
			return false;
		}
		if (NpcPath != p1.NpcPath)
		{
			return false;
		}
		if (NpcCharId != p1.NpcCharId)
		{
			return false;
		}
		if (EnterDialogId != p1.EnterDialogId)
		{
			return false;
		}
		if (!ItemCurrencyShow_.Equals(p1.ItemCurrencyShow_))
		{
			return false;
		}
		if (SweepId != p1.SweepId)
		{
			return false;
		}
		if (ShowStoreNameStrKey != p1.ShowStoreNameStrKey)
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
		if (StoreID != StoreId.StoreId_None)
		{
			num ^= StoreID.GetHashCode();
		}
		if (Disable)
		{
			num ^= Disable.GetHashCode();
		}
		if (Type != StoreType.StoreType_None)
		{
			num ^= Type.GetHashCode();
		}
		if (StoreName.Length != 0)
		{
			num ^= StoreName.GetHashCode();
		}
		if (ActivityID != 0)
		{
			num ^= ActivityID.GetHashCode();
		}
		num ^= ItemRecycleRule_.GetHashCode();
		num ^= ItemRecycleExchangeInfo_.GetHashCode();
		if (ItemRecycleMail != 0)
		{
			num ^= ItemRecycleMail.GetHashCode();
		}
		if (NpcPath.Length != 0)
		{
			num ^= NpcPath.GetHashCode();
		}
		if (NpcCharId != 0)
		{
			num ^= NpcCharId.GetHashCode();
		}
		if (EnterDialogId != 0)
		{
			num ^= EnterDialogId.GetHashCode();
		}
		num ^= ItemCurrencyShow_.GetHashCode();
		if (SweepId != 0)
		{
			num ^= SweepId.GetHashCode();
		}
		if (ShowStoreNameStrKey.Length != 0)
		{
			num ^= ShowStoreNameStrKey.GetHashCode();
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
		if (StoreID != StoreId.StoreId_None)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)StoreID);
		}
		if (Disable)
		{
			p1.WriteRawTag(32);
			p1.WriteBool(Disable);
		}
		if (Type != StoreType.StoreType_None)
		{
			p1.WriteRawTag(40);
			p1.WriteEnum((int)Type);
		}
		if (StoreName.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(StoreName);
		}
		if (ActivityID != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(ActivityID);
		}
		ItemRecycleRule_.WriteTo(p1, _repeated_ItemRecycleRule_codec);
		ItemRecycleExchangeInfo_.WriteTo(p1, _repeated_ItemRecycleExchangeInfo_codec);
		if (ItemRecycleMail != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(ItemRecycleMail);
		}
		if (NpcPath.Length != 0)
		{
			p1.WriteRawTag(90);
			p1.WriteString(NpcPath);
		}
		if (NpcCharId != 0)
		{
			p1.WriteRawTag(96);
			p1.WriteInt32(NpcCharId);
		}
		if (EnterDialogId != 0)
		{
			p1.WriteRawTag(104);
			p1.WriteInt32(EnterDialogId);
		}
		ItemCurrencyShow_.WriteTo(p1, _repeated_ItemCurrencyShow_codec);
		if (SweepId != 0)
		{
			p1.WriteRawTag(120);
			p1.WriteInt32(SweepId);
		}
		if (ShowStoreNameStrKey.Length != 0)
		{
			p1.WriteRawTag(130, 1);
			p1.WriteString(ShowStoreNameStrKey);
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
		if (StoreID != StoreId.StoreId_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)StoreID);
		}
		if (Disable)
		{
			num += 2;
		}
		if (Type != StoreType.StoreType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Type);
		}
		if (StoreName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(StoreName);
		}
		if (ActivityID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityID);
		}
		num += ItemRecycleRule_.CalculateSize(_repeated_ItemRecycleRule_codec);
		num += ItemRecycleExchangeInfo_.CalculateSize(_repeated_ItemRecycleExchangeInfo_codec);
		if (ItemRecycleMail != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ItemRecycleMail);
		}
		if (NpcPath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NpcPath);
		}
		if (NpcCharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NpcCharId);
		}
		if (EnterDialogId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EnterDialogId);
		}
		num += ItemCurrencyShow_.CalculateSize(_repeated_ItemCurrencyShow_codec);
		if (SweepId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SweepId);
		}
		if (ShowStoreNameStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(ShowStoreNameStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataStoreInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.StoreID != StoreId.StoreId_None)
		{
			StoreID = p1.StoreID;
		}
		if (p1.Disable)
		{
			Disable = p1.Disable;
		}
		if (p1.Type != StoreType.StoreType_None)
		{
			Type = p1.Type;
		}
		if (p1.StoreName.Length != 0)
		{
			StoreName = p1.StoreName;
		}
		if (p1.ActivityID != 0)
		{
			ActivityID = p1.ActivityID;
		}
		if (ItemRecycleRule_ == CommonFields.DefaultExchangeItemInfos)
		{
			ItemRecycleRule_ = CommonFields.TempExchangeItemInfos;
			ItemRecycleRule_.Add(p1.ItemRecycleRule_);
			if (ItemRecycleRule_.Count != 0)
			{
				CommonFields.TempExchangeItemInfos = new RepeatedField<ExchangeItemInfo>();
			}
			else
			{
				ItemRecycleRule_ = CommonFields.DefaultExchangeItemInfos;
			}
		}
		else
		{
			ItemRecycleRule_.Add(p1.ItemRecycleRule_);
		}
		if (ItemRecycleExchangeInfo_ == CommonFields.DefaultItemExchangeInfos)
		{
			ItemRecycleExchangeInfo_ = CommonFields.TempItemExchangeInfos;
			ItemRecycleExchangeInfo_.Add(p1.ItemRecycleExchangeInfo_);
			if (ItemRecycleExchangeInfo_.Count != 0)
			{
				CommonFields.TempItemExchangeInfos = new RepeatedField<ItemExchangeInfo>();
			}
			else
			{
				ItemRecycleExchangeInfo_ = CommonFields.DefaultItemExchangeInfos;
			}
		}
		else
		{
			ItemRecycleExchangeInfo_.Add(p1.ItemRecycleExchangeInfo_);
		}
		if (p1.ItemRecycleMail != 0)
		{
			ItemRecycleMail = p1.ItemRecycleMail;
		}
		if (p1.NpcPath.Length != 0)
		{
			NpcPath = p1.NpcPath;
		}
		if (p1.NpcCharId != 0)
		{
			NpcCharId = p1.NpcCharId;
		}
		if (p1.EnterDialogId != 0)
		{
			EnterDialogId = p1.EnterDialogId;
		}
		if (ItemCurrencyShow_ == CommonFields.DefaultExchangeItemInfos)
		{
			ItemCurrencyShow_ = CommonFields.TempExchangeItemInfos;
			ItemCurrencyShow_.Add(p1.ItemCurrencyShow_);
			if (ItemCurrencyShow_.Count != 0)
			{
				CommonFields.TempExchangeItemInfos = new RepeatedField<ExchangeItemInfo>();
			}
			else
			{
				ItemCurrencyShow_ = CommonFields.DefaultExchangeItemInfos;
			}
		}
		else
		{
			ItemCurrencyShow_.Add(p1.ItemCurrencyShow_);
		}
		if (p1.SweepId != 0)
		{
			SweepId = p1.SweepId;
		}
		if (p1.ShowStoreNameStrKey.Length != 0)
		{
			ShowStoreNameStrKey = p1.ShowStoreNameStrKey;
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
				StoreID_ = (StoreId)p1.ReadEnum();
				break;
			case 32u:
				Disable = p1.ReadBool();
				break;
			case 40u:
				Type_ = (StoreType)p1.ReadEnum();
				break;
			case 50u:
				StoreName = string.Intern(p1.ReadString());
				break;
			case 56u:
				ActivityID = p1.ReadInt32();
				break;
			case 66u:
				if (ItemRecycleRule_ == CommonFields.DefaultExchangeItemInfos)
				{
					ItemRecycleRule_ = CommonFields.TempExchangeItemInfos;
					ItemRecycleRule_.AddEntriesFrom(p1, _repeated_ItemRecycleRule_codec);
					if (ItemRecycleRule_.Count != 0)
					{
						CommonFields.TempExchangeItemInfos = new RepeatedField<ExchangeItemInfo>();
					}
					else
					{
						ItemRecycleRule_ = CommonFields.DefaultExchangeItemInfos;
					}
				}
				else
				{
					ItemRecycleRule_.AddEntriesFrom(p1, _repeated_ItemRecycleRule_codec);
				}
				break;
			case 74u:
				if (ItemRecycleExchangeInfo_ == CommonFields.DefaultItemExchangeInfos)
				{
					ItemRecycleExchangeInfo_ = CommonFields.TempItemExchangeInfos;
					ItemRecycleExchangeInfo_.AddEntriesFrom(p1, _repeated_ItemRecycleExchangeInfo_codec);
					if (ItemRecycleExchangeInfo_.Count != 0)
					{
						CommonFields.TempItemExchangeInfos = new RepeatedField<ItemExchangeInfo>();
					}
					else
					{
						ItemRecycleExchangeInfo_ = CommonFields.DefaultItemExchangeInfos;
					}
				}
				else
				{
					ItemRecycleExchangeInfo_.AddEntriesFrom(p1, _repeated_ItemRecycleExchangeInfo_codec);
				}
				break;
			case 80u:
				ItemRecycleMail = p1.ReadInt32();
				break;
			case 90u:
				NpcPath = string.Intern(p1.ReadString());
				break;
			case 96u:
				NpcCharId = p1.ReadInt32();
				break;
			case 104u:
				EnterDialogId = p1.ReadInt32();
				break;
			case 114u:
				if (ItemCurrencyShow_ == CommonFields.DefaultExchangeItemInfos)
				{
					ItemCurrencyShow_ = CommonFields.TempExchangeItemInfos;
					ItemCurrencyShow_.AddEntriesFrom(p1, _repeated_ItemCurrencyShow_codec);
					if (ItemCurrencyShow_.Count != 0)
					{
						CommonFields.TempExchangeItemInfos = new RepeatedField<ExchangeItemInfo>();
					}
					else
					{
						ItemCurrencyShow_ = CommonFields.DefaultExchangeItemInfos;
					}
				}
				else
				{
					ItemCurrencyShow_.AddEntriesFrom(p1, _repeated_ItemCurrencyShow_codec);
				}
				break;
			case 120u:
				SweepId = p1.ReadInt32();
				break;
			case 130u:
				ShowStoreNameStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
