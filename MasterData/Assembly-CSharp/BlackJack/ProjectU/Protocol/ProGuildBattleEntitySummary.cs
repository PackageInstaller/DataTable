using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProGuildBattleEntitySummary : IMessage<ProGuildBattleEntitySummary>, IMessage, IEquatable<ProGuildBattleEntitySummary>, IDeepCloneable<ProGuildBattleEntitySummary>
{
	private static readonly MessageParser<ProGuildBattleEntitySummary> _parser = new MessageParser<ProGuildBattleEntitySummary>(() => new ProGuildBattleEntitySummary());

	private UnknownFieldSet _unknownFields;

	public const int GuildInfoFieldNumber = 1;

	private ProGuildSimpleInfo GuildInfo_;

	public const int IsRobotFieldNumber = 2;

	private bool IsRobot_;

	public const int GradeScoreFieldNumber = 3;

	private int GradeScore_;

	public const int ScoreFieldNumber = 4;

	private int Score_;

	public const int DistanceFieldNumber = 5;

	private int Distance_;

	public const int LastScoreUpdateTimeFieldNumber = 6;

	private long LastScoreUpdateTime_;

	public const int ReachDestinationTimeFieldNumber = 7;

	private long ReachDestinationTime_;

	public const int DefFormationIndexBreakCountFieldNumber = 8;

	private int DefFormationIndexBreakCount_;

	public const int SeasonTotalScoreFieldNumber = 9;

	private int SeasonTotalScore_;

	[DebuggerNonUserCode]
	public static MessageParser<ProGuildBattleEntitySummary> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(249);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProGuildSimpleInfo GuildInfo
	{
		get
		{
			return GuildInfo_;
		}
		set
		{
			GuildInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsRobot
	{
		get
		{
			return IsRobot_;
		}
		set
		{
			IsRobot_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GradeScore
	{
		get
		{
			return GradeScore_;
		}
		set
		{
			GradeScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Score
	{
		get
		{
			return Score_;
		}
		set
		{
			Score_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Distance
	{
		get
		{
			return Distance_;
		}
		set
		{
			Distance_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long LastScoreUpdateTime
	{
		get
		{
			return LastScoreUpdateTime_;
		}
		set
		{
			LastScoreUpdateTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long ReachDestinationTime
	{
		get
		{
			return ReachDestinationTime_;
		}
		set
		{
			ReachDestinationTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DefFormationIndexBreakCount
	{
		get
		{
			return DefFormationIndexBreakCount_;
		}
		set
		{
			DefFormationIndexBreakCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SeasonTotalScore
	{
		get
		{
			return SeasonTotalScore_;
		}
		set
		{
			SeasonTotalScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProGuildBattleEntitySummary()
	{
	}

	[DebuggerNonUserCode]
	public ProGuildBattleEntitySummary(ProGuildBattleEntitySummary p1)
		: this()
	{
		GuildInfo_ = ((p1.GuildInfo_ != null) ? p1.GuildInfo_.Clone() : null);
		IsRobot_ = p1.IsRobot_;
		GradeScore_ = p1.GradeScore_;
		Score_ = p1.Score_;
		Distance_ = p1.Distance_;
		LastScoreUpdateTime_ = p1.LastScoreUpdateTime_;
		ReachDestinationTime_ = p1.ReachDestinationTime_;
		DefFormationIndexBreakCount_ = p1.DefFormationIndexBreakCount_;
		SeasonTotalScore_ = p1.SeasonTotalScore_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGuildBattleEntitySummary Clone()
	{
		return new ProGuildBattleEntitySummary(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProGuildBattleEntitySummary);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGuildBattleEntitySummary p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!object.Equals(GuildInfo, p1.GuildInfo))
		{
			return false;
		}
		if (IsRobot != p1.IsRobot)
		{
			return false;
		}
		if (GradeScore != p1.GradeScore)
		{
			return false;
		}
		if (Score != p1.Score)
		{
			return false;
		}
		if (Distance != p1.Distance)
		{
			return false;
		}
		if (LastScoreUpdateTime != p1.LastScoreUpdateTime)
		{
			return false;
		}
		if (ReachDestinationTime != p1.ReachDestinationTime)
		{
			return false;
		}
		if (DefFormationIndexBreakCount != p1.DefFormationIndexBreakCount)
		{
			return false;
		}
		if (SeasonTotalScore != p1.SeasonTotalScore)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GuildInfo_ != null)
		{
			num ^= GuildInfo.GetHashCode();
		}
		if (IsRobot)
		{
			num ^= IsRobot.GetHashCode();
		}
		if (GradeScore != 0)
		{
			num ^= GradeScore.GetHashCode();
		}
		if (Score != 0)
		{
			num ^= Score.GetHashCode();
		}
		if (Distance != 0)
		{
			num ^= Distance.GetHashCode();
		}
		if (LastScoreUpdateTime != 0L)
		{
			num ^= LastScoreUpdateTime.GetHashCode();
		}
		if (ReachDestinationTime != 0L)
		{
			num ^= ReachDestinationTime.GetHashCode();
		}
		if (DefFormationIndexBreakCount != 0)
		{
			num ^= DefFormationIndexBreakCount.GetHashCode();
		}
		if (SeasonTotalScore != 0)
		{
			num ^= SeasonTotalScore.GetHashCode();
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
		if (GuildInfo_ != null)
		{
			p1.WriteRawTag(10);
			p1.WriteMessage(GuildInfo);
		}
		if (IsRobot)
		{
			p1.WriteRawTag(16);
			p1.WriteBool(IsRobot);
		}
		if (GradeScore != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(GradeScore);
		}
		if (Score != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Score);
		}
		if (Distance != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(Distance);
		}
		if (LastScoreUpdateTime != 0L)
		{
			p1.WriteRawTag(48);
			p1.WriteInt64(LastScoreUpdateTime);
		}
		if (ReachDestinationTime != 0L)
		{
			p1.WriteRawTag(56);
			p1.WriteInt64(ReachDestinationTime);
		}
		if (DefFormationIndexBreakCount != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(DefFormationIndexBreakCount);
		}
		if (SeasonTotalScore != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(SeasonTotalScore);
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
		if (GuildInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GuildInfo);
		}
		if (IsRobot)
		{
			num += 2;
		}
		if (GradeScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GradeScore);
		}
		if (Score != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Score);
		}
		if (Distance != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Distance);
		}
		if (LastScoreUpdateTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LastScoreUpdateTime);
		}
		if (ReachDestinationTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ReachDestinationTime);
		}
		if (DefFormationIndexBreakCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DefFormationIndexBreakCount);
		}
		if (SeasonTotalScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SeasonTotalScore);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProGuildBattleEntitySummary p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.GuildInfo_ != null)
		{
			if (GuildInfo_ == null)
			{
				GuildInfo_ = new ProGuildSimpleInfo();
			}
			GuildInfo.MergeFrom(p1.GuildInfo);
		}
		if (p1.IsRobot)
		{
			IsRobot = p1.IsRobot;
		}
		if (p1.GradeScore != 0)
		{
			GradeScore = p1.GradeScore;
		}
		if (p1.Score != 0)
		{
			Score = p1.Score;
		}
		if (p1.Distance != 0)
		{
			Distance = p1.Distance;
		}
		if (p1.LastScoreUpdateTime != 0L)
		{
			LastScoreUpdateTime = p1.LastScoreUpdateTime;
		}
		if (p1.ReachDestinationTime != 0L)
		{
			ReachDestinationTime = p1.ReachDestinationTime;
		}
		if (p1.DefFormationIndexBreakCount != 0)
		{
			DefFormationIndexBreakCount = p1.DefFormationIndexBreakCount;
		}
		if (p1.SeasonTotalScore != 0)
		{
			SeasonTotalScore = p1.SeasonTotalScore;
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
			case 10u:
				if (GuildInfo_ == null)
				{
					GuildInfo_ = new ProGuildSimpleInfo();
				}
				p1.ReadMessage(GuildInfo_);
				break;
			case 16u:
				IsRobot = p1.ReadBool();
				break;
			case 24u:
				GradeScore = p1.ReadInt32();
				break;
			case 32u:
				Score = p1.ReadInt32();
				break;
			case 40u:
				Distance = p1.ReadInt32();
				break;
			case 48u:
				LastScoreUpdateTime = p1.ReadInt64();
				break;
			case 56u:
				ReachDestinationTime = p1.ReadInt64();
				break;
			case 64u:
				DefFormationIndexBreakCount = p1.ReadInt32();
				break;
			case 72u:
				SeasonTotalScore = p1.ReadInt32();
				break;
			}
		}
	}
}
