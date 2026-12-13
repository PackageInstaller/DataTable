using System;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataAbysslChallengeExtInfo : IMessage<ConfigDataAbysslChallengeExtInfo>, IMessage, IEquatable<ConfigDataAbysslChallengeExtInfo>, IDeepCloneable<ConfigDataAbysslChallengeExtInfo>
{
	public List<ConfigDataAbysslChallengeDamageInfo> DamageGroupInfo = new List<ConfigDataAbysslChallengeDamageInfo>();

	public List<ConfigDataAbysslChallengeSweepInfo> SweepGroupInfo = new List<ConfigDataAbysslChallengeSweepInfo>();

	private static readonly MessageParser<ConfigDataAbysslChallengeExtInfo> _parser = new MessageParser<ConfigDataAbysslChallengeExtInfo>(() => new ConfigDataAbysslChallengeExtInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int NewHardStartTimeFieldNumber = 3;

	private string NewHardStartTime_ = "";

	public const int NewHardOpenCondsFieldNumber = 4;

	private static readonly FieldCodec<ConditionInfo> _repeated_NewHardOpenConds_codec = FieldCodec.ForMessage(34u, ConditionInfo.Parser);

	private RepeatedField<ConditionInfo> NewHardOpenConds_ = CommonFields.DefaultConditionInfos;

	public const int NewHardOpenPeriodFieldNumber = 5;

	private int NewHardOpenPeriod_;

	public const int NewHardFirstHalfFieldNumber = 6;

	private int NewHardFirstHalf_;

	public const int NewHardSecondHalfFieldNumber = 7;

	private int NewHardSecondHalf_;

	public const int FormationModeFieldNumber = 8;

	private int FormationMode_;

	public const int NewHardDamageGroupIdFieldNumber = 9;

	private int NewHardDamageGroupId_;

	public const int NewHardSweepGroupIdFieldNumber = 10;

	private int NewHardSweepGroupId_;

	public const int NewHardSweepNumFieldNumber = 11;

	private int NewHardSweepNum_;

	public const int SweepRewardsFieldNumber = 12;

	private static readonly FieldCodec<SweepRewardInfo> _repeated_SweepRewards_codec = FieldCodec.ForMessage(98u, SweepRewardInfo.Parser);

	private RepeatedField<SweepRewardInfo> SweepRewards_ = CommonFields.DefaultSweepRewardInfos;

	public const int NewHardRankTypeFieldNumber = 13;

	private RankingListType NewHardRankType_;

	public const int NewHardESFieldNumber = 14;

	private EquipSeparatorType NewHardES_;

	public const int DropSoalPreviewListFieldNumber = 15;

	private static readonly FieldCodec<ACNHDropSoalPreInfo> _repeated_DropSoalPreviewList_codec = FieldCodec.ForMessage(122u, ACNHDropSoalPreInfo.Parser);

	private RepeatedField<ACNHDropSoalPreInfo> DropSoalPreviewList_ = CommonFields.DefaultACNHDropSoalPreInfos;

	public DateTime DT_NewHardStartTime { get; set; }

	public static ConfigDataAbysslChallengeExtInfo Default { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataAbysslChallengeExtInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataAbysslChallengeExtInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string NewHardStartTime
	{
		get
		{
			return NewHardStartTime_;
		}
		set
		{
			NewHardStartTime_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ConditionInfo> NewHardOpenConds => NewHardOpenConds_;

	[DebuggerNonUserCode]
	public int NewHardOpenPeriod
	{
		get
		{
			return NewHardOpenPeriod_;
		}
		set
		{
			NewHardOpenPeriod_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int NewHardFirstHalf
	{
		get
		{
			return NewHardFirstHalf_;
		}
		set
		{
			NewHardFirstHalf_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int NewHardSecondHalf
	{
		get
		{
			return NewHardSecondHalf_;
		}
		set
		{
			NewHardSecondHalf_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FormationMode
	{
		get
		{
			return FormationMode_;
		}
		set
		{
			FormationMode_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int NewHardDamageGroupId
	{
		get
		{
			return NewHardDamageGroupId_;
		}
		set
		{
			NewHardDamageGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int NewHardSweepGroupId
	{
		get
		{
			return NewHardSweepGroupId_;
		}
		set
		{
			NewHardSweepGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int NewHardSweepNum
	{
		get
		{
			return NewHardSweepNum_;
		}
		set
		{
			NewHardSweepNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<SweepRewardInfo> SweepRewards => SweepRewards_;

	[DebuggerNonUserCode]
	public RankingListType NewHardRankType
	{
		get
		{
			return NewHardRankType_;
		}
		set
		{
			NewHardRankType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public EquipSeparatorType NewHardES
	{
		get
		{
			return NewHardES_;
		}
		set
		{
			NewHardES_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ACNHDropSoalPreInfo> DropSoalPreviewList => DropSoalPreviewList_;

	public List<ConfigDataAbysslChallengeDamageInfo> GetDamageGroupInfo()
	{
		return DamageGroupInfo;
	}

	public List<ConfigDataAbysslChallengeSweepInfo> GetSweepGroupInfo()
	{
		return SweepGroupInfo;
	}

	public int GetNextSweepStage(int _1)
	{
		int num = SweepGroupInfo.FindIndex((ConfigDataAbysslChallengeSweepInfo configDataAbysslChallengeSweepInfo) => configDataAbysslChallengeSweepInfo.ID == _1);
		if (num <= 0)
		{
			return 0;
		}
		return SweepGroupInfo.get_Item(num - 1).ID;
	}

	public void InitDamageGroupInfo(IEnumerable<ConfigDataAbysslChallengeDamageInfo> _1)
	{
		DamageGroupInfo.Clear();
		DamageGroupInfo.AddRange(_1);
		DamageGroupInfo.Sort((ConfigDataAbysslChallengeDamageInfo configDataAbysslChallengeDamageInfo, ConfigDataAbysslChallengeDamageInfo configDataAbysslChallengeDamageInfo2) => configDataAbysslChallengeDamageInfo.StageIndex.CompareTo(configDataAbysslChallengeDamageInfo2.StageIndex));
	}

	public void InitSweepGroupInfo(IEnumerable<ConfigDataAbysslChallengeSweepInfo> _1)
	{
		SweepGroupInfo.Clear();
		SweepGroupInfo.AddRange(_1);
		SweepGroupInfo.Sort((ConfigDataAbysslChallengeSweepInfo configDataAbysslChallengeSweepInfo, ConfigDataAbysslChallengeSweepInfo configDataAbysslChallengeSweepInfo2) => configDataAbysslChallengeSweepInfo.StageDamage.CompareTo(configDataAbysslChallengeSweepInfo2.StageDamage));
	}

	[DebuggerNonUserCode]
	public ConfigDataAbysslChallengeExtInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataAbysslChallengeExtInfo(ConfigDataAbysslChallengeExtInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		NewHardStartTime_ = _1.NewHardStartTime_;
		NewHardOpenConds_ = _1.NewHardOpenConds_.Clone();
		NewHardOpenPeriod_ = _1.NewHardOpenPeriod_;
		NewHardFirstHalf_ = _1.NewHardFirstHalf_;
		NewHardSecondHalf_ = _1.NewHardSecondHalf_;
		FormationMode_ = _1.FormationMode_;
		NewHardDamageGroupId_ = _1.NewHardDamageGroupId_;
		NewHardSweepGroupId_ = _1.NewHardSweepGroupId_;
		NewHardSweepNum_ = _1.NewHardSweepNum_;
		SweepRewards_ = _1.SweepRewards_.Clone();
		NewHardRankType_ = _1.NewHardRankType_;
		NewHardES_ = _1.NewHardES_;
		DropSoalPreviewList_ = _1.DropSoalPreviewList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataAbysslChallengeExtInfo Clone()
	{
		return new ConfigDataAbysslChallengeExtInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataAbysslChallengeExtInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataAbysslChallengeExtInfo _1)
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
		if (NewHardStartTime != _1.NewHardStartTime)
		{
			return false;
		}
		if (!NewHardOpenConds_.Equals(_1.NewHardOpenConds_))
		{
			return false;
		}
		if (NewHardOpenPeriod != _1.NewHardOpenPeriod)
		{
			return false;
		}
		if (NewHardFirstHalf != _1.NewHardFirstHalf)
		{
			return false;
		}
		if (NewHardSecondHalf != _1.NewHardSecondHalf)
		{
			return false;
		}
		if (FormationMode != _1.FormationMode)
		{
			return false;
		}
		if (NewHardDamageGroupId != _1.NewHardDamageGroupId)
		{
			return false;
		}
		if (NewHardSweepGroupId != _1.NewHardSweepGroupId)
		{
			return false;
		}
		if (NewHardSweepNum != _1.NewHardSweepNum)
		{
			return false;
		}
		if (!SweepRewards_.Equals(_1.SweepRewards_))
		{
			return false;
		}
		if (NewHardRankType != _1.NewHardRankType)
		{
			return false;
		}
		if (NewHardES != _1.NewHardES)
		{
			return false;
		}
		if (!DropSoalPreviewList_.Equals(_1.DropSoalPreviewList_))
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
		if (NewHardStartTime.Length != 0)
		{
			num ^= NewHardStartTime.GetHashCode();
		}
		num ^= NewHardOpenConds_.GetHashCode();
		if (NewHardOpenPeriod != 0)
		{
			num ^= NewHardOpenPeriod.GetHashCode();
		}
		if (NewHardFirstHalf != 0)
		{
			num ^= NewHardFirstHalf.GetHashCode();
		}
		if (NewHardSecondHalf != 0)
		{
			num ^= NewHardSecondHalf.GetHashCode();
		}
		if (FormationMode != 0)
		{
			num ^= FormationMode.GetHashCode();
		}
		if (NewHardDamageGroupId != 0)
		{
			num ^= NewHardDamageGroupId.GetHashCode();
		}
		if (NewHardSweepGroupId != 0)
		{
			num ^= NewHardSweepGroupId.GetHashCode();
		}
		if (NewHardSweepNum != 0)
		{
			num ^= NewHardSweepNum.GetHashCode();
		}
		num ^= SweepRewards_.GetHashCode();
		if (NewHardRankType != RankingListType.RankingListType_None)
		{
			num ^= NewHardRankType.GetHashCode();
		}
		if (NewHardES != EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			num ^= NewHardES.GetHashCode();
		}
		num ^= DropSoalPreviewList_.GetHashCode();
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
		if (NewHardStartTime.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(NewHardStartTime);
		}
		NewHardOpenConds_.WriteTo(_1, _repeated_NewHardOpenConds_codec);
		if (NewHardOpenPeriod != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(NewHardOpenPeriod);
		}
		if (NewHardFirstHalf != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(NewHardFirstHalf);
		}
		if (NewHardSecondHalf != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(NewHardSecondHalf);
		}
		if (FormationMode != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(FormationMode);
		}
		if (NewHardDamageGroupId != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(NewHardDamageGroupId);
		}
		if (NewHardSweepGroupId != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(NewHardSweepGroupId);
		}
		if (NewHardSweepNum != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(NewHardSweepNum);
		}
		SweepRewards_.WriteTo(_1, _repeated_SweepRewards_codec);
		if (NewHardRankType != RankingListType.RankingListType_None)
		{
			_1.WriteRawTag(104);
			_1.WriteEnum((int)NewHardRankType);
		}
		if (NewHardES != EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			_1.WriteRawTag(112);
			_1.WriteEnum((int)NewHardES);
		}
		DropSoalPreviewList_.WriteTo(_1, _repeated_DropSoalPreviewList_codec);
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
		if (NewHardStartTime.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NewHardStartTime);
		}
		num += NewHardOpenConds_.CalculateSize(_repeated_NewHardOpenConds_codec);
		if (NewHardOpenPeriod != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NewHardOpenPeriod);
		}
		if (NewHardFirstHalf != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NewHardFirstHalf);
		}
		if (NewHardSecondHalf != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NewHardSecondHalf);
		}
		if (FormationMode != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FormationMode);
		}
		if (NewHardDamageGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NewHardDamageGroupId);
		}
		if (NewHardSweepGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NewHardSweepGroupId);
		}
		if (NewHardSweepNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NewHardSweepNum);
		}
		num += SweepRewards_.CalculateSize(_repeated_SweepRewards_codec);
		if (NewHardRankType != RankingListType.RankingListType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)NewHardRankType);
		}
		if (NewHardES != EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)NewHardES);
		}
		num += DropSoalPreviewList_.CalculateSize(_repeated_DropSoalPreviewList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataAbysslChallengeExtInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.NewHardStartTime.Length != 0)
		{
			NewHardStartTime = _1.NewHardStartTime;
		}
		if (NewHardOpenConds_ == CommonFields.DefaultConditionInfos)
		{
			NewHardOpenConds_ = CommonFields.TempConditionInfos;
			NewHardOpenConds_.Add(_1.NewHardOpenConds_);
			if (NewHardOpenConds_.Count != 0)
			{
				CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
			}
			else
			{
				NewHardOpenConds_ = CommonFields.DefaultConditionInfos;
			}
		}
		else
		{
			NewHardOpenConds_.Add(_1.NewHardOpenConds_);
		}
		if (_1.NewHardOpenPeriod != 0)
		{
			NewHardOpenPeriod = _1.NewHardOpenPeriod;
		}
		if (_1.NewHardFirstHalf != 0)
		{
			NewHardFirstHalf = _1.NewHardFirstHalf;
		}
		if (_1.NewHardSecondHalf != 0)
		{
			NewHardSecondHalf = _1.NewHardSecondHalf;
		}
		if (_1.FormationMode != 0)
		{
			FormationMode = _1.FormationMode;
		}
		if (_1.NewHardDamageGroupId != 0)
		{
			NewHardDamageGroupId = _1.NewHardDamageGroupId;
		}
		if (_1.NewHardSweepGroupId != 0)
		{
			NewHardSweepGroupId = _1.NewHardSweepGroupId;
		}
		if (_1.NewHardSweepNum != 0)
		{
			NewHardSweepNum = _1.NewHardSweepNum;
		}
		if (SweepRewards_ == CommonFields.DefaultSweepRewardInfos)
		{
			SweepRewards_ = CommonFields.TempSweepRewardInfos;
			SweepRewards_.Add(_1.SweepRewards_);
			if (SweepRewards_.Count != 0)
			{
				CommonFields.TempSweepRewardInfos = new RepeatedField<SweepRewardInfo>();
			}
			else
			{
				SweepRewards_ = CommonFields.DefaultSweepRewardInfos;
			}
		}
		else
		{
			SweepRewards_.Add(_1.SweepRewards_);
		}
		if (_1.NewHardRankType != RankingListType.RankingListType_None)
		{
			NewHardRankType = _1.NewHardRankType;
		}
		if (_1.NewHardES != EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			NewHardES = _1.NewHardES;
		}
		if (DropSoalPreviewList_ == CommonFields.DefaultACNHDropSoalPreInfos)
		{
			DropSoalPreviewList_ = CommonFields.TempACNHDropSoalPreInfos;
			DropSoalPreviewList_.Add(_1.DropSoalPreviewList_);
			if (DropSoalPreviewList_.Count != 0)
			{
				CommonFields.TempACNHDropSoalPreInfos = new RepeatedField<ACNHDropSoalPreInfo>();
			}
			else
			{
				DropSoalPreviewList_ = CommonFields.DefaultACNHDropSoalPreInfos;
			}
		}
		else
		{
			DropSoalPreviewList_.Add(_1.DropSoalPreviewList_);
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
			case 26u:
				NewHardStartTime = string.Intern(_1.ReadString());
				break;
			case 34u:
				if (NewHardOpenConds_ == CommonFields.DefaultConditionInfos)
				{
					NewHardOpenConds_ = CommonFields.TempConditionInfos;
					NewHardOpenConds_.AddEntriesFrom(_1, _repeated_NewHardOpenConds_codec);
					if (NewHardOpenConds_.Count != 0)
					{
						CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
					}
					else
					{
						NewHardOpenConds_ = CommonFields.DefaultConditionInfos;
					}
				}
				else
				{
					NewHardOpenConds_.AddEntriesFrom(_1, _repeated_NewHardOpenConds_codec);
				}
				break;
			case 40u:
				NewHardOpenPeriod = _1.ReadInt32();
				break;
			case 48u:
				NewHardFirstHalf = _1.ReadInt32();
				break;
			case 56u:
				NewHardSecondHalf = _1.ReadInt32();
				break;
			case 64u:
				FormationMode = _1.ReadInt32();
				break;
			case 72u:
				NewHardDamageGroupId = _1.ReadInt32();
				break;
			case 80u:
				NewHardSweepGroupId = _1.ReadInt32();
				break;
			case 88u:
				NewHardSweepNum = _1.ReadInt32();
				break;
			case 98u:
				if (SweepRewards_ == CommonFields.DefaultSweepRewardInfos)
				{
					SweepRewards_ = CommonFields.TempSweepRewardInfos;
					SweepRewards_.AddEntriesFrom(_1, _repeated_SweepRewards_codec);
					if (SweepRewards_.Count != 0)
					{
						CommonFields.TempSweepRewardInfos = new RepeatedField<SweepRewardInfo>();
					}
					else
					{
						SweepRewards_ = CommonFields.DefaultSweepRewardInfos;
					}
				}
				else
				{
					SweepRewards_.AddEntriesFrom(_1, _repeated_SweepRewards_codec);
				}
				break;
			case 104u:
				NewHardRankType_ = (RankingListType)_1.ReadEnum();
				break;
			case 112u:
				NewHardES_ = (EquipSeparatorType)_1.ReadEnum();
				break;
			case 122u:
				if (DropSoalPreviewList_ == CommonFields.DefaultACNHDropSoalPreInfos)
				{
					DropSoalPreviewList_ = CommonFields.TempACNHDropSoalPreInfos;
					DropSoalPreviewList_.AddEntriesFrom(_1, _repeated_DropSoalPreviewList_codec);
					if (DropSoalPreviewList_.Count != 0)
					{
						CommonFields.TempACNHDropSoalPreInfos = new RepeatedField<ACNHDropSoalPreInfo>();
					}
					else
					{
						DropSoalPreviewList_ = CommonFields.DefaultACNHDropSoalPreInfos;
					}
				}
				else
				{
					DropSoalPreviewList_.AddEntriesFrom(_1, _repeated_DropSoalPreviewList_codec);
				}
				break;
			}
		}
	}
}
