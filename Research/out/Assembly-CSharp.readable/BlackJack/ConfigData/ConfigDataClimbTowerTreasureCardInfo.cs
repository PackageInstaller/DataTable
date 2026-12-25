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

	public string Name => ConfigDataUtils._0024Shb(NameStrKey);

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

	public string ItemDescript => ConfigDataUtils._0024Shb(ItemDescriptStrKey);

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

	public string StoryDescript => ConfigDataUtils._0024Shb(StoryDescriptStrKey);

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

	public string ItemDescriptTitle => ConfigDataUtils._0024Shb(ItemDescriptTitleStrKey);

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

	public string ItemDescriptDetail => ConfigDataUtils._0024Shb(ItemDescriptDetailStrKey);

	[DebuggerNonUserCode]
	public ConfigDataClimbTowerTreasureCardInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataClimbTowerTreasureCardInfo(ConfigDataClimbTowerTreasureCardInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		ActivityId_ = p1.ActivityId_;
		TreasureCardType_ = p1.TreasureCardType_;
		CharId_ = p1.CharId_.Clone();
		P1_ = p1.P1_;
		P2_ = p1.P2_;
		PropertiesList_ = p1.PropertiesList_.Clone();
		UnlockConds_ = p1.UnlockConds_.Clone();
		StackLimitCount_ = p1.StackLimitCount_;
		Rarity_ = p1.Rarity_;
		Icon_ = p1.Icon_;
		NameStrKey_ = p1.NameStrKey_;
		ItemDescriptStrKey_ = p1.ItemDescriptStrKey_;
		StoryDescriptStrKey_ = p1.StoryDescriptStrKey_;
		ItemDescriptTitleStrKey_ = p1.ItemDescriptTitleStrKey_;
		ItemDescriptDetailStrKey_ = p1.ItemDescriptDetailStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataClimbTowerTreasureCardInfo Clone()
	{
		return new ConfigDataClimbTowerTreasureCardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataClimbTowerTreasureCardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataClimbTowerTreasureCardInfo p1)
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
		if (ActivityId != p1.ActivityId)
		{
			return false;
		}
		if (TreasureCardType != p1.TreasureCardType)
		{
			return false;
		}
		if (!CharId_.Equals(p1.CharId_))
		{
			return false;
		}
		if (P1 != p1.P1)
		{
			return false;
		}
		if (P2 != p1.P2)
		{
			return false;
		}
		if (!PropertiesList_.Equals(p1.PropertiesList_))
		{
			return false;
		}
		if (!UnlockConds_.Equals(p1.UnlockConds_))
		{
			return false;
		}
		if (StackLimitCount != p1.StackLimitCount)
		{
			return false;
		}
		if (Rarity != p1.Rarity)
		{
			return false;
		}
		if (Icon != p1.Icon)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
		{
			return false;
		}
		if (ItemDescriptStrKey != p1.ItemDescriptStrKey)
		{
			return false;
		}
		if (StoryDescriptStrKey != p1.StoryDescriptStrKey)
		{
			return false;
		}
		if (ItemDescriptTitleStrKey != p1.ItemDescriptTitleStrKey)
		{
			return false;
		}
		if (ItemDescriptDetailStrKey != p1.ItemDescriptDetailStrKey)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (ActivityId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(ActivityId);
		}
		if (TreasureCardType != ClimbTowerTreasureCardType.ClimbTowerTreasureCardType_Unknow)
		{
			p1.WriteRawTag(32);
			p1.WriteEnum((int)TreasureCardType);
		}
		CharId_.WriteTo(p1, _repeated_CharId_codec);
		if (P1 != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(P1);
		}
		if (P2 != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(P2);
		}
		PropertiesList_.WriteTo(p1, _repeated_PropertiesList_codec);
		UnlockConds_.WriteTo(p1, _repeated_UnlockConds_codec);
		if (StackLimitCount != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(StackLimitCount);
		}
		if (Rarity != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(Rarity);
		}
		if (Icon.Length != 0)
		{
			p1.WriteRawTag(98);
			p1.WriteString(Icon);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(106);
			p1.WriteString(NameStrKey);
		}
		if (ItemDescriptStrKey.Length != 0)
		{
			p1.WriteRawTag(114);
			p1.WriteString(ItemDescriptStrKey);
		}
		if (StoryDescriptStrKey.Length != 0)
		{
			p1.WriteRawTag(122);
			p1.WriteString(StoryDescriptStrKey);
		}
		if (ItemDescriptTitleStrKey.Length != 0)
		{
			p1.WriteRawTag(130, 1);
			p1.WriteString(ItemDescriptTitleStrKey);
		}
		if (ItemDescriptDetailStrKey.Length != 0)
		{
			p1.WriteRawTag(138, 1);
			p1.WriteString(ItemDescriptDetailStrKey);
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
	public void MergeFrom(ConfigDataClimbTowerTreasureCardInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.ActivityId != 0)
		{
			ActivityId = p1.ActivityId;
		}
		if (p1.TreasureCardType != ClimbTowerTreasureCardType.ClimbTowerTreasureCardType_Unknow)
		{
			TreasureCardType = p1.TreasureCardType;
		}
		if (CharId_ == CommonFields.DefaultInts)
		{
			CharId_ = CommonFields.TempInts;
			CharId_.Add(p1.CharId_);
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
			CharId_.Add(p1.CharId_);
		}
		if (p1.P1 != 0)
		{
			P1 = p1.P1;
		}
		if (p1.P2 != 0)
		{
			P2 = p1.P2;
		}
		if (PropertiesList_ == CommonFields.DefaultCommonPropertyInfos)
		{
			PropertiesList_ = CommonFields.TempCommonPropertyInfos;
			PropertiesList_.Add(p1.PropertiesList_);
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
			PropertiesList_.Add(p1.PropertiesList_);
		}
		if (UnlockConds_ == CommonFields.DefaultInts)
		{
			UnlockConds_ = CommonFields.TempInts;
			UnlockConds_.Add(p1.UnlockConds_);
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
			UnlockConds_.Add(p1.UnlockConds_);
		}
		if (p1.StackLimitCount != 0)
		{
			StackLimitCount = p1.StackLimitCount;
		}
		if (p1.Rarity != 0)
		{
			Rarity = p1.Rarity;
		}
		if (p1.Icon.Length != 0)
		{
			Icon = p1.Icon;
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
		}
		if (p1.ItemDescriptStrKey.Length != 0)
		{
			ItemDescriptStrKey = p1.ItemDescriptStrKey;
		}
		if (p1.StoryDescriptStrKey.Length != 0)
		{
			StoryDescriptStrKey = p1.StoryDescriptStrKey;
		}
		if (p1.ItemDescriptTitleStrKey.Length != 0)
		{
			ItemDescriptTitleStrKey = p1.ItemDescriptTitleStrKey;
		}
		if (p1.ItemDescriptDetailStrKey.Length != 0)
		{
			ItemDescriptDetailStrKey = p1.ItemDescriptDetailStrKey;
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
				ActivityId = p1.ReadInt32();
				break;
			case 32u:
				TreasureCardType_ = (ClimbTowerTreasureCardType)p1.ReadEnum();
				break;
			case 40u:
			case 42u:
				if (CharId_ == CommonFields.DefaultInts)
				{
					CharId_ = CommonFields.TempInts;
					CharId_.AddEntriesFrom(p1, _repeated_CharId_codec);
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
					CharId_.AddEntriesFrom(p1, _repeated_CharId_codec);
				}
				break;
			case 48u:
				P1 = p1.ReadInt32();
				break;
			case 56u:
				P2 = p1.ReadInt32();
				break;
			case 66u:
				if (PropertiesList_ == CommonFields.DefaultCommonPropertyInfos)
				{
					PropertiesList_ = CommonFields.TempCommonPropertyInfos;
					PropertiesList_.AddEntriesFrom(p1, _repeated_PropertiesList_codec);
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
					PropertiesList_.AddEntriesFrom(p1, _repeated_PropertiesList_codec);
				}
				break;
			case 72u:
			case 74u:
				if (UnlockConds_ == CommonFields.DefaultInts)
				{
					UnlockConds_ = CommonFields.TempInts;
					UnlockConds_.AddEntriesFrom(p1, _repeated_UnlockConds_codec);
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
					UnlockConds_.AddEntriesFrom(p1, _repeated_UnlockConds_codec);
				}
				break;
			case 80u:
				StackLimitCount = p1.ReadInt32();
				break;
			case 88u:
				Rarity = p1.ReadInt32();
				break;
			case 98u:
				Icon = string.Intern(p1.ReadString());
				break;
			case 106u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 114u:
				ItemDescriptStrKey = string.Intern(p1.ReadString());
				break;
			case 122u:
				StoryDescriptStrKey = string.Intern(p1.ReadString());
				break;
			case 130u:
				ItemDescriptTitleStrKey = string.Intern(p1.ReadString());
				break;
			case 138u:
				ItemDescriptDetailStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
