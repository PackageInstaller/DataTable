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
	public ProGuildBattleEntityScoreInfo(ProGuildBattleEntityScoreInfo _1)
		: this()
	{
		Version_ = _1.Version_;
		Score_ = _1.Score_;
		Distance_ = _1.Distance_;
		LastScoreUpdateTime_ = _1.LastScoreUpdateTime_;
		ReachDestinationTime_ = _1.ReachDestinationTime_;
		LastBattleStageRank_ = _1.LastBattleStageRank_;
		LastBattleStageDistanceAddByFormation_ = _1.LastBattleStageDistanceAddByFormation_;
		SeasonTotalScore_ = _1.SeasonTotalScore_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGuildBattleEntityScoreInfo Clone()
	{
		return new ProGuildBattleEntityScoreInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProGuildBattleEntityScoreInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGuildBattleEntityScoreInfo _1)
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
		if (LastBattleStageRank != _1.LastBattleStageRank)
		{
			return false;
		}
		if (LastBattleStageDistanceAddByFormation != _1.LastBattleStageDistanceAddByFormation)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Version != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Version);
		}
		if (Score != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Score);
		}
		if (Distance != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Distance);
		}
		if (LastScoreUpdateTime != 0L)
		{
			_1.WriteRawTag(32);
			_1.WriteInt64(LastScoreUpdateTime);
		}
		if (ReachDestinationTime != 0L)
		{
			_1.WriteRawTag(40);
			_1.WriteInt64(ReachDestinationTime);
		}
		if (LastBattleStageRank != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(LastBattleStageRank);
		}
		if (LastBattleStageDistanceAddByFormation != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(LastBattleStageDistanceAddByFormation);
		}
		if (SeasonTotalScore != 0)
		{
			_1.WriteRawTag(64);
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
	public void MergeFrom(ProGuildBattleEntityScoreInfo _1)
	{
		if (_1 != null)
		{
			if (_1.Version != 0)
			{
				Version = _1.Version;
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
			if (_1.LastBattleStageRank != 0)
			{
				LastBattleStageRank = _1.LastBattleStageRank;
			}
			if (_1.LastBattleStageDistanceAddByFormation != 0)
			{
				LastBattleStageDistanceAddByFormation = _1.LastBattleStageDistanceAddByFormation;
			}
			if (_1.SeasonTotalScore != 0)
			{
				SeasonTotalScore = _1.SeasonTotalScore;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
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
				Version = _1.ReadInt32();
				break;
			case 16u:
				Score = _1.ReadInt32();
				break;
			case 24u:
				Distance = _1.ReadInt32();
				break;
			case 32u:
				LastScoreUpdateTime = _1.ReadInt64();
				break;
			case 40u:
				ReachDestinationTime = _1.ReadInt64();
				break;
			case 48u:
				LastBattleStageRank = _1.ReadInt32();
				break;
			case 56u:
				LastBattleStageDistanceAddByFormation = _1.ReadInt32();
				break;
			case 64u:
				SeasonTotalScore = _1.ReadInt32();
				break;
			}
		}
	}
}
