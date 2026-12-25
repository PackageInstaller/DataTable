using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataGDTribulationTreasureInfo : IMessage<ConfigDataGDTribulationTreasureInfo>, IMessage, IEquatable<ConfigDataGDTribulationTreasureInfo>, IDeepCloneable<ConfigDataGDTribulationTreasureInfo>
{
	private static readonly MessageParser<ConfigDataGDTribulationTreasureInfo> _parser = new MessageParser<ConfigDataGDTribulationTreasureInfo>(() => new ConfigDataGDTribulationTreasureInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int LimitCareersFieldNumber = 3;

	private static readonly FieldCodec<CareerType> _repeated_LimitCareers_codec = FieldCodec.ForEnum(26u, (CareerType p1) => (int)p1, (int p1) => (CareerType)p1);

	private RepeatedField<CareerType> LimitCareers_ = CommonFields.DefaultCareerTypes;

	public const int LimitAchievementIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_LimitAchievementIds_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> LimitAchievementIds_ = CommonFields.DefaultInts;

	public const int LimitLevelIdFieldNumber = 5;

	private int LimitLevelId_;

	public const int EquipNeedSpFieldNumber = 6;

	private int EquipNeedSp_;

	public const int EffectTypeFieldNumber = 7;

	private GDTribulationTreasureEffectType EffectType_;

	public const int BuffIdFieldNumber = 8;

	private int BuffId_;

	public const int DayFieldNumber = 9;

	private int Day_;

	public const int IconFieldNumber = 10;

	private string Icon_ = "";

	public const int TreasureNameStrKeyFieldNumber = 11;

	private string TreasureNameStrKey_ = "";

	public const int TreasureDescStrKeyFieldNumber = 12;

	private string TreasureDescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataGDTribulationTreasureInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataGDTribulationTreasureInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<CareerType> LimitCareers => LimitCareers_;

	[DebuggerNonUserCode]
	public RepeatedField<int> LimitAchievementIds => LimitAchievementIds_;

	[DebuggerNonUserCode]
	public int LimitLevelId
	{
		get
		{
			return LimitLevelId_;
		}
		set
		{
			LimitLevelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EquipNeedSp
	{
		get
		{
			return EquipNeedSp_;
		}
		set
		{
			EquipNeedSp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public GDTribulationTreasureEffectType EffectType
	{
		get
		{
			return EffectType_;
		}
		set
		{
			EffectType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BuffId
	{
		get
		{
			return BuffId_;
		}
		set
		{
			BuffId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Day
	{
		get
		{
			return Day_;
		}
		set
		{
			Day_ = value;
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
	public string TreasureNameStrKey
	{
		get
		{
			return TreasureNameStrKey_;
		}
		set
		{
			TreasureNameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string TreasureName => ConfigDataUtils._0024Shb(TreasureNameStrKey);

	[DebuggerNonUserCode]
	public string TreasureDescStrKey
	{
		get
		{
			return TreasureDescStrKey_;
		}
		set
		{
			TreasureDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string TreasureDesc => ConfigDataUtils._0024Shb(TreasureDescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataGDTribulationTreasureInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataGDTribulationTreasureInfo(ConfigDataGDTribulationTreasureInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		LimitCareers_ = p1.LimitCareers_.Clone();
		LimitAchievementIds_ = p1.LimitAchievementIds_.Clone();
		LimitLevelId_ = p1.LimitLevelId_;
		EquipNeedSp_ = p1.EquipNeedSp_;
		EffectType_ = p1.EffectType_;
		BuffId_ = p1.BuffId_;
		Day_ = p1.Day_;
		Icon_ = p1.Icon_;
		TreasureNameStrKey_ = p1.TreasureNameStrKey_;
		TreasureDescStrKey_ = p1.TreasureDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataGDTribulationTreasureInfo Clone()
	{
		return new ConfigDataGDTribulationTreasureInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataGDTribulationTreasureInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataGDTribulationTreasureInfo p1)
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
		if (!LimitCareers_.Equals(p1.LimitCareers_))
		{
			return false;
		}
		if (!LimitAchievementIds_.Equals(p1.LimitAchievementIds_))
		{
			return false;
		}
		if (LimitLevelId != p1.LimitLevelId)
		{
			return false;
		}
		if (EquipNeedSp != p1.EquipNeedSp)
		{
			return false;
		}
		if (EffectType != p1.EffectType)
		{
			return false;
		}
		if (BuffId != p1.BuffId)
		{
			return false;
		}
		if (Day != p1.Day)
		{
			return false;
		}
		if (Icon != p1.Icon)
		{
			return false;
		}
		if (TreasureNameStrKey != p1.TreasureNameStrKey)
		{
			return false;
		}
		if (TreasureDescStrKey != p1.TreasureDescStrKey)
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
		num ^= LimitCareers_.GetHashCode();
		num ^= LimitAchievementIds_.GetHashCode();
		if (LimitLevelId != 0)
		{
			num ^= LimitLevelId.GetHashCode();
		}
		if (EquipNeedSp != 0)
		{
			num ^= EquipNeedSp.GetHashCode();
		}
		if (EffectType != GDTribulationTreasureEffectType.GDTribulationTreasureEffectType_Unknow)
		{
			num ^= EffectType.GetHashCode();
		}
		if (BuffId != 0)
		{
			num ^= BuffId.GetHashCode();
		}
		if (Day != 0)
		{
			num ^= Day.GetHashCode();
		}
		if (Icon.Length != 0)
		{
			num ^= Icon.GetHashCode();
		}
		if (TreasureNameStrKey.Length != 0)
		{
			num ^= TreasureNameStrKey.GetHashCode();
		}
		if (TreasureDescStrKey.Length != 0)
		{
			num ^= TreasureDescStrKey.GetHashCode();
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
		LimitCareers_.WriteTo(p1, _repeated_LimitCareers_codec);
		LimitAchievementIds_.WriteTo(p1, _repeated_LimitAchievementIds_codec);
		if (LimitLevelId != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(LimitLevelId);
		}
		if (EquipNeedSp != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(EquipNeedSp);
		}
		if (EffectType != GDTribulationTreasureEffectType.GDTribulationTreasureEffectType_Unknow)
		{
			p1.WriteRawTag(56);
			p1.WriteEnum((int)EffectType);
		}
		if (BuffId != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(BuffId);
		}
		if (Day != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(Day);
		}
		if (Icon.Length != 0)
		{
			p1.WriteRawTag(82);
			p1.WriteString(Icon);
		}
		if (TreasureNameStrKey.Length != 0)
		{
			p1.WriteRawTag(90);
			p1.WriteString(TreasureNameStrKey);
		}
		if (TreasureDescStrKey.Length != 0)
		{
			p1.WriteRawTag(98);
			p1.WriteString(TreasureDescStrKey);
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
		num += LimitCareers_.CalculateSize(_repeated_LimitCareers_codec);
		num += LimitAchievementIds_.CalculateSize(_repeated_LimitAchievementIds_codec);
		if (LimitLevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LimitLevelId);
		}
		if (EquipNeedSp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EquipNeedSp);
		}
		if (EffectType != GDTribulationTreasureEffectType.GDTribulationTreasureEffectType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)EffectType);
		}
		if (BuffId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BuffId);
		}
		if (Day != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Day);
		}
		if (Icon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Icon);
		}
		if (TreasureNameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(TreasureNameStrKey);
		}
		if (TreasureDescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(TreasureDescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataGDTribulationTreasureInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (LimitCareers_ == CommonFields.DefaultCareerTypes)
		{
			LimitCareers_ = CommonFields.TempCareerTypes;
			LimitCareers_.Add(p1.LimitCareers_);
			if (LimitCareers_.Count != 0)
			{
				CommonFields.TempCareerTypes = new RepeatedField<CareerType>();
			}
			else
			{
				LimitCareers_ = CommonFields.DefaultCareerTypes;
			}
		}
		else
		{
			LimitCareers_.Add(p1.LimitCareers_);
		}
		if (LimitAchievementIds_ == CommonFields.DefaultInts)
		{
			LimitAchievementIds_ = CommonFields.TempInts;
			LimitAchievementIds_.Add(p1.LimitAchievementIds_);
			if (LimitAchievementIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				LimitAchievementIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			LimitAchievementIds_.Add(p1.LimitAchievementIds_);
		}
		if (p1.LimitLevelId != 0)
		{
			LimitLevelId = p1.LimitLevelId;
		}
		if (p1.EquipNeedSp != 0)
		{
			EquipNeedSp = p1.EquipNeedSp;
		}
		if (p1.EffectType != GDTribulationTreasureEffectType.GDTribulationTreasureEffectType_Unknow)
		{
			EffectType = p1.EffectType;
		}
		if (p1.BuffId != 0)
		{
			BuffId = p1.BuffId;
		}
		if (p1.Day != 0)
		{
			Day = p1.Day;
		}
		if (p1.Icon.Length != 0)
		{
			Icon = p1.Icon;
		}
		if (p1.TreasureNameStrKey.Length != 0)
		{
			TreasureNameStrKey = p1.TreasureNameStrKey;
		}
		if (p1.TreasureDescStrKey.Length != 0)
		{
			TreasureDescStrKey = p1.TreasureDescStrKey;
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
			case 26u:
				if (LimitCareers_ == CommonFields.DefaultCareerTypes)
				{
					LimitCareers_ = CommonFields.TempCareerTypes;
					LimitCareers_.AddEntriesFrom(p1, _repeated_LimitCareers_codec);
					if (LimitCareers_.Count != 0)
					{
						CommonFields.TempCareerTypes = new RepeatedField<CareerType>();
					}
					else
					{
						LimitCareers_ = CommonFields.DefaultCareerTypes;
					}
				}
				else
				{
					LimitCareers_.AddEntriesFrom(p1, _repeated_LimitCareers_codec);
				}
				break;
			case 32u:
			case 34u:
				if (LimitAchievementIds_ == CommonFields.DefaultInts)
				{
					LimitAchievementIds_ = CommonFields.TempInts;
					LimitAchievementIds_.AddEntriesFrom(p1, _repeated_LimitAchievementIds_codec);
					if (LimitAchievementIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						LimitAchievementIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					LimitAchievementIds_.AddEntriesFrom(p1, _repeated_LimitAchievementIds_codec);
				}
				break;
			case 40u:
				LimitLevelId = p1.ReadInt32();
				break;
			case 48u:
				EquipNeedSp = p1.ReadInt32();
				break;
			case 56u:
				EffectType_ = (GDTribulationTreasureEffectType)p1.ReadEnum();
				break;
			case 64u:
				BuffId = p1.ReadInt32();
				break;
			case 72u:
				Day = p1.ReadInt32();
				break;
			case 82u:
				Icon = string.Intern(p1.ReadString());
				break;
			case 90u:
				TreasureNameStrKey = string.Intern(p1.ReadString());
				break;
			case 98u:
				TreasureDescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
