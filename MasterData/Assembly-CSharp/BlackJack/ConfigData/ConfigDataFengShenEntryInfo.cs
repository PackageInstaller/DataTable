using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataFengShenEntryInfo : IMessage<ConfigDataFengShenEntryInfo>, IMessage, IEquatable<ConfigDataFengShenEntryInfo>, IDeepCloneable<ConfigDataFengShenEntryInfo>
{
	private static readonly MessageParser<ConfigDataFengShenEntryInfo> _parser = new MessageParser<ConfigDataFengShenEntryInfo>(() => new ConfigDataFengShenEntryInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int StartRoundIdFieldNumber = 3;

	private int StartRoundId_;

	public const int OptionalChiefsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_OptionalChiefs_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> OptionalChiefs_ = CommonFields.DefaultInts;

	public const int MaxSelectFaBaoCountFieldNumber = 5;

	private int MaxSelectFaBaoCount_;

	public const int FaBaoRuleIdFieldNumber = 6;

	private int FaBaoRuleId_;

	public const int MissionIdsFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_MissionIds_codec = FieldCodec.ForInt32(58u);

	private RepeatedField<int> MissionIds_ = CommonFields.DefaultInts;

	public const int CurrencyIdFieldNumber = 8;

	private int CurrencyId_;

	public const int MissionMailIdFieldNumber = 9;

	private int MissionMailId_;

	public const int TrainingEventTriggerIntervalFieldNumber = 10;

	private int TrainingEventTriggerInterval_;

	public const int TrainingMoraleMaxFieldNumber = 11;

	private int TrainingMoraleMax_;

	public const int RandomTrainingSkillCountFieldNumber = 12;

	private int RandomTrainingSkillCount_;

	public const int TrainingInstructionCountFieldNumber = 13;

	private int TrainingInstructionCount_;

	public const int TrainAssistUnlockInfoFieldNumber = 14;

	private static readonly FieldCodec<int> _repeated_TrainAssistUnlockInfo_codec = FieldCodec.ForInt32(114u);

	private RepeatedField<int> TrainAssistUnlockInfo_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataFengShenEntryInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataFengShenEntryInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int StartRoundId
	{
		get
		{
			return StartRoundId_;
		}
		set
		{
			StartRoundId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> OptionalChiefs => OptionalChiefs_;

	[DebuggerNonUserCode]
	public int MaxSelectFaBaoCount
	{
		get
		{
			return MaxSelectFaBaoCount_;
		}
		set
		{
			MaxSelectFaBaoCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FaBaoRuleId
	{
		get
		{
			return FaBaoRuleId_;
		}
		set
		{
			FaBaoRuleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> MissionIds => MissionIds_;

	[DebuggerNonUserCode]
	public int CurrencyId
	{
		get
		{
			return CurrencyId_;
		}
		set
		{
			CurrencyId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MissionMailId
	{
		get
		{
			return MissionMailId_;
		}
		set
		{
			MissionMailId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TrainingEventTriggerInterval
	{
		get
		{
			return TrainingEventTriggerInterval_;
		}
		set
		{
			TrainingEventTriggerInterval_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TrainingMoraleMax
	{
		get
		{
			return TrainingMoraleMax_;
		}
		set
		{
			TrainingMoraleMax_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RandomTrainingSkillCount
	{
		get
		{
			return RandomTrainingSkillCount_;
		}
		set
		{
			RandomTrainingSkillCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TrainingInstructionCount
	{
		get
		{
			return TrainingInstructionCount_;
		}
		set
		{
			TrainingInstructionCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> TrainAssistUnlockInfo => TrainAssistUnlockInfo_;

	[DebuggerNonUserCode]
	public ConfigDataFengShenEntryInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataFengShenEntryInfo(ConfigDataFengShenEntryInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		StartRoundId_ = p1.StartRoundId_;
		OptionalChiefs_ = p1.OptionalChiefs_.Clone();
		MaxSelectFaBaoCount_ = p1.MaxSelectFaBaoCount_;
		FaBaoRuleId_ = p1.FaBaoRuleId_;
		MissionIds_ = p1.MissionIds_.Clone();
		CurrencyId_ = p1.CurrencyId_;
		MissionMailId_ = p1.MissionMailId_;
		TrainingEventTriggerInterval_ = p1.TrainingEventTriggerInterval_;
		TrainingMoraleMax_ = p1.TrainingMoraleMax_;
		RandomTrainingSkillCount_ = p1.RandomTrainingSkillCount_;
		TrainingInstructionCount_ = p1.TrainingInstructionCount_;
		TrainAssistUnlockInfo_ = p1.TrainAssistUnlockInfo_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFengShenEntryInfo Clone()
	{
		return new ConfigDataFengShenEntryInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataFengShenEntryInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFengShenEntryInfo p1)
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
		if (StartRoundId != p1.StartRoundId)
		{
			return false;
		}
		if (!OptionalChiefs_.Equals(p1.OptionalChiefs_))
		{
			return false;
		}
		if (MaxSelectFaBaoCount != p1.MaxSelectFaBaoCount)
		{
			return false;
		}
		if (FaBaoRuleId != p1.FaBaoRuleId)
		{
			return false;
		}
		if (!MissionIds_.Equals(p1.MissionIds_))
		{
			return false;
		}
		if (CurrencyId != p1.CurrencyId)
		{
			return false;
		}
		if (MissionMailId != p1.MissionMailId)
		{
			return false;
		}
		if (TrainingEventTriggerInterval != p1.TrainingEventTriggerInterval)
		{
			return false;
		}
		if (TrainingMoraleMax != p1.TrainingMoraleMax)
		{
			return false;
		}
		if (RandomTrainingSkillCount != p1.RandomTrainingSkillCount)
		{
			return false;
		}
		if (TrainingInstructionCount != p1.TrainingInstructionCount)
		{
			return false;
		}
		if (!TrainAssistUnlockInfo_.Equals(p1.TrainAssistUnlockInfo_))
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
		if (StartRoundId != 0)
		{
			num ^= StartRoundId.GetHashCode();
		}
		num ^= OptionalChiefs_.GetHashCode();
		if (MaxSelectFaBaoCount != 0)
		{
			num ^= MaxSelectFaBaoCount.GetHashCode();
		}
		if (FaBaoRuleId != 0)
		{
			num ^= FaBaoRuleId.GetHashCode();
		}
		num ^= MissionIds_.GetHashCode();
		if (CurrencyId != 0)
		{
			num ^= CurrencyId.GetHashCode();
		}
		if (MissionMailId != 0)
		{
			num ^= MissionMailId.GetHashCode();
		}
		if (TrainingEventTriggerInterval != 0)
		{
			num ^= TrainingEventTriggerInterval.GetHashCode();
		}
		if (TrainingMoraleMax != 0)
		{
			num ^= TrainingMoraleMax.GetHashCode();
		}
		if (RandomTrainingSkillCount != 0)
		{
			num ^= RandomTrainingSkillCount.GetHashCode();
		}
		if (TrainingInstructionCount != 0)
		{
			num ^= TrainingInstructionCount.GetHashCode();
		}
		num ^= TrainAssistUnlockInfo_.GetHashCode();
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
		if (StartRoundId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(StartRoundId);
		}
		OptionalChiefs_.WriteTo(p1, _repeated_OptionalChiefs_codec);
		if (MaxSelectFaBaoCount != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(MaxSelectFaBaoCount);
		}
		if (FaBaoRuleId != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(FaBaoRuleId);
		}
		MissionIds_.WriteTo(p1, _repeated_MissionIds_codec);
		if (CurrencyId != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(CurrencyId);
		}
		if (MissionMailId != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(MissionMailId);
		}
		if (TrainingEventTriggerInterval != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(TrainingEventTriggerInterval);
		}
		if (TrainingMoraleMax != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(TrainingMoraleMax);
		}
		if (RandomTrainingSkillCount != 0)
		{
			p1.WriteRawTag(96);
			p1.WriteInt32(RandomTrainingSkillCount);
		}
		if (TrainingInstructionCount != 0)
		{
			p1.WriteRawTag(104);
			p1.WriteInt32(TrainingInstructionCount);
		}
		TrainAssistUnlockInfo_.WriteTo(p1, _repeated_TrainAssistUnlockInfo_codec);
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
		if (StartRoundId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StartRoundId);
		}
		num += OptionalChiefs_.CalculateSize(_repeated_OptionalChiefs_codec);
		if (MaxSelectFaBaoCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxSelectFaBaoCount);
		}
		if (FaBaoRuleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FaBaoRuleId);
		}
		num += MissionIds_.CalculateSize(_repeated_MissionIds_codec);
		if (CurrencyId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurrencyId);
		}
		if (MissionMailId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MissionMailId);
		}
		if (TrainingEventTriggerInterval != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TrainingEventTriggerInterval);
		}
		if (TrainingMoraleMax != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TrainingMoraleMax);
		}
		if (RandomTrainingSkillCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RandomTrainingSkillCount);
		}
		if (TrainingInstructionCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TrainingInstructionCount);
		}
		num += TrainAssistUnlockInfo_.CalculateSize(_repeated_TrainAssistUnlockInfo_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataFengShenEntryInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.StartRoundId != 0)
		{
			StartRoundId = p1.StartRoundId;
		}
		if (OptionalChiefs_ == CommonFields.DefaultInts)
		{
			OptionalChiefs_ = CommonFields.TempInts;
			OptionalChiefs_.Add(p1.OptionalChiefs_);
			if (OptionalChiefs_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				OptionalChiefs_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			OptionalChiefs_.Add(p1.OptionalChiefs_);
		}
		if (p1.MaxSelectFaBaoCount != 0)
		{
			MaxSelectFaBaoCount = p1.MaxSelectFaBaoCount;
		}
		if (p1.FaBaoRuleId != 0)
		{
			FaBaoRuleId = p1.FaBaoRuleId;
		}
		if (MissionIds_ == CommonFields.DefaultInts)
		{
			MissionIds_ = CommonFields.TempInts;
			MissionIds_.Add(p1.MissionIds_);
			if (MissionIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				MissionIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			MissionIds_.Add(p1.MissionIds_);
		}
		if (p1.CurrencyId != 0)
		{
			CurrencyId = p1.CurrencyId;
		}
		if (p1.MissionMailId != 0)
		{
			MissionMailId = p1.MissionMailId;
		}
		if (p1.TrainingEventTriggerInterval != 0)
		{
			TrainingEventTriggerInterval = p1.TrainingEventTriggerInterval;
		}
		if (p1.TrainingMoraleMax != 0)
		{
			TrainingMoraleMax = p1.TrainingMoraleMax;
		}
		if (p1.RandomTrainingSkillCount != 0)
		{
			RandomTrainingSkillCount = p1.RandomTrainingSkillCount;
		}
		if (p1.TrainingInstructionCount != 0)
		{
			TrainingInstructionCount = p1.TrainingInstructionCount;
		}
		if (TrainAssistUnlockInfo_ == CommonFields.DefaultInts)
		{
			TrainAssistUnlockInfo_ = CommonFields.TempInts;
			TrainAssistUnlockInfo_.Add(p1.TrainAssistUnlockInfo_);
			if (TrainAssistUnlockInfo_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				TrainAssistUnlockInfo_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			TrainAssistUnlockInfo_.Add(p1.TrainAssistUnlockInfo_);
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
				StartRoundId = p1.ReadInt32();
				break;
			case 32u:
			case 34u:
				if (OptionalChiefs_ == CommonFields.DefaultInts)
				{
					OptionalChiefs_ = CommonFields.TempInts;
					OptionalChiefs_.AddEntriesFrom(p1, _repeated_OptionalChiefs_codec);
					if (OptionalChiefs_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						OptionalChiefs_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					OptionalChiefs_.AddEntriesFrom(p1, _repeated_OptionalChiefs_codec);
				}
				break;
			case 40u:
				MaxSelectFaBaoCount = p1.ReadInt32();
				break;
			case 48u:
				FaBaoRuleId = p1.ReadInt32();
				break;
			case 56u:
			case 58u:
				if (MissionIds_ == CommonFields.DefaultInts)
				{
					MissionIds_ = CommonFields.TempInts;
					MissionIds_.AddEntriesFrom(p1, _repeated_MissionIds_codec);
					if (MissionIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						MissionIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					MissionIds_.AddEntriesFrom(p1, _repeated_MissionIds_codec);
				}
				break;
			case 64u:
				CurrencyId = p1.ReadInt32();
				break;
			case 72u:
				MissionMailId = p1.ReadInt32();
				break;
			case 80u:
				TrainingEventTriggerInterval = p1.ReadInt32();
				break;
			case 88u:
				TrainingMoraleMax = p1.ReadInt32();
				break;
			case 96u:
				RandomTrainingSkillCount = p1.ReadInt32();
				break;
			case 104u:
				TrainingInstructionCount = p1.ReadInt32();
				break;
			case 112u:
			case 114u:
				if (TrainAssistUnlockInfo_ == CommonFields.DefaultInts)
				{
					TrainAssistUnlockInfo_ = CommonFields.TempInts;
					TrainAssistUnlockInfo_.AddEntriesFrom(p1, _repeated_TrainAssistUnlockInfo_codec);
					if (TrainAssistUnlockInfo_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						TrainAssistUnlockInfo_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					TrainAssistUnlockInfo_.AddEntriesFrom(p1, _repeated_TrainAssistUnlockInfo_codec);
				}
				break;
			}
		}
	}
}
