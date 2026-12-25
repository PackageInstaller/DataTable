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
	public MissionDataSectionNtf(MissionDataSectionNtf p1)
		: this()
	{
		Version_ = p1.Version_;
		CompletedMissions_ = p1.CompletedMissions_.Clone();
		ProcessingMissions_ = p1.ProcessingMissions_.Clone();
		InstanceSeed_ = p1.InstanceSeed_;
		NoviceMissionInfos_ = p1.NoviceMissionInfos_.Clone();
		AchievementCompleteCount_ = p1.AchievementCompleteCount_;
		PlayerLevelForLvReward_ = p1.PlayerLevelForLvReward_;
		BattlePassWeeklyMissionNextRefreshTime_ = p1.BattlePassWeeklyMissionNextRefreshTime_;
		WeeklyMissionNextRefreshTime_ = p1.WeeklyMissionNextRefreshTime_;
		NoviceLevelMission_ = ((p1.NoviceLevelMission_ != null) ? p1.NoviceLevelMission_.Clone() : null);
		SBSectWeeklyMissionNextRefreshTime_ = p1.SBSectWeeklyMissionNextRefreshTime_;
		DailyMissionScore_ = p1.DailyMissionScore_;
		DailyMissionScoreRewards_ = p1.DailyMissionScoreRewards_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public MissionDataSectionNtf Clone()
	{
		return new MissionDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as MissionDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(MissionDataSectionNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Version != p1.Version)
		{
			return false;
		}
		if (!CompletedMissions_.Equals(p1.CompletedMissions_))
		{
			return false;
		}
		if (!ProcessingMissions_.Equals(p1.ProcessingMissions_))
		{
			return false;
		}
		if (InstanceSeed != p1.InstanceSeed)
		{
			return false;
		}
		if (!NoviceMissionInfos_.Equals(p1.NoviceMissionInfos_))
		{
			return false;
		}
		if (AchievementCompleteCount != p1.AchievementCompleteCount)
		{
			return false;
		}
		if (PlayerLevelForLvReward != p1.PlayerLevelForLvReward)
		{
			return false;
		}
		if (BattlePassWeeklyMissionNextRefreshTime != p1.BattlePassWeeklyMissionNextRefreshTime)
		{
			return false;
		}
		if (WeeklyMissionNextRefreshTime != p1.WeeklyMissionNextRefreshTime)
		{
			return false;
		}
		if (!object.Equals(NoviceLevelMission, p1.NoviceLevelMission))
		{
			return false;
		}
		if (SBSectWeeklyMissionNextRefreshTime != p1.SBSectWeeklyMissionNextRefreshTime)
		{
			return false;
		}
		if (DailyMissionScore != p1.DailyMissionScore)
		{
			return false;
		}
		if (!DailyMissionScoreRewards_.Equals(p1.DailyMissionScoreRewards_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Version != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteUInt32(Version);
		}
		CompletedMissions_.WriteTo(p1, _repeated_CompletedMissions_codec);
		ProcessingMissions_.WriteTo(p1, _repeated_ProcessingMissions_codec);
		if (InstanceSeed != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(InstanceSeed);
		}
		NoviceMissionInfos_.WriteTo(p1, _repeated_NoviceMissionInfos_codec);
		if (AchievementCompleteCount != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(AchievementCompleteCount);
		}
		if (PlayerLevelForLvReward != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(PlayerLevelForLvReward);
		}
		if (BattlePassWeeklyMissionNextRefreshTime != 0L)
		{
			p1.WriteRawTag(64);
			p1.WriteInt64(BattlePassWeeklyMissionNextRefreshTime);
		}
		if (WeeklyMissionNextRefreshTime != 0L)
		{
			p1.WriteRawTag(72);
			p1.WriteInt64(WeeklyMissionNextRefreshTime);
		}
		if (NoviceLevelMission_ != null)
		{
			p1.WriteRawTag(82);
			p1.WriteMessage(NoviceLevelMission);
		}
		if (SBSectWeeklyMissionNextRefreshTime != 0L)
		{
			p1.WriteRawTag(88);
			p1.WriteInt64(SBSectWeeklyMissionNextRefreshTime);
		}
		if (DailyMissionScore != 0)
		{
			p1.WriteRawTag(96);
			p1.WriteInt32(DailyMissionScore);
		}
		DailyMissionScoreRewards_.WriteTo(p1, _repeated_DailyMissionScoreRewards_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(MissionDataSectionNtf p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Version != 0)
		{
			Version = p1.Version;
		}
		CompletedMissions_.Add(p1.CompletedMissions_);
		ProcessingMissions_.Add(p1.ProcessingMissions_);
		if (p1.InstanceSeed != 0)
		{
			InstanceSeed = p1.InstanceSeed;
		}
		NoviceMissionInfos_.Add(p1.NoviceMissionInfos_);
		if (p1.AchievementCompleteCount != 0)
		{
			AchievementCompleteCount = p1.AchievementCompleteCount;
		}
		if (p1.PlayerLevelForLvReward != 0)
		{
			PlayerLevelForLvReward = p1.PlayerLevelForLvReward;
		}
		if (p1.BattlePassWeeklyMissionNextRefreshTime != 0L)
		{
			BattlePassWeeklyMissionNextRefreshTime = p1.BattlePassWeeklyMissionNextRefreshTime;
		}
		if (p1.WeeklyMissionNextRefreshTime != 0L)
		{
			WeeklyMissionNextRefreshTime = p1.WeeklyMissionNextRefreshTime;
		}
		if (p1.NoviceLevelMission_ != null)
		{
			if (NoviceLevelMission_ == null)
			{
				NoviceLevelMission_ = new ProNoviceLevelMissionInfo();
			}
			NoviceLevelMission.MergeFrom(p1.NoviceLevelMission);
		}
		if (p1.SBSectWeeklyMissionNextRefreshTime != 0L)
		{
			SBSectWeeklyMissionNextRefreshTime = p1.SBSectWeeklyMissionNextRefreshTime;
		}
		if (p1.DailyMissionScore != 0)
		{
			DailyMissionScore = p1.DailyMissionScore;
		}
		DailyMissionScoreRewards_.Add(p1.DailyMissionScoreRewards_);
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
			case 8u:
				Version = p1.ReadUInt32();
				break;
			case 16u:
			case 18u:
				CompletedMissions_.AddEntriesFrom(p1, _repeated_CompletedMissions_codec);
				break;
			case 26u:
				ProcessingMissions_.AddEntriesFrom(p1, _repeated_ProcessingMissions_codec);
				break;
			case 32u:
				InstanceSeed = p1.ReadInt32();
				break;
			case 42u:
				NoviceMissionInfos_.AddEntriesFrom(p1, _repeated_NoviceMissionInfos_codec);
				break;
			case 48u:
				AchievementCompleteCount = p1.ReadInt32();
				break;
			case 56u:
				PlayerLevelForLvReward = p1.ReadInt32();
				break;
			case 64u:
				BattlePassWeeklyMissionNextRefreshTime = p1.ReadInt64();
				break;
			case 72u:
				WeeklyMissionNextRefreshTime = p1.ReadInt64();
				break;
			case 82u:
				if (NoviceLevelMission_ == null)
				{
					NoviceLevelMission_ = new ProNoviceLevelMissionInfo();
				}
				p1.ReadMessage(NoviceLevelMission_);
				break;
			case 88u:
				SBSectWeeklyMissionNextRefreshTime = p1.ReadInt64();
				break;
			case 96u:
				DailyMissionScore = p1.ReadInt32();
				break;
			case 104u:
			case 106u:
				DailyMissionScoreRewards_.AddEntriesFrom(p1, _repeated_DailyMissionScoreRewards_codec);
				break;
			}
		}
	}
}
