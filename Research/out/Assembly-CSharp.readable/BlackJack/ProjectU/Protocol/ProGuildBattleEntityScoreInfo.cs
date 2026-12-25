using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProGuildBattleEntityScoreInfo : IMessage<ProGuildBattleEntityScoreInfo>, IMessage, IEquatable<ProGuildBattleEntityScoreInfo>, IDeepCloneable<ProGuildBattleEntityScoreInfo>
{
	private static readonly MessageParser<ProGuildBattleEntityScoreInfo> _parser = new MessageParser<ProGuildBattleEntityScoreInfo>(() => new ProGuildBattleEntityScoreInfo());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private int Version_;

	public const int ScoreFieldNumber = 2;

	private int Score_;

	public const int DistanceFieldNumber = 3;

	private int Distance_;

	public const int LastScoreUpdateTimeFieldNumber = 4;

	private long LastScoreUpdateTime_;

	public const int ReachDestinationTimeFieldNumber = 5;

	private long ReachDestinationTime_;

	public const int LastBattleStageRankFieldNumber = 6;

	private int LastBattleStageRank_;

	public const int LastBattleStageDistanceAddByFormationFieldNumber = 7;

	private int LastBattleStageDistanceAddByFormation_;

	public const int SeasonTotalScoreFieldNumber = 8;

	private int SeasonTotalScore_;

	[DebuggerNonUserCode]
	public static MessageParser<ProGuildBattleEntityScoreInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(248);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Version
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
	public int LastBattleStageRank
	{
		get
		{
			return LastBattleStageRank_;
		}
		set
		{
			LastBattleStageRank_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LastBattleStageDistanceAddByFormation
	{
		get
		{
			return LastBattleStageDistanceAddByFormation_;
		}
		set
		{
			LastBattleStageDistanceAddByFormation_ = value;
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
	public ProGuildBattleEntityScoreInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProGuildBattleEntityScoreInfo(ProGuildBattleEntityScoreInfo p1)
		: this()
	{
		Version_ = p1.Version_;
		Score_ = p1.Score_;
		Distance_ = p1.Distance_;
		LastScoreUpdateTime_ = p1.LastScoreUpdateTime_;
		ReachDestinationTime_ = p1.ReachDestinationTime_;
		LastBattleStageRank_ = p1.LastBattleStageRank_;
		LastBattleStageDistanceAddByFormation_ = p1.LastBattleStageDistanceAddByFormation_;
		SeasonTotalScore_ = p1.SeasonTotalScore_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGuildBattleEntityScoreInfo Clone()
	{
		return new ProGuildBattleEntityScoreInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProGuildBattleEntityScoreInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGuildBattleEntityScoreInfo p1)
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
		if (LastBattleStageRank != p1.LastBattleStageRank)
		{
			return false;
		}
		if (LastBattleStageDistanceAddByFormation != p1.LastBattleStageDistanceAddByFormation)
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
		if (Version != 0)
		{
			num ^= Version.GetHashCode();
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
		if (LastBattleStageRank != 0)
		{
			num ^= LastBattleStageRank.GetHashCode();
		}
		if (LastBattleStageDistanceAddByFormation != 0)
		{
			num ^= LastBattleStageDistanceAddByFormation.GetHashCode();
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
		if (Version != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Version);
		}
		if (Score != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Score);
		}
		if (Distance != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Distance);
		}
		if (LastScoreUpdateTime != 0L)
		{
			p1.WriteRawTag(32);
			p1.WriteInt64(LastScoreUpdateTime);
		}
		if (ReachDestinationTime != 0L)
		{
			p1.WriteRawTag(40);
			p1.WriteInt64(ReachDestinationTime);
		}
		if (LastBattleStageRank != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(LastBattleStageRank);
		}
		if (LastBattleStageDistanceAddByFormation != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(LastBattleStageDistanceAddByFormation);
		}
		if (SeasonTotalScore != 0)
		{
			p1.WriteRawTag(64);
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
		if (Version != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Version);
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
		if (LastBattleStageRank != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LastBattleStageRank);
		}
		if (LastBattleStageDistanceAddByFormation != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LastBattleStageDistanceAddByFormation);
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
	public void MergeFrom(ProGuildBattleEntityScoreInfo p1)
	{
		if (p1 != null)
		{
			if (p1.Version != 0)
			{
				Version = p1.Version;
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
			if (p1.LastBattleStageRank != 0)
			{
				LastBattleStageRank = p1.LastBattleStageRank;
			}
			if (p1.LastBattleStageDistanceAddByFormation != 0)
			{
				LastBattleStageDistanceAddByFormation = p1.LastBattleStageDistanceAddByFormation;
			}
			if (p1.SeasonTotalScore != 0)
			{
				SeasonTotalScore = p1.SeasonTotalScore;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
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
				Version = p1.ReadInt32();
				break;
			case 16u:
				Score = p1.ReadInt32();
				break;
			case 24u:
				Distance = p1.ReadInt32();
				break;
			case 32u:
				LastScoreUpdateTime = p1.ReadInt64();
				break;
			case 40u:
				ReachDestinationTime = p1.ReadInt64();
				break;
			case 48u:
				LastBattleStageRank = p1.ReadInt32();
				break;
			case 56u:
				LastBattleStageDistanceAddByFormation = p1.ReadInt32();
				break;
			case 64u:
				SeasonTotalScore = p1.ReadInt32();
				break;
			}
		}
	}
}
