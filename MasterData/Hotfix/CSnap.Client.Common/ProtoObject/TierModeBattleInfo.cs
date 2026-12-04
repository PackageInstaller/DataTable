using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class TierModeBattleInfo : IMessage<TierModeBattleInfo>, IMessage, IEquatable<TierModeBattleInfo>, IDeepCloneable<TierModeBattleInfo>
{
	private static readonly MessageParser<TierModeBattleInfo> _parser = new MessageParser<TierModeBattleInfo>(() => new TierModeBattleInfo());

	private UnknownFieldSet _unknownFields;

	public const int ModeIdFieldNumber = 2;

	private int modeId_;

	public const int TotalCountFieldNumber = 3;

	private int totalCount_;

	public const int ScoreFieldNumber = 4;

	private long score_;

	public const int DanFieldNumber = 6;

	private int dan_;

	public const int LobbyModeIdFieldNumber = 7;

	private int lobbyModeId_;

	public const int RecentWinFieldNumber = 8;

	private static readonly FieldCodec<bool> _repeated_recentWin_codec = FieldCodec.ForBool(66u);

	private readonly RepeatedField<bool> recentWin_ = new RepeatedField<bool>();

	public const int LastSkipDanFieldNumber = 19;

	private int lastSkipDan_;

	[DebuggerNonUserCode]
	public static MessageParser<TierModeBattleInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleSeasonReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ModeId
	{
		get
		{
			return modeId_;
		}
		set
		{
			modeId_ = value;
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
	public RepeatedField<bool> RecentWin => recentWin_;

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
	public TierModeBattleInfo()
	{
	}

	[DebuggerNonUserCode]
	public TierModeBattleInfo(TierModeBattleInfo other)
		: this()
	{
		modeId_ = other.modeId_;
		totalCount_ = other.totalCount_;
		score_ = other.score_;
		dan_ = other.dan_;
		lobbyModeId_ = other.lobbyModeId_;
		recentWin_ = other.recentWin_.Clone();
		lastSkipDan_ = other.lastSkipDan_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public TierModeBattleInfo Clone()
	{
		return new TierModeBattleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as TierModeBattleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(TierModeBattleInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ModeId != other.ModeId)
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
		if (Dan != other.Dan)
		{
			return false;
		}
		if (LobbyModeId != other.LobbyModeId)
		{
			return false;
		}
		if (!recentWin_.Equals(other.recentWin_))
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
		if (ModeId != 0)
		{
			num ^= ModeId.GetHashCode();
		}
		if (TotalCount != 0)
		{
			num ^= TotalCount.GetHashCode();
		}
		if (Score != 0L)
		{
			num ^= Score.GetHashCode();
		}
		if (Dan != 0)
		{
			num ^= Dan.GetHashCode();
		}
		if (LobbyModeId != 0)
		{
			num ^= LobbyModeId.GetHashCode();
		}
		num ^= recentWin_.GetHashCode();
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
		if (ModeId != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(ModeId);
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
		if (Dan != 0)
		{
			output.WriteRawTag(48);
			output.WriteInt32(Dan);
		}
		if (LobbyModeId != 0)
		{
			output.WriteRawTag(56);
			output.WriteInt32(LobbyModeId);
		}
		recentWin_.WriteTo(output, _repeated_recentWin_codec);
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
		if (ModeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ModeId);
		}
		if (TotalCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalCount);
		}
		if (Score != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(Score);
		}
		if (Dan != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Dan);
		}
		if (LobbyModeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LobbyModeId);
		}
		num += recentWin_.CalculateSize(_repeated_recentWin_codec);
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
	public void MergeFrom(TierModeBattleInfo other)
	{
		if (other != null)
		{
			if (other.ModeId != 0)
			{
				ModeId = other.ModeId;
			}
			if (other.TotalCount != 0)
			{
				TotalCount = other.TotalCount;
			}
			if (other.Score != 0L)
			{
				Score = other.Score;
			}
			if (other.Dan != 0)
			{
				Dan = other.Dan;
			}
			if (other.LobbyModeId != 0)
			{
				LobbyModeId = other.LobbyModeId;
			}
			recentWin_.Add(other.recentWin_);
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
			case 16u:
				ModeId = input.ReadInt32();
				break;
			case 24u:
				TotalCount = input.ReadInt32();
				break;
			case 32u:
				Score = input.ReadInt64();
				break;
			case 48u:
				Dan = input.ReadInt32();
				break;
			case 56u:
				LobbyModeId = input.ReadInt32();
				break;
			case 64u:
			case 66u:
				recentWin_.AddEntriesFrom(input, _repeated_recentWin_codec);
				break;
			case 152u:
				LastSkipDan = input.ReadInt32();
				break;
			}
		}
	}
}
