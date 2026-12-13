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
	public ProGuildBattleEntitySummary(ProGuildBattleEntitySummary _1)
		: this()
	{
		GuildInfo_ = ((_1.GuildInfo_ != null) ? _1.GuildInfo_.Clone() : null);
		IsRobot_ = _1.IsRobot_;
		GradeScore_ = _1.GradeScore_;
		Score_ = _1.Score_;
		Distance_ = _1.Distance_;
		LastScoreUpdateTime_ = _1.LastScoreUpdateTime_;
		ReachDestinationTime_ = _1.ReachDestinationTime_;
		DefFormationIndexBreakCount_ = _1.DefFormationIndexBreakCount_;
		SeasonTotalScore_ = _1.SeasonTotalScore_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGuildBattleEntitySummary Clone()
	{
		return new ProGuildBattleEntitySummary(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProGuildBattleEntitySummary);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGuildBattleEntitySummary _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!object.Equals(GuildInfo, _1.GuildInfo))
		{
			return false;
		}
		if (IsRobot != _1.IsRobot)
		{
			return false;
		}
		if (GradeScore != _1.GradeScore)
		{
			return false;
		}
		if (Score != _1.Score)
		{
			return false;
		}
		if (Distance != _1.Distance)
		{
			return false;
		}
		if (LastScoreUpdateTime != _1.LastScoreUpdateTime)
		{
			return false;
		}
		if (ReachDestinationTime != _1.ReachDestinationTime)
		{
			return false;
		}
		if (DefFormationIndexBreakCount != _1.DefFormationIndexBreakCount)
		{
			return false;
		}
		if (SeasonTotalScore != _1.SeasonTotalScore)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (GuildInfo_ != null)
		{
			_1.WriteRawTag(10);
			_1.WriteMessage(GuildInfo);
		}
		if (IsRobot)
		{
			_1.WriteRawTag(16);
			_1.WriteBool(IsRobot);
		}
		if (GradeScore != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(GradeScore);
		}
		if (Score != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Score);
		}
		if (Distance != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(Distance);
		}
		if (LastScoreUpdateTime != 0L)
		{
			_1.WriteRawTag(48);
			_1.WriteInt64(LastScoreUpdateTime);
		}
		if (ReachDestinationTime != 0L)
		{
			_1.WriteRawTag(56);
			_1.WriteInt64(ReachDestinationTime);
		}
		if (DefFormationIndexBreakCount != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(DefFormationIndexBreakCount);
		}
		if (SeasonTotalScore != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(SeasonTotalScore);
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
	public void MergeFrom(ProGuildBattleEntitySummary _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.GuildInfo_ != null)
		{
			if (GuildInfo_ == null)
			{
				GuildInfo_ = new ProGuildSimpleInfo();
			}
			GuildInfo.MergeFrom(_1.GuildInfo);
		}
		if (_1.IsRobot)
		{
			IsRobot = _1.IsRobot;
		}
		if (_1.GradeScore != 0)
		{
			GradeScore = _1.GradeScore;
		}
		if (_1.Score != 0)
		{
			Score = _1.Score;
		}
		if (_1.Distance != 0)
		{
			Distance = _1.Distance;
		}
		if (_1.LastScoreUpdateTime != 0L)
		{
			LastScoreUpdateTime = _1.LastScoreUpdateTime;
		}
		if (_1.ReachDestinationTime != 0L)
		{
			ReachDestinationTime = _1.ReachDestinationTime;
		}
		if (_1.DefFormationIndexBreakCount != 0)
		{
			DefFormationIndexBreakCount = _1.DefFormationIndexBreakCount;
		}
		if (_1.SeasonTotalScore != 0)
		{
			SeasonTotalScore = _1.SeasonTotalScore;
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
			case 10u:
				if (GuildInfo_ == null)
				{
					GuildInfo_ = new ProGuildSimpleInfo();
				}
				_1.ReadMessage(GuildInfo_);
				break;
			case 16u:
				IsRobot = _1.ReadBool();
				break;
			case 24u:
				GradeScore = _1.ReadInt32();
				break;
			case 32u:
				Score = _1.ReadInt32();
				break;
			case 40u:
				Distance = _1.ReadInt32();
				break;
			case 48u:
				LastScoreUpdateTime = _1.ReadInt64();
				break;
			case 56u:
				ReachDestinationTime = _1.ReadInt64();
				break;
			case 64u:
				DefFormationIndexBreakCount = _1.ReadInt32();
				break;
			case 72u:
				SeasonTotalScore = _1.ReadInt32();
				break;
			}
		}
	}
}
