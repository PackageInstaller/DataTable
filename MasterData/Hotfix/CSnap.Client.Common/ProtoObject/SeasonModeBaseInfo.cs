using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class SeasonModeBaseInfo : IMessage<SeasonModeBaseInfo>, IMessage, IEquatable<SeasonModeBaseInfo>, IDeepCloneable<SeasonModeBaseInfo>
{
	private static readonly MessageParser<SeasonModeBaseInfo> _parser = new MessageParser<SeasonModeBaseInfo>(() => new SeasonModeBaseInfo());

	private UnknownFieldSet _unknownFields;

	public const int ModeIdFieldNumber = 1;

	private int modeId_;

	public const int ScoreFieldNumber = 2;

	private long score_;

	public const int LobbyModeIdFieldNumber = 3;

	private int lobbyModeId_;

	public const int HasGainedDanRewardFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_hasGainedDanReward_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> hasGainedDanReward_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<SeasonModeBaseInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleSeasonReflection.Descriptor.MessageTypes.get_Item(4);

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
	public RepeatedField<int> HasGainedDanReward => hasGainedDanReward_;

	[DebuggerNonUserCode]
	public SeasonModeBaseInfo()
	{
	}

	[DebuggerNonUserCode]
	public SeasonModeBaseInfo(SeasonModeBaseInfo other)
		: this()
	{
		modeId_ = other.modeId_;
		score_ = other.score_;
		lobbyModeId_ = other.lobbyModeId_;
		hasGainedDanReward_ = other.hasGainedDanReward_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SeasonModeBaseInfo Clone()
	{
		return new SeasonModeBaseInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SeasonModeBaseInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(SeasonModeBaseInfo other)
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
		if (Score != other.Score)
		{
			return false;
		}
		if (LobbyModeId != other.LobbyModeId)
		{
			return false;
		}
		if (!hasGainedDanReward_.Equals(other.hasGainedDanReward_))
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
		if (Score != 0L)
		{
			num ^= Score.GetHashCode();
		}
		if (LobbyModeId != 0)
		{
			num ^= LobbyModeId.GetHashCode();
		}
		num ^= hasGainedDanReward_.GetHashCode();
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
			output.WriteRawTag(8);
			output.WriteInt32(ModeId);
		}
		if (Score != 0L)
		{
			output.WriteRawTag(16);
			output.WriteInt64(Score);
		}
		if (LobbyModeId != 0)
		{
			output.WriteRawTag(24);
			output.WriteInt32(LobbyModeId);
		}
		hasGainedDanReward_.WriteTo(output, _repeated_hasGainedDanReward_codec);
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
		if (Score != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(Score);
		}
		if (LobbyModeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LobbyModeId);
		}
		num += hasGainedDanReward_.CalculateSize(_repeated_hasGainedDanReward_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SeasonModeBaseInfo other)
	{
		if (other != null)
		{
			if (other.ModeId != 0)
			{
				ModeId = other.ModeId;
			}
			if (other.Score != 0L)
			{
				Score = other.Score;
			}
			if (other.LobbyModeId != 0)
			{
				LobbyModeId = other.LobbyModeId;
			}
			hasGainedDanReward_.Add(other.hasGainedDanReward_);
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
				ModeId = input.ReadInt32();
				break;
			case 16u:
				Score = input.ReadInt64();
				break;
			case 24u:
				LobbyModeId = input.ReadInt32();
				break;
			case 32u:
			case 34u:
				hasGainedDanReward_.AddEntriesFrom(input, _repeated_hasGainedDanReward_codec);
				break;
			}
		}
	}
}
