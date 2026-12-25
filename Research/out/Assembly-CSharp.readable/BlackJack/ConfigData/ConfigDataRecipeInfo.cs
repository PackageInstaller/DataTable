using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataRecipeInfo : IMessage<ConfigDataRecipeInfo>, IMessage, IEquatable<ConfigDataRecipeInfo>, IDeepCloneable<ConfigDataRecipeInfo>
{
	private static readonly MessageParser<ConfigDataRecipeInfo> _parser = new MessageParser<ConfigDataRecipeInfo>(() => new ConfigDataRecipeInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ComposeDropFieldNumber = 3;

	private int ComposeDrop_;

	public const int IsComsumedFieldNumber = 4;

	private bool IsComsumed_;

	public const int NeedItemsFieldNumber = 5;

	private static readonly FieldCodec<ItemInfo> _repeated_NeedItems_codec = FieldCodec.ForMessage(42u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> NeedItems_ = CommonFields.DefaultItemInfos;

	public const int NeedCurrencyTypeFieldNumber = 6;

	private CurrencyType NeedCurrencyType_;

	public const int NeedCurrencyCountFieldNumber = 7;

	private int NeedCurrencyCount_;

	public const int ItemDescStrKeyFieldNumber = 8;

	private string ItemDescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataRecipeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataRecipeInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int ComposeDrop
	{
		get
		{
			return ComposeDrop_;
		}
		set
		{
			ComposeDrop_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsComsumed
	{
		get
		{
			return IsComsumed_;
		}
		set
		{
			IsComsumed_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ItemInfo> NeedItems => NeedItems_;

	[DebuggerNonUserCode]
	public CurrencyType NeedCurrencyType
	{
		get
		{
			return NeedCurrencyType_;
		}
		set
		{
			NeedCurrencyType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int NeedCurrencyCount
	{
		get
		{
			return NeedCurrencyCount_;
		}
		set
		{
			NeedCurrencyCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string ItemDescStrKey
	{
		get
		{
			return ItemDescStrKey_;
		}
		set
		{
			ItemDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string RecipeDesc => ConfigDataUtils._0024Shb(ItemDescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataRecipeInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataRecipeInfo(ConfigDataRecipeInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		ComposeDrop_ = p1.ComposeDrop_;
		IsComsumed_ = p1.IsComsumed_;
		NeedItems_ = p1.NeedItems_.Clone();
		NeedCurrencyType_ = p1.NeedCurrencyType_;
		NeedCurrencyCount_ = p1.NeedCurrencyCount_;
		ItemDescStrKey_ = p1.ItemDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataRecipeInfo Clone()
	{
		return new ConfigDataRecipeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataRecipeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataRecipeInfo p1)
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
		if (ComposeDrop != p1.ComposeDrop)
		{
			return false;
		}
		if (IsComsumed != p1.IsComsumed)
		{
			return false;
		}
		if (!NeedItems_.Equals(p1.NeedItems_))
		{
			return false;
		}
		if (NeedCurrencyType != p1.NeedCurrencyType)
		{
			return false;
		}
		if (NeedCurrencyCount != p1.NeedCurrencyCount)
		{
			return false;
		}
		if (ItemDescStrKey != p1.ItemDescStrKey)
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
		if (ComposeDrop != 0)
		{
			num ^= ComposeDrop.GetHashCode();
		}
		if (IsComsumed)
		{
			num ^= IsComsumed.GetHashCode();
		}
		num ^= NeedItems_.GetHashCode();
		if (NeedCurrencyType != CurrencyType.CurrencyType_Unknow)
		{
			num ^= NeedCurrencyType.GetHashCode();
		}
		if (NeedCurrencyCount != 0)
		{
			num ^= NeedCurrencyCount.GetHashCode();
		}
		if (ItemDescStrKey.Length != 0)
		{
			num ^= ItemDescStrKey.GetHashCode();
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
		if (ComposeDrop != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(ComposeDrop);
		}
		if (IsComsumed)
		{
			p1.WriteRawTag(32);
			p1.WriteBool(IsComsumed);
		}
		NeedItems_.WriteTo(p1, _repeated_NeedItems_codec);
		if (NeedCurrencyType != CurrencyType.CurrencyType_Unknow)
		{
			p1.WriteRawTag(48);
			p1.WriteEnum((int)NeedCurrencyType);
		}
		if (NeedCurrencyCount != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(NeedCurrencyCount);
		}
		if (ItemDescStrKey.Length != 0)
		{
			p1.WriteRawTag(66);
			p1.WriteString(ItemDescStrKey);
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
		if (ComposeDrop != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ComposeDrop);
		}
		if (IsComsumed)
		{
			num += 2;
		}
		num += NeedItems_.CalculateSize(_repeated_NeedItems_codec);
		if (NeedCurrencyType != CurrencyType.CurrencyType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)NeedCurrencyType);
		}
		if (NeedCurrencyCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NeedCurrencyCount);
		}
		if (ItemDescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ItemDescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataRecipeInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.ComposeDrop != 0)
		{
			ComposeDrop = p1.ComposeDrop;
		}
		if (p1.IsComsumed)
		{
			IsComsumed = p1.IsComsumed;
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
		if (p1.NeedCurrencyType != CurrencyType.CurrencyType_Unknow)
		{
			NeedCurrencyType = p1.NeedCurrencyType;
		}
		if (p1.NeedCurrencyCount != 0)
		{
			NeedCurrencyCount = p1.NeedCurrencyCount;
		}
		if (p1.ItemDescStrKey.Length != 0)
		{
			ItemDescStrKey = p1.ItemDescStrKey;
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
				ComposeDrop = p1.ReadInt32();
				break;
			case 32u:
				IsComsumed = p1.ReadBool();
				break;
			case 42u:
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
			case 48u:
				NeedCurrencyType_ = (CurrencyType)p1.ReadEnum();
				break;
			case 56u:
				NeedCurrencyCount = p1.ReadInt32();
				break;
			case 66u:
				ItemDescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
