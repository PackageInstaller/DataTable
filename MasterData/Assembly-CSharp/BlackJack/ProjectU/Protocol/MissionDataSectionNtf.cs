using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class MissionDataSectionNtf : IMessage<MissionDataSectionNtf>, IMessage, IEquatable<MissionDataSectionNtf>, IDeepCloneable<MissionDataSectionNtf>
{
	private static readonly MessageParser<MissionDataSectionNtf> _parser = new MessageParser<MissionDataSectionNtf>(() => new MissionDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private uint Version_;

	public const int CompletedMissionsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_CompletedMissions_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> CompletedMissions_ = new RepeatedField<int>();

	public const int ProcessingMissionsFieldNumber = 3;

	private static readonly FieldCodec<ProProcessingMissionInfo> _repeated_ProcessingMissions_codec = FieldCodec.ForMessage(26u, ProProcessingMissionInfo.Parser);

	private readonly RepeatedField<ProProcessingMissionInfo> ProcessingMissions_ = new RepeatedField<ProProcessingMissionInfo>();

	public const int InstanceSeedFieldNumber = 4;

	private int InstanceSeed_;

	public const int NoviceMissionInfosFieldNumber = 5;

	private static readonly FieldCodec<ProNoviceMissionInfo> _repeated_NoviceMissionInfos_codec = FieldCodec.ForMessage(42u, ProNoviceMissionInfo.Parser);

	private readonly RepeatedField<ProNoviceMissionInfo> NoviceMissionInfos_ = new RepeatedField<ProNoviceMissionInfo>();

	public const int AchievementCompleteCountFieldNumber = 6;

	private int AchievementCompleteCount_;

	public const int PlayerLevelForLvRewardFieldNumber = 7;

	private int PlayerLevelForLvReward_;

	public const int BattlePassWeeklyMissionNextRefreshTimeFieldNumber = 8;

	private long BattlePassWeeklyMissionNextRefreshTime_;

	public const int WeeklyMissionNextRefreshTimeFieldNumber = 9;

	private long WeeklyMissionNextRefreshTime_;

	public const int NoviceLevelMissionFieldNumber = 10;

	private ProNoviceLevelMissionInfo NoviceLevelMission_;

	public const int SBSectWeeklyMissionNextRefreshTimeFieldNumber = 11;

	private long SBSectWeeklyMissionNextRefreshTime_;

	public const int DailyMissionScoreFieldNumber = 12;

	private int DailyMissionScore_;

	public const int DailyMissionScoreRewardsFieldNumber = 13;

	private static readonly FieldCodec<int> _repeated_DailyMissionScoreRewards_codec = FieldCodec.ForInt32(106u);

	private readonly RepeatedField<int> DailyMissionScoreRewards_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<MissionDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(14);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public uint Version
	{
		get
		{
			return Version_;
		}
		set
		{
			Version_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> CompletedMissions => CompletedMissions_;

	[DebuggerNonUserCode]
	public RepeatedField<ProProcessingMissionInfo> ProcessingMissions => ProcessingMissions_;

	[DebuggerNonUserCode]
	public int InstanceSeed
	{
		get
		{
			return InstanceSeed_;
		}
		set
		{
			InstanceSeed_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProNoviceMissionInfo> NoviceMissionInfos => NoviceMissionInfos_;

	[DebuggerNonUserCode]
	public int AchievementCompleteCount
	{
		get
		{
			return AchievementCompleteCount_;
		}
		set
		{
			AchievementCompleteCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PlayerLevelForLvReward
	{
		get
		{
			return PlayerLevelForLvReward_;
		}
		set
		{
			PlayerLevelForLvReward_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long BattlePassWeeklyMissionNextRefreshTime
	{
		get
		{
			return BattlePassWeeklyMissionNextRefreshTime_;
		}
		set
		{
			BattlePassWeeklyMissionNextRefreshTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long WeeklyMissionNextRefreshTime
	{
		get
		{
			return WeeklyMissionNextRefreshTime_;
		}
		set
		{
			WeeklyMissionNextRefreshTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProNoviceLevelMissionInfo NoviceLevelMission
	{
		get
		{
			return NoviceLevelMission_;
		}
		set
		{
			NoviceLevelMission_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long SBSectWeeklyMissionNextRefreshTime
	{
		get
		{
			return SBSectWeeklyMissionNextRefreshTime_;
		}
		set
		{
			SBSectWeeklyMissionNextRefreshTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DailyMissionScore
	{
		get
		{
			return DailyMissionScore_;
		}
		set
		{
			DailyMissionScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> DailyMissionScoreRewards => DailyMissionScoreRewards_;

	[DebuggerNonUserCode]
	public MissionDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public MissionDataSectionNtf(MissionDataSectionNtf _1)
		: this()
	{
		Version_ = _1.Version_;
		CompletedMissions_ = _1.CompletedMissions_.Clone();
		ProcessingMissions_ = _1.ProcessingMissions_.Clone();
		InstanceSeed_ = _1.InstanceSeed_;
		NoviceMissionInfos_ = _1.NoviceMissionInfos_.Clone();
		AchievementCompleteCount_ = _1.AchievementCompleteCount_;
		PlayerLevelForLvReward_ = _1.PlayerLevelForLvReward_;
		BattlePassWeeklyMissionNextRefreshTime_ = _1.BattlePassWeeklyMissionNextRefreshTime_;
		WeeklyMissionNextRefreshTime_ = _1.WeeklyMissionNextRefreshTime_;
		NoviceLevelMission_ = ((_1.NoviceLevelMission_ != null) ? _1.NoviceLevelMission_.Clone() : null);
		SBSectWeeklyMissionNextRefreshTime_ = _1.SBSectWeeklyMissionNextRefreshTime_;
		DailyMissionScore_ = _1.DailyMissionScore_;
		DailyMissionScoreRewards_ = _1.DailyMissionScoreRewards_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public MissionDataSectionNtf Clone()
	{
		return new MissionDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as MissionDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(MissionDataSectionNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Version != _1.Version)
		{
			return false;
		}
		if (!CompletedMissions_.Equals(_1.CompletedMissions_))
		{
			return false;
		}
		if (!ProcessingMissions_.Equals(_1.ProcessingMissions_))
		{
			return false;
		}
		if (InstanceSeed != _1.InstanceSeed)
		{
			return false;
		}
		if (!NoviceMissionInfos_.Equals(_1.NoviceMissionInfos_))
		{
			return false;
		}
		if (AchievementCompleteCount != _1.AchievementCompleteCount)
		{
			return false;
		}
		if (PlayerLevelForLvReward != _1.PlayerLevelForLvReward)
		{
			return false;
		}
		if (BattlePassWeeklyMissionNextRefreshTime != _1.BattlePassWeeklyMissionNextRefreshTime)
		{
			return false;
		}
		if (WeeklyMissionNextRefreshTime != _1.WeeklyMissionNextRefreshTime)
		{
			return false;
		}
		if (!object.Equals(NoviceLevelMission, _1.NoviceLevelMission))
		{
			return false;
		}
		if (SBSectWeeklyMissionNextRefreshTime != _1.SBSectWeeklyMissionNextRefreshTime)
		{
			return false;
		}
		if (DailyMissionScore != _1.DailyMissionScore)
		{
			return false;
		}
		if (!DailyMissionScoreRewards_.Equals(_1.DailyMissionScoreRewards_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Version != 0)
		{
			num ^= Version.GetHashCode();
		}
		num ^= CompletedMissions_.GetHashCode();
		num ^= ProcessingMissions_.GetHashCode();
		if (InstanceSeed != 0)
		{
			num ^= InstanceSeed.GetHashCode();
		}
		num ^= NoviceMissionInfos_.GetHashCode();
		if (AchievementCompleteCount != 0)
		{
			num ^= AchievementCompleteCount.GetHashCode();
		}
		if (PlayerLevelForLvReward != 0)
		{
			num ^= PlayerLevelForLvReward.GetHashCode();
		}
		if (BattlePassWeeklyMissionNextRefreshTime != 0L)
		{
			num ^= BattlePassWeeklyMissionNextRefreshTime.GetHashCode();
		}
		if (WeeklyMissionNextRefreshTime != 0L)
		{
			num ^= WeeklyMissionNextRefreshTime.GetHashCode();
		}
		if (NoviceLevelMission_ != null)
		{
			num ^= NoviceLevelMission.GetHashCode();
		}
		if (SBSectWeeklyMissionNextRefreshTime != 0L)
		{
			num ^= SBSectWeeklyMissionNextRefreshTime.GetHashCode();
		}
		if (DailyMissionScore != 0)
		{
			num ^= DailyMissionScore.GetHashCode();
		}
		num ^= DailyMissionScoreRewards_.GetHashCode();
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
		if (Version != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteUInt32(Version);
		}
		CompletedMissions_.WriteTo(_1, _repeated_CompletedMissions_codec);
		ProcessingMissions_.WriteTo(_1, _repeated_ProcessingMissions_codec);
		if (InstanceSeed != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(InstanceSeed);
		}
		NoviceMissionInfos_.WriteTo(_1, _repeated_NoviceMissionInfos_codec);
		if (AchievementCompleteCount != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(AchievementCompleteCount);
		}
		if (PlayerLevelForLvReward != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(PlayerLevelForLvReward);
		}
		if (BattlePassWeeklyMissionNextRefreshTime != 0L)
		{
			_1.WriteRawTag(64);
			_1.WriteInt64(BattlePassWeeklyMissionNextRefreshTime);
		}
		if (WeeklyMissionNextRefreshTime != 0L)
		{
			_1.WriteRawTag(72);
			_1.WriteInt64(WeeklyMissionNextRefreshTime);
		}
		if (NoviceLevelMission_ != null)
		{
			_1.WriteRawTag(82);
			_1.WriteMessage(NoviceLevelMission);
		}
		if (SBSectWeeklyMissionNextRefreshTime != 0L)
		{
			_1.WriteRawTag(88);
			_1.WriteInt64(SBSectWeeklyMissionNextRefreshTime);
		}
		if (DailyMissionScore != 0)
		{
			_1.WriteRawTag(96);
			_1.WriteInt32(DailyMissionScore);
		}
		DailyMissionScoreRewards_.WriteTo(_1, _repeated_DailyMissionScoreRewards_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Version != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(Version);
		}
		num += CompletedMissions_.CalculateSize(_repeated_CompletedMissions_codec);
		num += ProcessingMissions_.CalculateSize(_repeated_ProcessingMissions_codec);
		if (InstanceSeed != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InstanceSeed);
		}
		num += NoviceMissionInfos_.CalculateSize(_repeated_NoviceMissionInfos_codec);
		if (AchievementCompleteCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AchievementCompleteCount);
		}
		if (PlayerLevelForLvReward != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayerLevelForLvReward);
		}
		if (BattlePassWeeklyMissionNextRefreshTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(BattlePassWeeklyMissionNextRefreshTime);
		}
		if (WeeklyMissionNextRefreshTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(WeeklyMissionNextRefreshTime);
		}
		if (NoviceLevelMission_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NoviceLevelMission);
		}
		if (SBSectWeeklyMissionNextRefreshTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(SBSectWeeklyMissionNextRefreshTime);
		}
		if (DailyMissionScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DailyMissionScore);
		}
		num += DailyMissionScoreRewards_.CalculateSize(_repeated_DailyMissionScoreRewards_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MissionDataSectionNtf _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Version != 0)
		{
			Version = _1.Version;
		}
		CompletedMissions_.Add(_1.CompletedMissions_);
		ProcessingMissions_.Add(_1.ProcessingMissions_);
		if (_1.InstanceSeed != 0)
		{
			InstanceSeed = _1.InstanceSeed;
		}
		NoviceMissionInfos_.Add(_1.NoviceMissionInfos_);
		if (_1.AchievementCompleteCount != 0)
		{
			AchievementCompleteCount = _1.AchievementCompleteCount;
		}
		if (_1.PlayerLevelForLvReward != 0)
		{
			PlayerLevelForLvReward = _1.PlayerLevelForLvReward;
		}
		if (_1.BattlePassWeeklyMissionNextRefreshTime != 0L)
		{
			BattlePassWeeklyMissionNextRefreshTime = _1.BattlePassWeeklyMissionNextRefreshTime;
		}
		if (_1.WeeklyMissionNextRefreshTime != 0L)
		{
			WeeklyMissionNextRefreshTime = _1.WeeklyMissionNextRefreshTime;
		}
		if (_1.NoviceLevelMission_ != null)
		{
			if (NoviceLevelMission_ == null)
			{
				NoviceLevelMission_ = new ProNoviceLevelMissionInfo();
			}
			NoviceLevelMission.MergeFrom(_1.NoviceLevelMission);
		}
		if (_1.SBSectWeeklyMissionNextRefreshTime != 0L)
		{
			SBSectWeeklyMissionNextRefreshTime = _1.SBSectWeeklyMissionNextRefreshTime;
		}
		if (_1.DailyMissionScore != 0)
		{
			DailyMissionScore = _1.DailyMissionScore;
		}
		DailyMissionScoreRewards_.Add(_1.DailyMissionScoreRewards_);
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
			case 8u:
				Version = _1.ReadUInt32();
				break;
			case 16u:
			case 18u:
				CompletedMissions_.AddEntriesFrom(_1, _repeated_CompletedMissions_codec);
				break;
			case 26u:
				ProcessingMissions_.AddEntriesFrom(_1, _repeated_ProcessingMissions_codec);
				break;
			case 32u:
				InstanceSeed = _1.ReadInt32();
				break;
			case 42u:
				NoviceMissionInfos_.AddEntriesFrom(_1, _repeated_NoviceMissionInfos_codec);
				break;
			case 48u:
				AchievementCompleteCount = _1.ReadInt32();
				break;
			case 56u:
				PlayerLevelForLvReward = _1.ReadInt32();
				break;
			case 64u:
				BattlePassWeeklyMissionNextRefreshTime = _1.ReadInt64();
				break;
			case 72u:
				WeeklyMissionNextRefreshTime = _1.ReadInt64();
				break;
			case 82u:
				if (NoviceLevelMission_ == null)
				{
					NoviceLevelMission_ = new ProNoviceLevelMissionInfo();
				}
				_1.ReadMessage(NoviceLevelMission_);
				break;
			case 88u:
				SBSectWeeklyMissionNextRefreshTime = _1.ReadInt64();
				break;
			case 96u:
				DailyMissionScore = _1.ReadInt32();
				break;
			case 104u:
			case 106u:
				DailyMissionScoreRewards_.AddEntriesFrom(_1, _repeated_DailyMissionScoreRewards_codec);
				break;
			}
		}
	}
}
