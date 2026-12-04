using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class SeasonModeInfo : IMessage<SeasonModeInfo>, IMessage, IEquatable<SeasonModeInfo>, IDeepCloneable<SeasonModeInfo>
{
	private static readonly MessageParser<SeasonModeInfo> _parser = new MessageParser<SeasonModeInfo>(() => new SeasonModeInfo());

	private UnknownFieldSet _unknownFields;

	public const int SeasonIdFieldNumber = 1;

	private int seasonId_;

	public const int LobbyModeIdFieldNumber = 2;

	private int lobbyModeId_;

	public const int TotalCountFieldNumber = 3;

	private int totalCount_;

	public const int ScoreFieldNumber = 4;

	private long score_;

	public const int SeasonRankInfosFieldNumber = 5;

	private static readonly FieldCodec<SeasonRankInfo> _repeated_seasonRankInfos_codec = FieldCodec.ForMessage(42u, SeasonRankInfo.Parser);

	private readonly RepeatedField<SeasonRankInfo> seasonRankInfos_ = new RepeatedField<SeasonRankInfo>();

	public const int DanFieldNumber = 6;

	private int dan_;

	public const int HasGainedDanRewardFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_hasGainedDanReward_codec = FieldCodec.ForInt32(58u);

	private readonly RepeatedField<int> hasGainedDanReward_ = new RepeatedField<int>();

	public const int MaxDanFieldNumber = 8;

	private int maxDan_;

	public const int LastSkipDanFieldNumber = 19;

	private int lastSkipDan_;

	[DebuggerNonUserCode]
	public static MessageParser<SeasonModeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleSeasonReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int TotalCount
	{
		get
		{
			return totalCount_;
		}
		set
		{
			totalCount_ = value;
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
	public RepeatedField<SeasonRankInfo> SeasonRankInfos => seasonRankInfos_;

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
	public RepeatedField<int> HasGainedDanReward => hasGainedDanReward_;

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
	public SeasonModeInfo()
	{
	}

	[DebuggerNonUserCode]
	public SeasonModeInfo(SeasonModeInfo other)
		: this()
	{
		seasonId_ = other.seasonId_;
		lobbyModeId_ = other.lobbyModeId_;
		totalCount_ = other.totalCount_;
		score_ = other.score_;
		seasonRankInfos_ = other.seasonRankInfos_.Clone();
		dan_ = other.dan_;
		hasGainedDanReward_ = other.hasGainedDanReward_.Clone();
		maxDan_ = other.maxDan_;
		lastSkipDan_ = other.lastSkipDan_;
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
		if (TotalCount != other.TotalCount)
		{
			return false;
		}
		if (Score != other.Score)
		{
			return false;
		}
		if (!seasonRankInfos_.Equals(other.seasonRankInfos_))
		{
			return false;
		}
		if (Dan != other.Dan)
		{
			return false;
		}
		if (!hasGainedDanReward_.Equals(other.hasGainedDanReward_))
		{
			return false;
		}
		if (MaxDan != other.MaxDan)
		{
			return false;
		}
		if (LastSkipDan != other.LastSkipDan)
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
		if (TotalCount != 0)
		{
			num ^= TotalCount.GetHashCode();
		}
		if (Score != 0L)
		{
			num ^= Score.GetHashCode();
		}
		num ^= seasonRankInfos_.GetHashCode();
		if (Dan != 0)
		{
			num ^= Dan.GetHashCode();
		}
		num ^= hasGainedDanReward_.GetHashCode();
		if (MaxDan != 0)
		{
			num ^= MaxDan.GetHashCode();
		}
		if (LastSkipDan != 0)
		{
			num ^= LastSkipDan.GetHashCode();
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
		if (TotalCount != 0)
		{
			output.WriteRawTag(24);
			output.WriteInt32(TotalCount);
		}
		if (Score != 0L)
		{
			output.WriteRawTag(32);
			output.WriteInt64(Score);
		}
		seasonRankInfos_.WriteTo(output, _repeated_seasonRankInfos_codec);
		if (Dan != 0)
		{
			output.WriteRawTag(48);
			output.WriteInt32(Dan);
		}
		hasGainedDanReward_.WriteTo(output, _repeated_hasGainedDanReward_codec);
		if (MaxDan != 0)
		{
			output.WriteRawTag(64);
			output.WriteInt32(MaxDan);
		}
		if (LastSkipDan != 0)
		{
			output.WriteRawTag(152, 1);
			output.WriteInt32(LastSkipDan);
		}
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
		if (TotalCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalCount);
		}
		if (Score != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(Score);
		}
		num += seasonRankInfos_.CalculateSize(_repeated_seasonRankInfos_codec);
		if (Dan != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Dan);
		}
		num += hasGainedDanReward_.CalculateSize(_repeated_hasGainedDanReward_codec);
		if (MaxDan != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxDan);
		}
		if (LastSkipDan != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(LastSkipDan);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SeasonModeInfo other)
	{
		if (other != null)
		{
			if (other.SeasonId != 0)
			{
				SeasonId = other.SeasonId;
			}
			if (other.LobbyModeId != 0)
			{
				LobbyModeId = other.LobbyModeId;
			}
			if (other.TotalCount != 0)
			{
				TotalCount = other.TotalCount;
			}
			if (other.Score != 0L)
			{
				Score = other.Score;
			}
			seasonRankInfos_.Add(other.seasonRankInfos_);
			if (other.Dan != 0)
			{
				Dan = other.Dan;
			}
			hasGainedDanReward_.Add(other.hasGainedDanReward_);
			if (other.MaxDan != 0)
			{
				MaxDan = other.MaxDan;
			}
			if (other.LastSkipDan != 0)
			{
				LastSkipDan = other.LastSkipDan;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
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
				TotalCount = input.ReadInt32();
				break;
			case 32u:
				Score = input.ReadInt64();
				break;
			case 42u:
				seasonRankInfos_.AddEntriesFrom(input, _repeated_seasonRankInfos_codec);
				break;
			case 48u:
				Dan = input.ReadInt32();
				break;
			case 56u:
			case 58u:
				hasGainedDanReward_.AddEntriesFrom(input, _repeated_hasGainedDanReward_codec);
				break;
			case 64u:
				MaxDan = input.ReadInt32();
				break;
			case 152u:
				LastSkipDan = input.ReadInt32();
				break;
			}
		}
	}
}
