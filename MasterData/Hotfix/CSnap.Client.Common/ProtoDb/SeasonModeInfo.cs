using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public sealed class SeasonModeInfo : IMessage<SeasonModeInfo>, IMessage, IEquatable<SeasonModeInfo>, IDeepCloneable<SeasonModeInfo>
{
	private static readonly MessageParser<SeasonModeInfo> _parser = new MessageParser<SeasonModeInfo>(() => new SeasonModeInfo());

	private UnknownFieldSet _unknownFields;

	public const int SeasonIdFieldNumber = 1;

	private int seasonId_;

	public const int LobbyModeIdFieldNumber = 2;

	private int lobbyModeId_;

	public const int ScoreFieldNumber = 3;

	private long score_;

	public const int DanFieldNumber = 4;

	private int dan_;

	public const int WinningStreakFieldNumber = 7;

	private int winningStreak_;

	public const int LastSettleTimeFieldNumber = 8;

	private long lastSettleTime_;

	public const int MaxScoreFieldNumber = 10;

	private long maxScore_;

	public const int MaxDanFieldNumber = 11;

	private int maxDan_;

	public const int SeasonBeginShowFieldNumber = 12;

	private long seasonBeginShow_;

	public const int HasGainedDanRewardFieldNumber = 13;

	private static readonly FieldCodec<int> _repeated_hasGainedDanReward_codec = FieldCodec.ForInt32(106u);

	private readonly RepeatedField<int> hasGainedDanReward_ = new RepeatedField<int>();

	public const int SettleRewardFieldNumber = 15;

	private static readonly MapField<int, long>.Codec _map_settleReward_codec = new MapField<int, long>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt64(16u), 122u);

	private readonly MapField<int, long> settleReward_ = new MapField<int, long>();

	public const int LastDemotionCheckTimeFieldNumber = 16;

	private long lastDemotionCheckTime_;

	public const int RecentWinFieldNumber = 17;

	private static readonly FieldCodec<bool> _repeated_recentWin_codec = FieldCodec.ForBool(138u);

	private readonly RepeatedField<bool> recentWin_ = new RepeatedField<bool>();

	public const int SeasonStatisticsFieldNumber = 18;

	private SeasonStatisticsInfo seasonStatistics_;

	public const int LastSkipDanFieldNumber = 19;

	private int lastSkipDan_;

	public const int SeasonRoleInfosFieldNumber = 20;

	private static readonly FieldCodec<SeasonRoleInfo> _repeated_seasonRoleInfos_codec = FieldCodec.ForMessage(162u, SeasonRoleInfo.Parser);

	private readonly RepeatedField<SeasonRoleInfo> seasonRoleInfos_ = new RepeatedField<SeasonRoleInfo>();

	public const int SeasonRankInfosFieldNumber = 21;

	private static readonly FieldCodec<SeasonRankInfo> _repeated_seasonRankInfos_codec = FieldCodec.ForMessage(170u, SeasonRankInfo.Parser);

	private readonly RepeatedField<SeasonRankInfo> seasonRankInfos_ = new RepeatedField<SeasonRankInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<SeasonModeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleSeasonReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int SeasonId
	{
		get
		{
			return seasonId_;
		}
		set
		{
			seasonId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LobbyModeId
	{
		get
		{
			return lobbyModeId_;
		}
		set
		{
			lobbyModeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long Score
	{
		get
		{
			return score_;
		}
		set
		{
			score_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Dan
	{
		get
		{
			return dan_;
		}
		set
		{
			dan_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int WinningStreak
	{
		get
		{
			return winningStreak_;
		}
		set
		{
			winningStreak_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long LastSettleTime
	{
		get
		{
			return lastSettleTime_;
		}
		set
		{
			lastSettleTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long MaxScore
	{
		get
		{
			return maxScore_;
		}
		set
		{
			maxScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MaxDan
	{
		get
		{
			return maxDan_;
		}
		set
		{
			maxDan_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long SeasonBeginShow
	{
		get
		{
			return seasonBeginShow_;
		}
		set
		{
			seasonBeginShow_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> HasGainedDanReward => hasGainedDanReward_;

	[DebuggerNonUserCode]
	public MapField<int, long> SettleReward => settleReward_;

	[DebuggerNonUserCode]
	public long LastDemotionCheckTime
	{
		get
		{
			return lastDemotionCheckTime_;
		}
		set
		{
			lastDemotionCheckTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<bool> RecentWin => recentWin_;

	[DebuggerNonUserCode]
	public SeasonStatisticsInfo SeasonStatistics
	{
		get
		{
			return seasonStatistics_;
		}
		set
		{
			seasonStatistics_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LastSkipDan
	{
		get
		{
			return lastSkipDan_;
		}
		set
		{
			lastSkipDan_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<SeasonRoleInfo> SeasonRoleInfos => seasonRoleInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<SeasonRankInfo> SeasonRankInfos => seasonRankInfos_;

	[DebuggerNonUserCode]
	public SeasonModeInfo()
	{
	}

	[DebuggerNonUserCode]
	public SeasonModeInfo(SeasonModeInfo other)
		: this()
	{
		seasonId_ = other.seasonId_;
		lobbyModeId_ = other.lobbyModeId_;
		score_ = other.score_;
		dan_ = other.dan_;
		winningStreak_ = other.winningStreak_;
		lastSettleTime_ = other.lastSettleTime_;
		maxScore_ = other.maxScore_;
		maxDan_ = other.maxDan_;
		seasonBeginShow_ = other.seasonBeginShow_;
		hasGainedDanReward_ = other.hasGainedDanReward_.Clone();
		settleReward_ = other.settleReward_.Clone();
		lastDemotionCheckTime_ = other.lastDemotionCheckTime_;
		recentWin_ = other.recentWin_.Clone();
		seasonStatistics_ = ((other.seasonStatistics_ != null) ? other.seasonStatistics_.Clone() : null);
		lastSkipDan_ = other.lastSkipDan_;
		seasonRoleInfos_ = other.seasonRoleInfos_.Clone();
		seasonRankInfos_ = other.seasonRankInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SeasonModeInfo Clone()
	{
		return new SeasonModeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SeasonModeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(SeasonModeInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (SeasonId != other.SeasonId)
		{
			return false;
		}
		if (LobbyModeId != other.LobbyModeId)
		{
			return false;
		}
		if (Score != other.Score)
		{
			return false;
		}
		if (Dan != other.Dan)
		{
			return false;
		}
		if (WinningStreak != other.WinningStreak)
		{
			return false;
		}
		if (LastSettleTime != other.LastSettleTime)
		{
			return false;
		}
		if (MaxScore != other.MaxScore)
		{
			return false;
		}
		if (MaxDan != other.MaxDan)
		{
			return false;
		}
		if (SeasonBeginShow != other.SeasonBeginShow)
		{
			return false;
		}
		if (!hasGainedDanReward_.Equals(other.hasGainedDanReward_))
		{
			return false;
		}
		if (!SettleReward.Equals(other.SettleReward))
		{
			return false;
		}
		if (LastDemotionCheckTime != other.LastDemotionCheckTime)
		{
			return false;
		}
		if (!recentWin_.Equals(other.recentWin_))
		{
			return false;
		}
		if (!object.Equals(SeasonStatistics, other.SeasonStatistics))
		{
			return false;
		}
		if (LastSkipDan != other.LastSkipDan)
		{
			return false;
		}
		if (!seasonRoleInfos_.Equals(other.seasonRoleInfos_))
		{
			return false;
		}
		if (!seasonRankInfos_.Equals(other.seasonRankInfos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (SeasonId != 0)
		{
			num ^= SeasonId.GetHashCode();
		}
		if (LobbyModeId != 0)
		{
			num ^= LobbyModeId.GetHashCode();
		}
		if (Score != 0L)
		{
			num ^= Score.GetHashCode();
		}
		if (Dan != 0)
		{
			num ^= Dan.GetHashCode();
		}
		if (WinningStreak != 0)
		{
			num ^= WinningStreak.GetHashCode();
		}
		if (LastSettleTime != 0L)
		{
			num ^= LastSettleTime.GetHashCode();
		}
		if (MaxScore != 0L)
		{
			num ^= MaxScore.GetHashCode();
		}
		if (MaxDan != 0)
		{
			num ^= MaxDan.GetHashCode();
		}
		if (SeasonBeginShow != 0L)
		{
			num ^= SeasonBeginShow.GetHashCode();
		}
		num ^= hasGainedDanReward_.GetHashCode();
		num ^= SettleReward.GetHashCode();
		if (LastDemotionCheckTime != 0L)
		{
			num ^= LastDemotionCheckTime.GetHashCode();
		}
		num ^= recentWin_.GetHashCode();
		if (seasonStatistics_ != null)
		{
			num ^= SeasonStatistics.GetHashCode();
		}
		if (LastSkipDan != 0)
		{
			num ^= LastSkipDan.GetHashCode();
		}
		num ^= seasonRoleInfos_.GetHashCode();
		num ^= seasonRankInfos_.GetHashCode();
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
	public void WriteTo(CodedOutputStream output)
	{
		if (SeasonId != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(SeasonId);
		}
		if (LobbyModeId != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(LobbyModeId);
		}
		if (Score != 0L)
		{
			output.WriteRawTag(24);
			output.WriteInt64(Score);
		}
		if (Dan != 0)
		{
			output.WriteRawTag(32);
			output.WriteInt32(Dan);
		}
		if (WinningStreak != 0)
		{
			output.WriteRawTag(56);
			output.WriteInt32(WinningStreak);
		}
		if (LastSettleTime != 0L)
		{
			output.WriteRawTag(64);
			output.WriteInt64(LastSettleTime);
		}
		if (MaxScore != 0L)
		{
			output.WriteRawTag(80);
			output.WriteInt64(MaxScore);
		}
		if (MaxDan != 0)
		{
			output.WriteRawTag(88);
			output.WriteInt32(MaxDan);
		}
		if (SeasonBeginShow != 0L)
		{
			output.WriteRawTag(96);
			output.WriteInt64(SeasonBeginShow);
		}
		hasGainedDanReward_.WriteTo(output, _repeated_hasGainedDanReward_codec);
		settleReward_.WriteTo(output, _map_settleReward_codec);
		if (LastDemotionCheckTime != 0L)
		{
			output.WriteRawTag(128, 1);
			output.WriteInt64(LastDemotionCheckTime);
		}
		recentWin_.WriteTo(output, _repeated_recentWin_codec);
		if (seasonStatistics_ != null)
		{
			output.WriteRawTag(146, 1);
			output.WriteMessage(SeasonStatistics);
		}
		if (LastSkipDan != 0)
		{
			output.WriteRawTag(152, 1);
			output.WriteInt32(LastSkipDan);
		}
		seasonRoleInfos_.WriteTo(output, _repeated_seasonRoleInfos_codec);
		seasonRankInfos_.WriteTo(output, _repeated_seasonRankInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (SeasonId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SeasonId);
		}
		if (LobbyModeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LobbyModeId);
		}
		if (Score != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(Score);
		}
		if (Dan != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Dan);
		}
		if (WinningStreak != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WinningStreak);
		}
		if (LastSettleTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LastSettleTime);
		}
		if (MaxScore != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(MaxScore);
		}
		if (MaxDan != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxDan);
		}
		if (SeasonBeginShow != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(SeasonBeginShow);
		}
		num += hasGainedDanReward_.CalculateSize(_repeated_hasGainedDanReward_codec);
		num += settleReward_.CalculateSize(_map_settleReward_codec);
		if (LastDemotionCheckTime != 0L)
		{
			num += 2 + CodedOutputStream.ComputeInt64Size(LastDemotionCheckTime);
		}
		num += recentWin_.CalculateSize(_repeated_recentWin_codec);
		if (seasonStatistics_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(SeasonStatistics);
		}
		if (LastSkipDan != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(LastSkipDan);
		}
		num += seasonRoleInfos_.CalculateSize(_repeated_seasonRoleInfos_codec);
		num += seasonRankInfos_.CalculateSize(_repeated_seasonRankInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SeasonModeInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.SeasonId != 0)
		{
			SeasonId = other.SeasonId;
		}
		if (other.LobbyModeId != 0)
		{
			LobbyModeId = other.LobbyModeId;
		}
		if (other.Score != 0L)
		{
			Score = other.Score;
		}
		if (other.Dan != 0)
		{
			Dan = other.Dan;
		}
		if (other.WinningStreak != 0)
		{
			WinningStreak = other.WinningStreak;
		}
		if (other.LastSettleTime != 0L)
		{
			LastSettleTime = other.LastSettleTime;
		}
		if (other.MaxScore != 0L)
		{
			MaxScore = other.MaxScore;
		}
		if (other.MaxDan != 0)
		{
			MaxDan = other.MaxDan;
		}
		if (other.SeasonBeginShow != 0L)
		{
			SeasonBeginShow = other.SeasonBeginShow;
		}
		hasGainedDanReward_.Add(other.hasGainedDanReward_);
		settleReward_.Add(other.settleReward_);
		if (other.LastDemotionCheckTime != 0L)
		{
			LastDemotionCheckTime = other.LastDemotionCheckTime;
		}
		recentWin_.Add(other.recentWin_);
		if (other.seasonStatistics_ != null)
		{
			if (seasonStatistics_ == null)
			{
				SeasonStatistics = new SeasonStatisticsInfo();
			}
			SeasonStatistics.MergeFrom(other.SeasonStatistics);
		}
		if (other.LastSkipDan != 0)
		{
			LastSkipDan = other.LastSkipDan;
		}
		seasonRoleInfos_.Add(other.seasonRoleInfos_);
		seasonRankInfos_.Add(other.seasonRankInfos_);
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
				break;
			case 8u:
				SeasonId = input.ReadInt32();
				break;
			case 16u:
				LobbyModeId = input.ReadInt32();
				break;
			case 24u:
				Score = input.ReadInt64();
				break;
			case 32u:
				Dan = input.ReadInt32();
				break;
			case 56u:
				WinningStreak = input.ReadInt32();
				break;
			case 64u:
				LastSettleTime = input.ReadInt64();
				break;
			case 80u:
				MaxScore = input.ReadInt64();
				break;
			case 88u:
				MaxDan = input.ReadInt32();
				break;
			case 96u:
				SeasonBeginShow = input.ReadInt64();
				break;
			case 104u:
			case 106u:
				hasGainedDanReward_.AddEntriesFrom(input, _repeated_hasGainedDanReward_codec);
				break;
			case 122u:
				settleReward_.AddEntriesFrom(input, _map_settleReward_codec);
				break;
			case 128u:
				LastDemotionCheckTime = input.ReadInt64();
				break;
			case 136u:
			case 138u:
				recentWin_.AddEntriesFrom(input, _repeated_recentWin_codec);
				break;
			case 146u:
				if (seasonStatistics_ == null)
				{
					SeasonStatistics = new SeasonStatisticsInfo();
				}
				input.ReadMessage(SeasonStatistics);
				break;
			case 152u:
				LastSkipDan = input.ReadInt32();
				break;
			case 162u:
				seasonRoleInfos_.AddEntriesFrom(input, _repeated_seasonRoleInfos_codec);
				break;
			case 170u:
				seasonRankInfos_.AddEntriesFrom(input, _repeated_seasonRankInfos_codec);
				break;
			}
		}
	}
}
