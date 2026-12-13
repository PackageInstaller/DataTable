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
	public ConfigDataFengShenEntryInfo(ConfigDataFengShenEntryInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		StartRoundId_ = _1.StartRoundId_;
		OptionalChiefs_ = _1.OptionalChiefs_.Clone();
		MaxSelectFaBaoCount_ = _1.MaxSelectFaBaoCount_;
		FaBaoRuleId_ = _1.FaBaoRuleId_;
		MissionIds_ = _1.MissionIds_.Clone();
		CurrencyId_ = _1.CurrencyId_;
		MissionMailId_ = _1.MissionMailId_;
		TrainingEventTriggerInterval_ = _1.TrainingEventTriggerInterval_;
		TrainingMoraleMax_ = _1.TrainingMoraleMax_;
		RandomTrainingSkillCount_ = _1.RandomTrainingSkillCount_;
		TrainingInstructionCount_ = _1.TrainingInstructionCount_;
		TrainAssistUnlockInfo_ = _1.TrainAssistUnlockInfo_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFengShenEntryInfo Clone()
	{
		return new ConfigDataFengShenEntryInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataFengShenEntryInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFengShenEntryInfo _1)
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
		if (StartRoundId != _1.StartRoundId)
		{
			return false;
		}
		if (!OptionalChiefs_.Equals(_1.OptionalChiefs_))
		{
			return false;
		}
		if (MaxSelectFaBaoCount != _1.MaxSelectFaBaoCount)
		{
			return false;
		}
		if (FaBaoRuleId != _1.FaBaoRuleId)
		{
			return false;
		}
		if (!MissionIds_.Equals(_1.MissionIds_))
		{
			return false;
		}
		if (CurrencyId != _1.CurrencyId)
		{
			return false;
		}
		if (MissionMailId != _1.MissionMailId)
		{
			return false;
		}
		if (TrainingEventTriggerInterval != _1.TrainingEventTriggerInterval)
		{
			return false;
		}
		if (TrainingMoraleMax != _1.TrainingMoraleMax)
		{
			return false;
		}
		if (RandomTrainingSkillCount != _1.RandomTrainingSkillCount)
		{
			return false;
		}
		if (TrainingInstructionCount != _1.TrainingInstructionCount)
		{
			return false;
		}
		if (!TrainAssistUnlockInfo_.Equals(_1.TrainAssistUnlockInfo_))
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (StartRoundId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(StartRoundId);
		}
		OptionalChiefs_.WriteTo(_1, _repeated_OptionalChiefs_codec);
		if (MaxSelectFaBaoCount != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(MaxSelectFaBaoCount);
		}
		if (FaBaoRuleId != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(FaBaoRuleId);
		}
		MissionIds_.WriteTo(_1, _repeated_MissionIds_codec);
		if (CurrencyId != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(CurrencyId);
		}
		if (MissionMailId != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(MissionMailId);
		}
		if (TrainingEventTriggerInterval != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(TrainingEventTriggerInterval);
		}
		if (TrainingMoraleMax != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(TrainingMoraleMax);
		}
		if (RandomTrainingSkillCount != 0)
		{
			_1.WriteRawTag(96);
			_1.WriteInt32(RandomTrainingSkillCount);
		}
		if (TrainingInstructionCount != 0)
		{
			_1.WriteRawTag(104);
			_1.WriteInt32(TrainingInstructionCount);
		}
		TrainAssistUnlockInfo_.WriteTo(_1, _repeated_TrainAssistUnlockInfo_codec);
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
	public void MergeFrom(ConfigDataFengShenEntryInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.StartRoundId != 0)
		{
			StartRoundId = _1.StartRoundId;
		}
		if (OptionalChiefs_ == CommonFields.DefaultInts)
		{
			OptionalChiefs_ = CommonFields.TempInts;
			OptionalChiefs_.Add(_1.OptionalChiefs_);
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
			OptionalChiefs_.Add(_1.OptionalChiefs_);
		}
		if (_1.MaxSelectFaBaoCount != 0)
		{
			MaxSelectFaBaoCount = _1.MaxSelectFaBaoCount;
		}
		if (_1.FaBaoRuleId != 0)
		{
			FaBaoRuleId = _1.FaBaoRuleId;
		}
		if (MissionIds_ == CommonFields.DefaultInts)
		{
			MissionIds_ = CommonFields.TempInts;
			MissionIds_.Add(_1.MissionIds_);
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
			MissionIds_.Add(_1.MissionIds_);
		}
		if (_1.CurrencyId != 0)
		{
			CurrencyId = _1.CurrencyId;
		}
		if (_1.MissionMailId != 0)
		{
			MissionMailId = _1.MissionMailId;
		}
		if (_1.TrainingEventTriggerInterval != 0)
		{
			TrainingEventTriggerInterval = _1.TrainingEventTriggerInterval;
		}
		if (_1.TrainingMoraleMax != 0)
		{
			TrainingMoraleMax = _1.TrainingMoraleMax;
		}
		if (_1.RandomTrainingSkillCount != 0)
		{
			RandomTrainingSkillCount = _1.RandomTrainingSkillCount;
		}
		if (_1.TrainingInstructionCount != 0)
		{
			TrainingInstructionCount = _1.TrainingInstructionCount;
		}
		if (TrainAssistUnlockInfo_ == CommonFields.DefaultInts)
		{
			TrainAssistUnlockInfo_ = CommonFields.TempInts;
			TrainAssistUnlockInfo_.Add(_1.TrainAssistUnlockInfo_);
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
			TrainAssistUnlockInfo_.Add(_1.TrainAssistUnlockInfo_);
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
				StartRoundId = _1.ReadInt32();
				break;
			case 32u:
			case 34u:
				if (OptionalChiefs_ == CommonFields.DefaultInts)
				{
					OptionalChiefs_ = CommonFields.TempInts;
					OptionalChiefs_.AddEntriesFrom(_1, _repeated_OptionalChiefs_codec);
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
					OptionalChiefs_.AddEntriesFrom(_1, _repeated_OptionalChiefs_codec);
				}
				break;
			case 40u:
				MaxSelectFaBaoCount = _1.ReadInt32();
				break;
			case 48u:
				FaBaoRuleId = _1.ReadInt32();
				break;
			case 56u:
			case 58u:
				if (MissionIds_ == CommonFields.DefaultInts)
				{
					MissionIds_ = CommonFields.TempInts;
					MissionIds_.AddEntriesFrom(_1, _repeated_MissionIds_codec);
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
					MissionIds_.AddEntriesFrom(_1, _repeated_MissionIds_codec);
				}
				break;
			case 64u:
				CurrencyId = _1.ReadInt32();
				break;
			case 72u:
				MissionMailId = _1.ReadInt32();
				break;
			case 80u:
				TrainingEventTriggerInterval = _1.ReadInt32();
				break;
			case 88u:
				TrainingMoraleMax = _1.ReadInt32();
				break;
			case 96u:
				RandomTrainingSkillCount = _1.ReadInt32();
				break;
			case 104u:
				TrainingInstructionCount = _1.ReadInt32();
				break;
			case 112u:
			case 114u:
				if (TrainAssistUnlockInfo_ == CommonFields.DefaultInts)
				{
					TrainAssistUnlockInfo_ = CommonFields.TempInts;
					TrainAssistUnlockInfo_.AddEntriesFrom(_1, _repeated_TrainAssistUnlockInfo_codec);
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
					TrainAssistUnlockInfo_.AddEntriesFrom(_1, _repeated_TrainAssistUnlockInfo_codec);
				}
				break;
			}
		}
	}
}
