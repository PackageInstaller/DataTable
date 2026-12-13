using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataClimbTowerTreasureCardInfo : IMessage<ConfigDataClimbTowerTreasureCardInfo>, IMessage, IEquatable<ConfigDataClimbTowerTreasureCardInfo>, IDeepCloneable<ConfigDataClimbTowerTreasureCardInfo>
{
	private static readonly MessageParser<ConfigDataClimbTowerTreasureCardInfo> _parser = new MessageParser<ConfigDataClimbTowerTreasureCardInfo>(() => new ConfigDataClimbTowerTreasureCardInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ActivityIdFieldNumber = 3;

	private int ActivityId_;

	public const int TreasureCardTypeFieldNumber = 4;

	private ClimbTowerTreasureCardType TreasureCardType_;

	public const int CharIdFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_CharId_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> CharId_ = CommonFields.DefaultInts;

	public const int P1FieldNumber = 6;

	private int P1_;

	public const int P2FieldNumber = 7;

	private int P2_;

	public const int PropertiesListFieldNumber = 8;

	private static readonly FieldCodec<CommonPropertyInfo> _repeated_PropertiesList_codec = FieldCodec.ForMessage(66u, CommonPropertyInfo.Parser);

	private RepeatedField<CommonPropertyInfo> PropertiesList_ = CommonFields.DefaultCommonPropertyInfos;

	public const int UnlockCondsFieldNumber = 9;

	private static readonly FieldCodec<int> _repeated_UnlockConds_codec = FieldCodec.ForInt32(74u);

	private RepeatedField<int> UnlockConds_ = CommonFields.DefaultInts;

	public const int StackLimitCountFieldNumber = 10;

	private int StackLimitCount_;

	public const int RarityFieldNumber = 11;

	private int Rarity_;

	public const int IconFieldNumber = 12;

	private string Icon_ = "";

	public const int NameStrKeyFieldNumber = 13;

	private string NameStrKey_ = "";

	public const int ItemDescriptStrKeyFieldNumber = 14;

	private string ItemDescriptStrKey_ = "";

	public const int StoryDescriptStrKeyFieldNumber = 15;

	private string StoryDescriptStrKey_ = "";

	public const int ItemDescriptTitleStrKeyFieldNumber = 16;

	private string ItemDescriptTitleStrKey_ = "";

	public const int ItemDescriptDetailStrKeyFieldNumber = 17;

	private string ItemDescriptDetailStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataClimbTowerTreasureCardInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataClimbTowerTreasureCardInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int ActivityId
	{
		get
		{
			return ActivityId_;
		}
		set
		{
			ActivityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ClimbTowerTreasureCardType TreasureCardType
	{
		get
		{
			return TreasureCardType_;
		}
		set
		{
			TreasureCardType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> CharId => CharId_;

	[DebuggerNonUserCode]
	public int P1
	{
		get
		{
			return P1_;
		}
		set
		{
			P1_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int P2
	{
		get
		{
			return P2_;
		}
		set
		{
			P2_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<CommonPropertyInfo> PropertiesList => PropertiesList_;

	[DebuggerNonUserCode]
	public RepeatedField<int> UnlockConds => UnlockConds_;

	[DebuggerNonUserCode]
	public int StackLimitCount
	{
		get
		{
			return StackLimitCount_;
		}
		set
		{
			StackLimitCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Rarity
	{
		get
		{
			return Rarity_;
		}
		set
		{
			Rarity_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string Icon
	{
		get
		{
			return Icon_;
		}
		set
		{
			Icon_ = ProtoPreconditions.CheckNotNull(value, "value");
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

	public string Name => ConfigDataUtils._0024MGb(NameStrKey);

	[DebuggerNonUserCode]
	public string ItemDescriptStrKey
	{
		get
		{
			return ItemDescriptStrKey_;
		}
		set
		{
			ItemDescriptStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string ItemDescript => ConfigDataUtils._0024MGb(ItemDescriptStrKey);

	[DebuggerNonUserCode]
	public string StoryDescriptStrKey
	{
		get
		{
			return StoryDescriptStrKey_;
		}
		set
		{
			StoryDescriptStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string StoryDescript => ConfigDataUtils._0024MGb(StoryDescriptStrKey);

	[DebuggerNonUserCode]
	public string ItemDescriptTitleStrKey
	{
		get
		{
			return ItemDescriptTitleStrKey_;
		}
		set
		{
			ItemDescriptTitleStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string ItemDescriptTitle => ConfigDataUtils._0024MGb(ItemDescriptTitleStrKey);

	[DebuggerNonUserCode]
	public string ItemDescriptDetailStrKey
	{
		get
		{
			return ItemDescriptDetailStrKey_;
		}
		set
		{
			ItemDescriptDetailStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string ItemDescriptDetail => ConfigDataUtils._0024MGb(ItemDescriptDetailStrKey);

	[DebuggerNonUserCode]
	public ConfigDataClimbTowerTreasureCardInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataClimbTowerTreasureCardInfo(ConfigDataClimbTowerTreasureCardInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		ActivityId_ = _1.ActivityId_;
		TreasureCardType_ = _1.TreasureCardType_;
		CharId_ = _1.CharId_.Clone();
		P1_ = _1.P1_;
		P2_ = _1.P2_;
		PropertiesList_ = _1.PropertiesList_.Clone();
		UnlockConds_ = _1.UnlockConds_.Clone();
		StackLimitCount_ = _1.StackLimitCount_;
		Rarity_ = _1.Rarity_;
		Icon_ = _1.Icon_;
		NameStrKey_ = _1.NameStrKey_;
		ItemDescriptStrKey_ = _1.ItemDescriptStrKey_;
		StoryDescriptStrKey_ = _1.StoryDescriptStrKey_;
		ItemDescriptTitleStrKey_ = _1.ItemDescriptTitleStrKey_;
		ItemDescriptDetailStrKey_ = _1.ItemDescriptDetailStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataClimbTowerTreasureCardInfo Clone()
	{
		return new ConfigDataClimbTowerTreasureCardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataClimbTowerTreasureCardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataClimbTowerTreasureCardInfo _1)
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
		if (ActivityId != _1.ActivityId)
		{
			return false;
		}
		if (TreasureCardType != _1.TreasureCardType)
		{
			return false;
		}
		if (!CharId_.Equals(_1.CharId_))
		{
			return false;
		}
		if (P1 != _1.P1)
		{
			return false;
		}
		if (P2 != _1.P2)
		{
			return false;
		}
		if (!PropertiesList_.Equals(_1.PropertiesList_))
		{
			return false;
		}
		if (!UnlockConds_.Equals(_1.UnlockConds_))
		{
			return false;
		}
		if (StackLimitCount != _1.StackLimitCount)
		{
			return false;
		}
		if (Rarity != _1.Rarity)
		{
			return false;
		}
		if (Icon != _1.Icon)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
		{
			return false;
		}
		if (ItemDescriptStrKey != _1.ItemDescriptStrKey)
		{
			return false;
		}
		if (StoryDescriptStrKey != _1.StoryDescriptStrKey)
		{
			return false;
		}
		if (ItemDescriptTitleStrKey != _1.ItemDescriptTitleStrKey)
		{
			return false;
		}
		if (ItemDescriptDetailStrKey != _1.ItemDescriptDetailStrKey)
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
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
		}
		if (TreasureCardType != ClimbTowerTreasureCardType.ClimbTowerTreasureCardType_Unknow)
		{
			num ^= TreasureCardType.GetHashCode();
		}
		num ^= CharId_.GetHashCode();
		if (P1 != 0)
		{
			num ^= P1.GetHashCode();
		}
		if (P2 != 0)
		{
			num ^= P2.GetHashCode();
		}
		num ^= PropertiesList_.GetHashCode();
		num ^= UnlockConds_.GetHashCode();
		if (StackLimitCount != 0)
		{
			num ^= StackLimitCount.GetHashCode();
		}
		if (Rarity != 0)
		{
			num ^= Rarity.GetHashCode();
		}
		if (Icon.Length != 0)
		{
			num ^= Icon.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (ItemDescriptStrKey.Length != 0)
		{
			num ^= ItemDescriptStrKey.GetHashCode();
		}
		if (StoryDescriptStrKey.Length != 0)
		{
			num ^= StoryDescriptStrKey.GetHashCode();
		}
		if (ItemDescriptTitleStrKey.Length != 0)
		{
			num ^= ItemDescriptTitleStrKey.GetHashCode();
		}
		if (ItemDescriptDetailStrKey.Length != 0)
		{
			num ^= ItemDescriptDetailStrKey.GetHashCode();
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
		if (ActivityId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(ActivityId);
		}
		if (TreasureCardType != ClimbTowerTreasureCardType.ClimbTowerTreasureCardType_Unknow)
		{
			_1.WriteRawTag(32);
			_1.WriteEnum((int)TreasureCardType);
		}
		CharId_.WriteTo(_1, _repeated_CharId_codec);
		if (P1 != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(P1);
		}
		if (P2 != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(P2);
		}
		PropertiesList_.WriteTo(_1, _repeated_PropertiesList_codec);
		UnlockConds_.WriteTo(_1, _repeated_UnlockConds_codec);
		if (StackLimitCount != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(StackLimitCount);
		}
		if (Rarity != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(Rarity);
		}
		if (Icon.Length != 0)
		{
			_1.WriteRawTag(98);
			_1.WriteString(Icon);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(106);
			_1.WriteString(NameStrKey);
		}
		if (ItemDescriptStrKey.Length != 0)
		{
			_1.WriteRawTag(114);
			_1.WriteString(ItemDescriptStrKey);
		}
		if (StoryDescriptStrKey.Length != 0)
		{
			_1.WriteRawTag(122);
			_1.WriteString(StoryDescriptStrKey);
		}
		if (ItemDescriptTitleStrKey.Length != 0)
		{
			_1.WriteRawTag(130, 1);
			_1.WriteString(ItemDescriptTitleStrKey);
		}
		if (ItemDescriptDetailStrKey.Length != 0)
		{
			_1.WriteRawTag(138, 1);
			_1.WriteString(ItemDescriptDetailStrKey);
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
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		if (TreasureCardType != ClimbTowerTreasureCardType.ClimbTowerTreasureCardType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)TreasureCardType);
		}
		num += CharId_.CalculateSize(_repeated_CharId_codec);
		if (P1 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(P1);
		}
		if (P2 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(P2);
		}
		num += PropertiesList_.CalculateSize(_repeated_PropertiesList_codec);
		num += UnlockConds_.CalculateSize(_repeated_UnlockConds_codec);
		if (StackLimitCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StackLimitCount);
		}
		if (Rarity != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Rarity);
		}
		if (Icon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Icon);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (ItemDescriptStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ItemDescriptStrKey);
		}
		if (StoryDescriptStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(StoryDescriptStrKey);
		}
		if (ItemDescriptTitleStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(ItemDescriptTitleStrKey);
		}
		if (ItemDescriptDetailStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(ItemDescriptDetailStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataClimbTowerTreasureCardInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.ActivityId != 0)
		{
			ActivityId = _1.ActivityId;
		}
		if (_1.TreasureCardType != ClimbTowerTreasureCardType.ClimbTowerTreasureCardType_Unknow)
		{
			TreasureCardType = _1.TreasureCardType;
		}
		if (CharId_ == CommonFields.DefaultInts)
		{
			CharId_ = CommonFields.TempInts;
			CharId_.Add(_1.CharId_);
			if (CharId_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				CharId_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			CharId_.Add(_1.CharId_);
		}
		if (_1.P1 != 0)
		{
			P1 = _1.P1;
		}
		if (_1.P2 != 0)
		{
			P2 = _1.P2;
		}
		if (PropertiesList_ == CommonFields.DefaultCommonPropertyInfos)
		{
			PropertiesList_ = CommonFields.TempCommonPropertyInfos;
			PropertiesList_.Add(_1.PropertiesList_);
			if (PropertiesList_.Count != 0)
			{
				CommonFields.TempCommonPropertyInfos = new RepeatedField<CommonPropertyInfo>();
			}
			else
			{
				PropertiesList_ = CommonFields.DefaultCommonPropertyInfos;
			}
		}
		else
		{
			PropertiesList_.Add(_1.PropertiesList_);
		}
		if (UnlockConds_ == CommonFields.DefaultInts)
		{
			UnlockConds_ = CommonFields.TempInts;
			UnlockConds_.Add(_1.UnlockConds_);
			if (UnlockConds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				UnlockConds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			UnlockConds_.Add(_1.UnlockConds_);
		}
		if (_1.StackLimitCount != 0)
		{
			StackLimitCount = _1.StackLimitCount;
		}
		if (_1.Rarity != 0)
		{
			Rarity = _1.Rarity;
		}
		if (_1.Icon.Length != 0)
		{
			Icon = _1.Icon;
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
		}
		if (_1.ItemDescriptStrKey.Length != 0)
		{
			ItemDescriptStrKey = _1.ItemDescriptStrKey;
		}
		if (_1.StoryDescriptStrKey.Length != 0)
		{
			StoryDescriptStrKey = _1.StoryDescriptStrKey;
		}
		if (_1.ItemDescriptTitleStrKey.Length != 0)
		{
			ItemDescriptTitleStrKey = _1.ItemDescriptTitleStrKey;
		}
		if (_1.ItemDescriptDetailStrKey.Length != 0)
		{
			ItemDescriptDetailStrKey = _1.ItemDescriptDetailStrKey;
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
				ActivityId = _1.ReadInt32();
				break;
			case 32u:
				TreasureCardType_ = (ClimbTowerTreasureCardType)_1.ReadEnum();
				break;
			case 40u:
			case 42u:
				if (CharId_ == CommonFields.DefaultInts)
				{
					CharId_ = CommonFields.TempInts;
					CharId_.AddEntriesFrom(_1, _repeated_CharId_codec);
					if (CharId_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						CharId_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					CharId_.AddEntriesFrom(_1, _repeated_CharId_codec);
				}
				break;
			case 48u:
				P1 = _1.ReadInt32();
				break;
			case 56u:
				P2 = _1.ReadInt32();
				break;
			case 66u:
				if (PropertiesList_ == CommonFields.DefaultCommonPropertyInfos)
				{
					PropertiesList_ = CommonFields.TempCommonPropertyInfos;
					PropertiesList_.AddEntriesFrom(_1, _repeated_PropertiesList_codec);
					if (PropertiesList_.Count != 0)
					{
						CommonFields.TempCommonPropertyInfos = new RepeatedField<CommonPropertyInfo>();
					}
					else
					{
						PropertiesList_ = CommonFields.DefaultCommonPropertyInfos;
					}
				}
				else
				{
					PropertiesList_.AddEntriesFrom(_1, _repeated_PropertiesList_codec);
				}
				break;
			case 72u:
			case 74u:
				if (UnlockConds_ == CommonFields.DefaultInts)
				{
					UnlockConds_ = CommonFields.TempInts;
					UnlockConds_.AddEntriesFrom(_1, _repeated_UnlockConds_codec);
					if (UnlockConds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						UnlockConds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					UnlockConds_.AddEntriesFrom(_1, _repeated_UnlockConds_codec);
				}
				break;
			case 80u:
				StackLimitCount = _1.ReadInt32();
				break;
			case 88u:
				Rarity = _1.ReadInt32();
				break;
			case 98u:
				Icon = string.Intern(_1.ReadString());
				break;
			case 106u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 114u:
				ItemDescriptStrKey = string.Intern(_1.ReadString());
				break;
			case 122u:
				StoryDescriptStrKey = string.Intern(_1.ReadString());
				break;
			case 130u:
				ItemDescriptTitleStrKey = string.Intern(_1.ReadString());
				break;
			case 138u:
				ItemDescriptDetailStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
