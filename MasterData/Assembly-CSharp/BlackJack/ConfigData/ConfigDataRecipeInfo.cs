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

	public string RecipeDesc => ConfigDataUtils._0024kGb(ItemDescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataRecipeInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataRecipeInfo(ConfigDataRecipeInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		ComposeDrop_ = _1.ComposeDrop_;
		IsComsumed_ = _1.IsComsumed_;
		NeedItems_ = _1.NeedItems_.Clone();
		NeedCurrencyType_ = _1.NeedCurrencyType_;
		NeedCurrencyCount_ = _1.NeedCurrencyCount_;
		ItemDescStrKey_ = _1.ItemDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataRecipeInfo Clone()
	{
		return new ConfigDataRecipeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataRecipeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataRecipeInfo _1)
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
		if (ComposeDrop != _1.ComposeDrop)
		{
			return false;
		}
		if (IsComsumed != _1.IsComsumed)
		{
			return false;
		}
		if (!NeedItems_.Equals(_1.NeedItems_))
		{
			return false;
		}
		if (NeedCurrencyType != _1.NeedCurrencyType)
		{
			return false;
		}
		if (NeedCurrencyCount != _1.NeedCurrencyCount)
		{
			return false;
		}
		if (ItemDescStrKey != _1.ItemDescStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (ComposeDrop != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(ComposeDrop);
		}
		if (IsComsumed)
		{
			_1.WriteRawTag(32);
			_1.WriteBool(IsComsumed);
		}
		NeedItems_.WriteTo(_1, _repeated_NeedItems_codec);
		if (NeedCurrencyType != CurrencyType.CurrencyType_Unknow)
		{
			_1.WriteRawTag(48);
			_1.WriteEnum((int)NeedCurrencyType);
		}
		if (NeedCurrencyCount != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(NeedCurrencyCount);
		}
		if (ItemDescStrKey.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(ItemDescStrKey);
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
	public void MergeFrom(ConfigDataRecipeInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.ComposeDrop != 0)
		{
			ComposeDrop = _1.ComposeDrop;
		}
		if (_1.IsComsumed)
		{
			IsComsumed = _1.IsComsumed;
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
		if (_1.NeedCurrencyType != CurrencyType.CurrencyType_Unknow)
		{
			NeedCurrencyType = _1.NeedCurrencyType;
		}
		if (_1.NeedCurrencyCount != 0)
		{
			NeedCurrencyCount = _1.NeedCurrencyCount;
		}
		if (_1.ItemDescStrKey.Length != 0)
		{
			ItemDescStrKey = _1.ItemDescStrKey;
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
				ComposeDrop = _1.ReadInt32();
				break;
			case 32u:
				IsComsumed = _1.ReadBool();
				break;
			case 42u:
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
			case 48u:
				NeedCurrencyType_ = (CurrencyType)_1.ReadEnum();
				break;
			case 56u:
				NeedCurrencyCount = _1.ReadInt32();
				break;
			case 66u:
				ItemDescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
