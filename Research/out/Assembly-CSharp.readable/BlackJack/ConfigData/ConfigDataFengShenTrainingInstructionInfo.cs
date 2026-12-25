using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataFengShenTrainingInstructionInfo : IMessage<ConfigDataFengShenTrainingInstructionInfo>, IMessage, IEquatable<ConfigDataFengShenTrainingInstructionInfo>, IDeepCloneable<ConfigDataFengShenTrainingInstructionInfo>
{
	private static readonly MessageParser<ConfigDataFengShenTrainingInstructionInfo> _parser = new MessageParser<ConfigDataFengShenTrainingInstructionInfo>(() => new ConfigDataFengShenTrainingInstructionInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int TypeFieldNumber = 3;

	private FengShenTrainingInstructionType Type_;

	public const int TagsFieldNumber = 4;

	private static readonly FieldCodec<FengShenTrainingInstructionTag> _repeated_Tags_codec = FieldCodec.ForEnum(34u, (FengShenTrainingInstructionTag p1) => (int)p1, (int p1) => (FengShenTrainingInstructionTag)p1);

	private RepeatedField<FengShenTrainingInstructionTag> Tags_ = CommonFields.DefaultFengShenTrainingInstructionTags;

	public const int PropertyValueListFieldNumber = 5;

	private static readonly FieldCodec<FengShenTrainingPropertyInfo> _repeated_PropertyValueList_codec = FieldCodec.ForMessage(42u, FengShenTrainingPropertyInfo.Parser);

	private RepeatedField<FengShenTrainingPropertyInfo> PropertyValueList_ = CommonFields.DefaultFengShenTrainingPropertyInfos;

	public const int NextLevelFieldNumber = 6;

	private int NextLevel_;

	public const int UpgradeCostGoldFieldNumber = 7;

	private int UpgradeCostGold_;

	public const int TrainingCostMoraleFieldNumber = 8;

	private int TrainingCostMorale_;

	public const int LevelFieldNumber = 9;

	private int Level_;

	public const int IconFieldNumber = 10;

	private string Icon_ = "";

	public const int RecordTimeFieldNumber = 11;

	private int RecordTime_;

	public const int RecordIconFieldNumber = 12;

	private string RecordIcon_ = "";

	public const int NameStrKeyFieldNumber = 13;

	private string NameStrKey_ = "";

	public const int DescStrKeyFieldNumber = 14;

	private string DescStrKey_ = "";

	public const int RecordDescKeyFieldNumber = 15;

	private string RecordDescKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataFengShenTrainingInstructionInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataFengShenTrainingInstructionInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public FengShenTrainingInstructionType Type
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
	public RepeatedField<FengShenTrainingInstructionTag> Tags => Tags_;

	[DebuggerNonUserCode]
	public RepeatedField<FengShenTrainingPropertyInfo> PropertyValueList => PropertyValueList_;

	[DebuggerNonUserCode]
	public int NextLevel
	{
		get
		{
			return NextLevel_;
		}
		set
		{
			NextLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int UpgradeCostGold
	{
		get
		{
			return UpgradeCostGold_;
		}
		set
		{
			UpgradeCostGold_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TrainingCostMorale
	{
		get
		{
			return TrainingCostMorale_;
		}
		set
		{
			TrainingCostMorale_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Level
	{
		get
		{
			return Level_;
		}
		set
		{
			Level_ = value;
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
	public int RecordTime
	{
		get
		{
			return RecordTime_;
		}
		set
		{
			RecordTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string RecordIcon
	{
		get
		{
			return RecordIcon_;
		}
		set
		{
			RecordIcon_ = ProtoPreconditions.CheckNotNull(value, "value");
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
	public string DescStrKey
	{
		get
		{
			return DescStrKey_;
		}
		set
		{
			DescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Desc => ConfigDataUtils._0024Shb(DescStrKey);

	[DebuggerNonUserCode]
	public string RecordDescKey
	{
		get
		{
			return RecordDescKey_;
		}
		set
		{
			RecordDescKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string RecordDesc => ConfigDataUtils._0024Shb(RecordDescKey);

	[DebuggerNonUserCode]
	public ConfigDataFengShenTrainingInstructionInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataFengShenTrainingInstructionInfo(ConfigDataFengShenTrainingInstructionInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Type_ = p1.Type_;
		Tags_ = p1.Tags_.Clone();
		PropertyValueList_ = p1.PropertyValueList_.Clone();
		NextLevel_ = p1.NextLevel_;
		UpgradeCostGold_ = p1.UpgradeCostGold_;
		TrainingCostMorale_ = p1.TrainingCostMorale_;
		Level_ = p1.Level_;
		Icon_ = p1.Icon_;
		RecordTime_ = p1.RecordTime_;
		RecordIcon_ = p1.RecordIcon_;
		NameStrKey_ = p1.NameStrKey_;
		DescStrKey_ = p1.DescStrKey_;
		RecordDescKey_ = p1.RecordDescKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFengShenTrainingInstructionInfo Clone()
	{
		return new ConfigDataFengShenTrainingInstructionInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataFengShenTrainingInstructionInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFengShenTrainingInstructionInfo p1)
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
		if (Type != p1.Type)
		{
			return false;
		}
		if (!Tags_.Equals(p1.Tags_))
		{
			return false;
		}
		if (!PropertyValueList_.Equals(p1.PropertyValueList_))
		{
			return false;
		}
		if (NextLevel != p1.NextLevel)
		{
			return false;
		}
		if (UpgradeCostGold != p1.UpgradeCostGold)
		{
			return false;
		}
		if (TrainingCostMorale != p1.TrainingCostMorale)
		{
			return false;
		}
		if (Level != p1.Level)
		{
			return false;
		}
		if (Icon != p1.Icon)
		{
			return false;
		}
		if (RecordTime != p1.RecordTime)
		{
			return false;
		}
		if (RecordIcon != p1.RecordIcon)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
		{
			return false;
		}
		if (DescStrKey != p1.DescStrKey)
		{
			return false;
		}
		if (RecordDescKey != p1.RecordDescKey)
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
		if (Type != FengShenTrainingInstructionType.FengShenTrainingInstructionType_None)
		{
			num ^= Type.GetHashCode();
		}
		num ^= Tags_.GetHashCode();
		num ^= PropertyValueList_.GetHashCode();
		if (NextLevel != 0)
		{
			num ^= NextLevel.GetHashCode();
		}
		if (UpgradeCostGold != 0)
		{
			num ^= UpgradeCostGold.GetHashCode();
		}
		if (TrainingCostMorale != 0)
		{
			num ^= TrainingCostMorale.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (Icon.Length != 0)
		{
			num ^= Icon.GetHashCode();
		}
		if (RecordTime != 0)
		{
			num ^= RecordTime.GetHashCode();
		}
		if (RecordIcon.Length != 0)
		{
			num ^= RecordIcon.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (DescStrKey.Length != 0)
		{
			num ^= DescStrKey.GetHashCode();
		}
		if (RecordDescKey.Length != 0)
		{
			num ^= RecordDescKey.GetHashCode();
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
		if (Type != FengShenTrainingInstructionType.FengShenTrainingInstructionType_None)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)Type);
		}
		Tags_.WriteTo(p1, _repeated_Tags_codec);
		PropertyValueList_.WriteTo(p1, _repeated_PropertyValueList_codec);
		if (NextLevel != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(NextLevel);
		}
		if (UpgradeCostGold != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(UpgradeCostGold);
		}
		if (TrainingCostMorale != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(TrainingCostMorale);
		}
		if (Level != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(Level);
		}
		if (Icon.Length != 0)
		{
			p1.WriteRawTag(82);
			p1.WriteString(Icon);
		}
		if (RecordTime != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(RecordTime);
		}
		if (RecordIcon.Length != 0)
		{
			p1.WriteRawTag(98);
			p1.WriteString(RecordIcon);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(106);
			p1.WriteString(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			p1.WriteRawTag(114);
			p1.WriteString(DescStrKey);
		}
		if (RecordDescKey.Length != 0)
		{
			p1.WriteRawTag(122);
			p1.WriteString(RecordDescKey);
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
		if (Type != FengShenTrainingInstructionType.FengShenTrainingInstructionType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Type);
		}
		num += Tags_.CalculateSize(_repeated_Tags_codec);
		num += PropertyValueList_.CalculateSize(_repeated_PropertyValueList_codec);
		if (NextLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NextLevel);
		}
		if (UpgradeCostGold != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UpgradeCostGold);
		}
		if (TrainingCostMorale != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TrainingCostMorale);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (Icon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Icon);
		}
		if (RecordTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RecordTime);
		}
		if (RecordIcon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(RecordIcon);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescStrKey);
		}
		if (RecordDescKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(RecordDescKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataFengShenTrainingInstructionInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.Type != FengShenTrainingInstructionType.FengShenTrainingInstructionType_None)
		{
			Type = p1.Type;
		}
		if (Tags_ == CommonFields.DefaultFengShenTrainingInstructionTags)
		{
			Tags_ = CommonFields.TempFengShenTrainingInstructionTags;
			Tags_.Add(p1.Tags_);
			if (Tags_.Count != 0)
			{
				CommonFields.TempFengShenTrainingInstructionTags = new RepeatedField<FengShenTrainingInstructionTag>();
			}
			else
			{
				Tags_ = CommonFields.DefaultFengShenTrainingInstructionTags;
			}
		}
		else
		{
			Tags_.Add(p1.Tags_);
		}
		if (PropertyValueList_ == CommonFields.DefaultFengShenTrainingPropertyInfos)
		{
			PropertyValueList_ = CommonFields.TempFengShenTrainingPropertyInfos;
			PropertyValueList_.Add(p1.PropertyValueList_);
			if (PropertyValueList_.Count != 0)
			{
				CommonFields.TempFengShenTrainingPropertyInfos = new RepeatedField<FengShenTrainingPropertyInfo>();
			}
			else
			{
				PropertyValueList_ = CommonFields.DefaultFengShenTrainingPropertyInfos;
			}
		}
		else
		{
			PropertyValueList_.Add(p1.PropertyValueList_);
		}
		if (p1.NextLevel != 0)
		{
			NextLevel = p1.NextLevel;
		}
		if (p1.UpgradeCostGold != 0)
		{
			UpgradeCostGold = p1.UpgradeCostGold;
		}
		if (p1.TrainingCostMorale != 0)
		{
			TrainingCostMorale = p1.TrainingCostMorale;
		}
		if (p1.Level != 0)
		{
			Level = p1.Level;
		}
		if (p1.Icon.Length != 0)
		{
			Icon = p1.Icon;
		}
		if (p1.RecordTime != 0)
		{
			RecordTime = p1.RecordTime;
		}
		if (p1.RecordIcon.Length != 0)
		{
			RecordIcon = p1.RecordIcon;
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
		}
		if (p1.DescStrKey.Length != 0)
		{
			DescStrKey = p1.DescStrKey;
		}
		if (p1.RecordDescKey.Length != 0)
		{
			RecordDescKey = p1.RecordDescKey;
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
				Type_ = (FengShenTrainingInstructionType)p1.ReadEnum();
				break;
			case 32u:
			case 34u:
				if (Tags_ == CommonFields.DefaultFengShenTrainingInstructionTags)
				{
					Tags_ = CommonFields.TempFengShenTrainingInstructionTags;
					Tags_.AddEntriesFrom(p1, _repeated_Tags_codec);
					if (Tags_.Count != 0)
					{
						CommonFields.TempFengShenTrainingInstructionTags = new RepeatedField<FengShenTrainingInstructionTag>();
					}
					else
					{
						Tags_ = CommonFields.DefaultFengShenTrainingInstructionTags;
					}
				}
				else
				{
					Tags_.AddEntriesFrom(p1, _repeated_Tags_codec);
				}
				break;
			case 42u:
				if (PropertyValueList_ == CommonFields.DefaultFengShenTrainingPropertyInfos)
				{
					PropertyValueList_ = CommonFields.TempFengShenTrainingPropertyInfos;
					PropertyValueList_.AddEntriesFrom(p1, _repeated_PropertyValueList_codec);
					if (PropertyValueList_.Count != 0)
					{
						CommonFields.TempFengShenTrainingPropertyInfos = new RepeatedField<FengShenTrainingPropertyInfo>();
					}
					else
					{
						PropertyValueList_ = CommonFields.DefaultFengShenTrainingPropertyInfos;
					}
				}
				else
				{
					PropertyValueList_.AddEntriesFrom(p1, _repeated_PropertyValueList_codec);
				}
				break;
			case 48u:
				NextLevel = p1.ReadInt32();
				break;
			case 56u:
				UpgradeCostGold = p1.ReadInt32();
				break;
			case 64u:
				TrainingCostMorale = p1.ReadInt32();
				break;
			case 72u:
				Level = p1.ReadInt32();
				break;
			case 82u:
				Icon = string.Intern(p1.ReadString());
				break;
			case 88u:
				RecordTime = p1.ReadInt32();
				break;
			case 98u:
				RecordIcon = string.Intern(p1.ReadString());
				break;
			case 106u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 114u:
				DescStrKey = string.Intern(p1.ReadString());
				break;
			case 122u:
				RecordDescKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
