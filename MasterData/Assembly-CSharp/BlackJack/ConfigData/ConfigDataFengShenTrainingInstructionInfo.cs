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

	private static readonly FieldCodec<FengShenTrainingInstructionTag> _repeated_Tags_codec = FieldCodec.ForEnum(34u, (FengShenTrainingInstructionTag result) => (int)result, (int result) => (FengShenTrainingInstructionTag)result);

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

	public string Name => ConfigDataUtils._0024MGb(NameStrKey);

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

	public string Desc => ConfigDataUtils._0024MGb(DescStrKey);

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

	public string RecordDesc => ConfigDataUtils._0024MGb(RecordDescKey);

	[DebuggerNonUserCode]
	public ConfigDataFengShenTrainingInstructionInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataFengShenTrainingInstructionInfo(ConfigDataFengShenTrainingInstructionInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Type_ = _1.Type_;
		Tags_ = _1.Tags_.Clone();
		PropertyValueList_ = _1.PropertyValueList_.Clone();
		NextLevel_ = _1.NextLevel_;
		UpgradeCostGold_ = _1.UpgradeCostGold_;
		TrainingCostMorale_ = _1.TrainingCostMorale_;
		Level_ = _1.Level_;
		Icon_ = _1.Icon_;
		RecordTime_ = _1.RecordTime_;
		RecordIcon_ = _1.RecordIcon_;
		NameStrKey_ = _1.NameStrKey_;
		DescStrKey_ = _1.DescStrKey_;
		RecordDescKey_ = _1.RecordDescKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFengShenTrainingInstructionInfo Clone()
	{
		return new ConfigDataFengShenTrainingInstructionInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataFengShenTrainingInstructionInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFengShenTrainingInstructionInfo _1)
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
		if (Type != _1.Type)
		{
			return false;
		}
		if (!Tags_.Equals(_1.Tags_))
		{
			return false;
		}
		if (!PropertyValueList_.Equals(_1.PropertyValueList_))
		{
			return false;
		}
		if (NextLevel != _1.NextLevel)
		{
			return false;
		}
		if (UpgradeCostGold != _1.UpgradeCostGold)
		{
			return false;
		}
		if (TrainingCostMorale != _1.TrainingCostMorale)
		{
			return false;
		}
		if (Level != _1.Level)
		{
			return false;
		}
		if (Icon != _1.Icon)
		{
			return false;
		}
		if (RecordTime != _1.RecordTime)
		{
			return false;
		}
		if (RecordIcon != _1.RecordIcon)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
		{
			return false;
		}
		if (DescStrKey != _1.DescStrKey)
		{
			return false;
		}
		if (RecordDescKey != _1.RecordDescKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (Type != FengShenTrainingInstructionType.FengShenTrainingInstructionType_None)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)Type);
		}
		Tags_.WriteTo(_1, _repeated_Tags_codec);
		PropertyValueList_.WriteTo(_1, _repeated_PropertyValueList_codec);
		if (NextLevel != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(NextLevel);
		}
		if (UpgradeCostGold != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(UpgradeCostGold);
		}
		if (TrainingCostMorale != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(TrainingCostMorale);
		}
		if (Level != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(Level);
		}
		if (Icon.Length != 0)
		{
			_1.WriteRawTag(82);
			_1.WriteString(Icon);
		}
		if (RecordTime != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(RecordTime);
		}
		if (RecordIcon.Length != 0)
		{
			_1.WriteRawTag(98);
			_1.WriteString(RecordIcon);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(106);
			_1.WriteString(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			_1.WriteRawTag(114);
			_1.WriteString(DescStrKey);
		}
		if (RecordDescKey.Length != 0)
		{
			_1.WriteRawTag(122);
			_1.WriteString(RecordDescKey);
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
	public void MergeFrom(ConfigDataFengShenTrainingInstructionInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.Type != FengShenTrainingInstructionType.FengShenTrainingInstructionType_None)
		{
			Type = _1.Type;
		}
		if (Tags_ == CommonFields.DefaultFengShenTrainingInstructionTags)
		{
			Tags_ = CommonFields.TempFengShenTrainingInstructionTags;
			Tags_.Add(_1.Tags_);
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
			Tags_.Add(_1.Tags_);
		}
		if (PropertyValueList_ == CommonFields.DefaultFengShenTrainingPropertyInfos)
		{
			PropertyValueList_ = CommonFields.TempFengShenTrainingPropertyInfos;
			PropertyValueList_.Add(_1.PropertyValueList_);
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
			PropertyValueList_.Add(_1.PropertyValueList_);
		}
		if (_1.NextLevel != 0)
		{
			NextLevel = _1.NextLevel;
		}
		if (_1.UpgradeCostGold != 0)
		{
			UpgradeCostGold = _1.UpgradeCostGold;
		}
		if (_1.TrainingCostMorale != 0)
		{
			TrainingCostMorale = _1.TrainingCostMorale;
		}
		if (_1.Level != 0)
		{
			Level = _1.Level;
		}
		if (_1.Icon.Length != 0)
		{
			Icon = _1.Icon;
		}
		if (_1.RecordTime != 0)
		{
			RecordTime = _1.RecordTime;
		}
		if (_1.RecordIcon.Length != 0)
		{
			RecordIcon = _1.RecordIcon;
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
		}
		if (_1.DescStrKey.Length != 0)
		{
			DescStrKey = _1.DescStrKey;
		}
		if (_1.RecordDescKey.Length != 0)
		{
			RecordDescKey = _1.RecordDescKey;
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
				Type_ = (FengShenTrainingInstructionType)_1.ReadEnum();
				break;
			case 32u:
			case 34u:
				if (Tags_ == CommonFields.DefaultFengShenTrainingInstructionTags)
				{
					Tags_ = CommonFields.TempFengShenTrainingInstructionTags;
					Tags_.AddEntriesFrom(_1, _repeated_Tags_codec);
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
					Tags_.AddEntriesFrom(_1, _repeated_Tags_codec);
				}
				break;
			case 42u:
				if (PropertyValueList_ == CommonFields.DefaultFengShenTrainingPropertyInfos)
				{
					PropertyValueList_ = CommonFields.TempFengShenTrainingPropertyInfos;
					PropertyValueList_.AddEntriesFrom(_1, _repeated_PropertyValueList_codec);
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
					PropertyValueList_.AddEntriesFrom(_1, _repeated_PropertyValueList_codec);
				}
				break;
			case 48u:
				NextLevel = _1.ReadInt32();
				break;
			case 56u:
				UpgradeCostGold = _1.ReadInt32();
				break;
			case 64u:
				TrainingCostMorale = _1.ReadInt32();
				break;
			case 72u:
				Level = _1.ReadInt32();
				break;
			case 82u:
				Icon = string.Intern(_1.ReadString());
				break;
			case 88u:
				RecordTime = _1.ReadInt32();
				break;
			case 98u:
				RecordIcon = string.Intern(_1.ReadString());
				break;
			case 106u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 114u:
				DescStrKey = string.Intern(_1.ReadString());
				break;
			case 122u:
				RecordDescKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
