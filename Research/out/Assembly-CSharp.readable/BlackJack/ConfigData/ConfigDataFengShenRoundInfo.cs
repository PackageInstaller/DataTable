using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataFengShenRoundInfo : IMessage<ConfigDataFengShenRoundInfo>, IMessage, IEquatable<ConfigDataFengShenRoundInfo>, IDeepCloneable<ConfigDataFengShenRoundInfo>
{
	private static readonly MessageParser<ConfigDataFengShenRoundInfo> _parser = new MessageParser<ConfigDataFengShenRoundInfo>(() => new ConfigDataFengShenRoundInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int NextRoundIdFieldNumber = 3;

	private int NextRoundId_;

	public const int UnlockConditionsFieldNumber = 4;

	private static readonly FieldCodec<ConditionInfo> _repeated_UnlockConditions_codec = FieldCodec.ForMessage(34u, ConditionInfo.Parser);

	private RepeatedField<ConditionInfo> UnlockConditions_ = CommonFields.DefaultConditionInfos;

	public const int InitTeamLevelFieldNumber = 5;

	private int InitTeamLevel_;

	public const int InitStarFieldNumber = 6;

	private int InitStar_;

	public const int IsSixSkillPointFieldNumber = 7;

	private bool IsSixSkillPoint_;

	public const int InitTrainingInstructionsFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_InitTrainingInstructions_codec = FieldCodec.ForInt32(66u);

	private RepeatedField<int> InitTrainingInstructions_ = CommonFields.DefaultInts;

	public const int LoopInitMoraleFieldNumber = 9;

	private int LoopInitMorale_;

	public const int DailyAddGoldFieldNumber = 10;

	private int DailyAddGold_;

	public const int MaxLoopCountFieldNumber = 11;

	private int MaxLoopCount_;

	public const int TrainingEventPoolIdFieldNumber = 12;

	private int TrainingEventPoolId_;

	public const int PropertyGradeFieldNumber = 13;

	private static readonly FieldCodec<int> _repeated_PropertyGrade_codec = FieldCodec.ForInt32(106u);

	private RepeatedField<int> PropertyGrade_ = CommonFields.DefaultInts;

	public const int UnlockDescStrKeyFieldNumber = 14;

	private string UnlockDescStrKey_ = "";

	public const int DescStrKeyFieldNumber = 15;

	private string DescStrKey_ = "";

	public const int TitleStrKeyFieldNumber = 16;

	private string TitleStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataFengShenRoundInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataFengShenRoundInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int NextRoundId
	{
		get
		{
			return NextRoundId_;
		}
		set
		{
			NextRoundId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ConditionInfo> UnlockConditions => UnlockConditions_;

	[DebuggerNonUserCode]
	public int InitTeamLevel
	{
		get
		{
			return InitTeamLevel_;
		}
		set
		{
			InitTeamLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int InitStar
	{
		get
		{
			return InitStar_;
		}
		set
		{
			InitStar_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsSixSkillPoint
	{
		get
		{
			return IsSixSkillPoint_;
		}
		set
		{
			IsSixSkillPoint_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> InitTrainingInstructions => InitTrainingInstructions_;

	[DebuggerNonUserCode]
	public int LoopInitMorale
	{
		get
		{
			return LoopInitMorale_;
		}
		set
		{
			LoopInitMorale_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DailyAddGold
	{
		get
		{
			return DailyAddGold_;
		}
		set
		{
			DailyAddGold_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MaxLoopCount
	{
		get
		{
			return MaxLoopCount_;
		}
		set
		{
			MaxLoopCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TrainingEventPoolId
	{
		get
		{
			return TrainingEventPoolId_;
		}
		set
		{
			TrainingEventPoolId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> PropertyGrade => PropertyGrade_;

	[DebuggerNonUserCode]
	public string UnlockDescStrKey
	{
		get
		{
			return UnlockDescStrKey_;
		}
		set
		{
			UnlockDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string UnlockDesc => ConfigDataUtils._0024Shb(UnlockDescStrKey);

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
	public string TitleStrKey
	{
		get
		{
			return TitleStrKey_;
		}
		set
		{
			TitleStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Title => ConfigDataUtils._0024Shb(TitleStrKey);

	[DebuggerNonUserCode]
	public ConfigDataFengShenRoundInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataFengShenRoundInfo(ConfigDataFengShenRoundInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		NextRoundId_ = p1.NextRoundId_;
		UnlockConditions_ = p1.UnlockConditions_.Clone();
		InitTeamLevel_ = p1.InitTeamLevel_;
		InitStar_ = p1.InitStar_;
		IsSixSkillPoint_ = p1.IsSixSkillPoint_;
		InitTrainingInstructions_ = p1.InitTrainingInstructions_.Clone();
		LoopInitMorale_ = p1.LoopInitMorale_;
		DailyAddGold_ = p1.DailyAddGold_;
		MaxLoopCount_ = p1.MaxLoopCount_;
		TrainingEventPoolId_ = p1.TrainingEventPoolId_;
		PropertyGrade_ = p1.PropertyGrade_.Clone();
		UnlockDescStrKey_ = p1.UnlockDescStrKey_;
		DescStrKey_ = p1.DescStrKey_;
		TitleStrKey_ = p1.TitleStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFengShenRoundInfo Clone()
	{
		return new ConfigDataFengShenRoundInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataFengShenRoundInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFengShenRoundInfo p1)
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
		if (NextRoundId != p1.NextRoundId)
		{
			return false;
		}
		if (!UnlockConditions_.Equals(p1.UnlockConditions_))
		{
			return false;
		}
		if (InitTeamLevel != p1.InitTeamLevel)
		{
			return false;
		}
		if (InitStar != p1.InitStar)
		{
			return false;
		}
		if (IsSixSkillPoint != p1.IsSixSkillPoint)
		{
			return false;
		}
		if (!InitTrainingInstructions_.Equals(p1.InitTrainingInstructions_))
		{
			return false;
		}
		if (LoopInitMorale != p1.LoopInitMorale)
		{
			return false;
		}
		if (DailyAddGold != p1.DailyAddGold)
		{
			return false;
		}
		if (MaxLoopCount != p1.MaxLoopCount)
		{
			return false;
		}
		if (TrainingEventPoolId != p1.TrainingEventPoolId)
		{
			return false;
		}
		if (!PropertyGrade_.Equals(p1.PropertyGrade_))
		{
			return false;
		}
		if (UnlockDescStrKey != p1.UnlockDescStrKey)
		{
			return false;
		}
		if (DescStrKey != p1.DescStrKey)
		{
			return false;
		}
		if (TitleStrKey != p1.TitleStrKey)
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
		if (NextRoundId != 0)
		{
			num ^= NextRoundId.GetHashCode();
		}
		num ^= UnlockConditions_.GetHashCode();
		if (InitTeamLevel != 0)
		{
			num ^= InitTeamLevel.GetHashCode();
		}
		if (InitStar != 0)
		{
			num ^= InitStar.GetHashCode();
		}
		if (IsSixSkillPoint)
		{
			num ^= IsSixSkillPoint.GetHashCode();
		}
		num ^= InitTrainingInstructions_.GetHashCode();
		if (LoopInitMorale != 0)
		{
			num ^= LoopInitMorale.GetHashCode();
		}
		if (DailyAddGold != 0)
		{
			num ^= DailyAddGold.GetHashCode();
		}
		if (MaxLoopCount != 0)
		{
			num ^= MaxLoopCount.GetHashCode();
		}
		if (TrainingEventPoolId != 0)
		{
			num ^= TrainingEventPoolId.GetHashCode();
		}
		num ^= PropertyGrade_.GetHashCode();
		if (UnlockDescStrKey.Length != 0)
		{
			num ^= UnlockDescStrKey.GetHashCode();
		}
		if (DescStrKey.Length != 0)
		{
			num ^= DescStrKey.GetHashCode();
		}
		if (TitleStrKey.Length != 0)
		{
			num ^= TitleStrKey.GetHashCode();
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
		if (NextRoundId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(NextRoundId);
		}
		UnlockConditions_.WriteTo(p1, _repeated_UnlockConditions_codec);
		if (InitTeamLevel != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(InitTeamLevel);
		}
		if (InitStar != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(InitStar);
		}
		if (IsSixSkillPoint)
		{
			p1.WriteRawTag(56);
			p1.WriteBool(IsSixSkillPoint);
		}
		InitTrainingInstructions_.WriteTo(p1, _repeated_InitTrainingInstructions_codec);
		if (LoopInitMorale != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(LoopInitMorale);
		}
		if (DailyAddGold != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(DailyAddGold);
		}
		if (MaxLoopCount != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(MaxLoopCount);
		}
		if (TrainingEventPoolId != 0)
		{
			p1.WriteRawTag(96);
			p1.WriteInt32(TrainingEventPoolId);
		}
		PropertyGrade_.WriteTo(p1, _repeated_PropertyGrade_codec);
		if (UnlockDescStrKey.Length != 0)
		{
			p1.WriteRawTag(114);
			p1.WriteString(UnlockDescStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			p1.WriteRawTag(122);
			p1.WriteString(DescStrKey);
		}
		if (TitleStrKey.Length != 0)
		{
			p1.WriteRawTag(130, 1);
			p1.WriteString(TitleStrKey);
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
		if (NextRoundId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NextRoundId);
		}
		num += UnlockConditions_.CalculateSize(_repeated_UnlockConditions_codec);
		if (InitTeamLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InitTeamLevel);
		}
		if (InitStar != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InitStar);
		}
		if (IsSixSkillPoint)
		{
			num += 2;
		}
		num += InitTrainingInstructions_.CalculateSize(_repeated_InitTrainingInstructions_codec);
		if (LoopInitMorale != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LoopInitMorale);
		}
		if (DailyAddGold != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DailyAddGold);
		}
		if (MaxLoopCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxLoopCount);
		}
		if (TrainingEventPoolId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TrainingEventPoolId);
		}
		num += PropertyGrade_.CalculateSize(_repeated_PropertyGrade_codec);
		if (UnlockDescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UnlockDescStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescStrKey);
		}
		if (TitleStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(TitleStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataFengShenRoundInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.NextRoundId != 0)
		{
			NextRoundId = p1.NextRoundId;
		}
		if (UnlockConditions_ == CommonFields.DefaultConditionInfos)
		{
			UnlockConditions_ = CommonFields.TempConditionInfos;
			UnlockConditions_.Add(p1.UnlockConditions_);
			if (UnlockConditions_.Count != 0)
			{
				CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
			}
			else
			{
				UnlockConditions_ = CommonFields.DefaultConditionInfos;
			}
		}
		else
		{
			UnlockConditions_.Add(p1.UnlockConditions_);
		}
		if (p1.InitTeamLevel != 0)
		{
			InitTeamLevel = p1.InitTeamLevel;
		}
		if (p1.InitStar != 0)
		{
			InitStar = p1.InitStar;
		}
		if (p1.IsSixSkillPoint)
		{
			IsSixSkillPoint = p1.IsSixSkillPoint;
		}
		if (InitTrainingInstructions_ == CommonFields.DefaultInts)
		{
			InitTrainingInstructions_ = CommonFields.TempInts;
			InitTrainingInstructions_.Add(p1.InitTrainingInstructions_);
			if (InitTrainingInstructions_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				InitTrainingInstructions_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			InitTrainingInstructions_.Add(p1.InitTrainingInstructions_);
		}
		if (p1.LoopInitMorale != 0)
		{
			LoopInitMorale = p1.LoopInitMorale;
		}
		if (p1.DailyAddGold != 0)
		{
			DailyAddGold = p1.DailyAddGold;
		}
		if (p1.MaxLoopCount != 0)
		{
			MaxLoopCount = p1.MaxLoopCount;
		}
		if (p1.TrainingEventPoolId != 0)
		{
			TrainingEventPoolId = p1.TrainingEventPoolId;
		}
		if (PropertyGrade_ == CommonFields.DefaultInts)
		{
			PropertyGrade_ = CommonFields.TempInts;
			PropertyGrade_.Add(p1.PropertyGrade_);
			if (PropertyGrade_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				PropertyGrade_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			PropertyGrade_.Add(p1.PropertyGrade_);
		}
		if (p1.UnlockDescStrKey.Length != 0)
		{
			UnlockDescStrKey = p1.UnlockDescStrKey;
		}
		if (p1.DescStrKey.Length != 0)
		{
			DescStrKey = p1.DescStrKey;
		}
		if (p1.TitleStrKey.Length != 0)
		{
			TitleStrKey = p1.TitleStrKey;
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
				NextRoundId = p1.ReadInt32();
				break;
			case 34u:
				if (UnlockConditions_ == CommonFields.DefaultConditionInfos)
				{
					UnlockConditions_ = CommonFields.TempConditionInfos;
					UnlockConditions_.AddEntriesFrom(p1, _repeated_UnlockConditions_codec);
					if (UnlockConditions_.Count != 0)
					{
						CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
					}
					else
					{
						UnlockConditions_ = CommonFields.DefaultConditionInfos;
					}
				}
				else
				{
					UnlockConditions_.AddEntriesFrom(p1, _repeated_UnlockConditions_codec);
				}
				break;
			case 40u:
				InitTeamLevel = p1.ReadInt32();
				break;
			case 48u:
				InitStar = p1.ReadInt32();
				break;
			case 56u:
				IsSixSkillPoint = p1.ReadBool();
				break;
			case 64u:
			case 66u:
				if (InitTrainingInstructions_ == CommonFields.DefaultInts)
				{
					InitTrainingInstructions_ = CommonFields.TempInts;
					InitTrainingInstructions_.AddEntriesFrom(p1, _repeated_InitTrainingInstructions_codec);
					if (InitTrainingInstructions_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						InitTrainingInstructions_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					InitTrainingInstructions_.AddEntriesFrom(p1, _repeated_InitTrainingInstructions_codec);
				}
				break;
			case 72u:
				LoopInitMorale = p1.ReadInt32();
				break;
			case 80u:
				DailyAddGold = p1.ReadInt32();
				break;
			case 88u:
				MaxLoopCount = p1.ReadInt32();
				break;
			case 96u:
				TrainingEventPoolId = p1.ReadInt32();
				break;
			case 104u:
			case 106u:
				if (PropertyGrade_ == CommonFields.DefaultInts)
				{
					PropertyGrade_ = CommonFields.TempInts;
					PropertyGrade_.AddEntriesFrom(p1, _repeated_PropertyGrade_codec);
					if (PropertyGrade_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						PropertyGrade_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					PropertyGrade_.AddEntriesFrom(p1, _repeated_PropertyGrade_codec);
				}
				break;
			case 114u:
				UnlockDescStrKey = string.Intern(p1.ReadString());
				break;
			case 122u:
				DescStrKey = string.Intern(p1.ReadString());
				break;
			case 130u:
				TitleStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
