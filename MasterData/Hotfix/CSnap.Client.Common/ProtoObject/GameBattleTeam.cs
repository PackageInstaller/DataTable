using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class GameBattleTeam : IMessage<GameBattleTeam>, IMessage, IEquatable<GameBattleTeam>, IDeepCloneable<GameBattleTeam>
{
	private static readonly MessageParser<GameBattleTeam> _parser = new MessageParser<GameBattleTeam>(() => new GameBattleTeam());

	private UnknownFieldSet _unknownFields;

	public const int TeamIdFieldNumber = 1;

	private ulong teamId_;

	public const int AllUsersFieldNumber = 2;

	private static readonly FieldCodec<UserMatchBattleInfo> _repeated_allUsers_codec = FieldCodec.ForMessage(18u, UserMatchBattleInfo.Parser);

	private readonly RepeatedField<UserMatchBattleInfo> allUsers_ = new RepeatedField<UserMatchBattleInfo>();

	public const int ModeIdFieldNumber = 3;

	private int modeId_;

	public const int TeamStateFieldNumber = 4;

	private int teamState_;

	public const int StartMatchTimeFieldNumber = 5;

	private long startMatchTime_;

	public const int ModeParamFieldNumber = 6;

	private int modeParam_;

	public const int SkipMatchFieldNumber = 7;

	private bool skipMatch_;

	public const int LobbyModeIdFieldNumber = 8;

	private int lobbyModeId_;

	public const int RecruitFieldNumber = 9;

	private bool recruit_;

	public const int TeamUpFieldNumber = 10;

	private bool teamUp_;

	[DebuggerNonUserCode]
	public static MessageParser<GameBattleTeam> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleMatchReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ulong TeamId
	{
		get
		{
			return teamId_;
		}
		set
		{
			teamId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<UserMatchBattleInfo> AllUsers => allUsers_;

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
	public int TeamState
	{
		get
		{
			return teamState_;
		}
		set
		{
			teamState_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long StartMatchTime
	{
		get
		{
			return startMatchTime_;
		}
		set
		{
			startMatchTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ModeParam
	{
		get
		{
			return modeParam_;
		}
		set
		{
			modeParam_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool SkipMatch
	{
		get
		{
			return skipMatch_;
		}
		set
		{
			skipMatch_ = value;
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
	public bool Recruit
	{
		get
		{
			return recruit_;
		}
		set
		{
			recruit_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool TeamUp
	{
		get
		{
			return teamUp_;
		}
		set
		{
			teamUp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public GameBattleTeam()
	{
	}

	[DebuggerNonUserCode]
	public GameBattleTeam(GameBattleTeam other)
		: this()
	{
		teamId_ = other.teamId_;
		allUsers_ = other.allUsers_.Clone();
		modeId_ = other.modeId_;
		teamState_ = other.teamState_;
		startMatchTime_ = other.startMatchTime_;
		modeParam_ = other.modeParam_;
		skipMatch_ = other.skipMatch_;
		lobbyModeId_ = other.lobbyModeId_;
		recruit_ = other.recruit_;
		teamUp_ = other.teamUp_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public GameBattleTeam Clone()
	{
		return new GameBattleTeam(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as GameBattleTeam);
	}

	[DebuggerNonUserCode]
	public bool Equals(GameBattleTeam other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TeamId != other.TeamId)
		{
			return false;
		}
		if (!allUsers_.Equals(other.allUsers_))
		{
			return false;
		}
		if (ModeId != other.ModeId)
		{
			return false;
		}
		if (TeamState != other.TeamState)
		{
			return false;
		}
		if (StartMatchTime != other.StartMatchTime)
		{
			return false;
		}
		if (ModeParam != other.ModeParam)
		{
			return false;
		}
		if (SkipMatch != other.SkipMatch)
		{
			return false;
		}
		if (LobbyModeId != other.LobbyModeId)
		{
			return false;
		}
		if (Recruit != other.Recruit)
		{
			return false;
		}
		if (TeamUp != other.TeamUp)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (TeamId != 0L)
		{
			num ^= TeamId.GetHashCode();
		}
		num ^= allUsers_.GetHashCode();
		if (ModeId != 0)
		{
			num ^= ModeId.GetHashCode();
		}
		if (TeamState != 0)
		{
			num ^= TeamState.GetHashCode();
		}
		if (StartMatchTime != 0L)
		{
			num ^= StartMatchTime.GetHashCode();
		}
		if (ModeParam != 0)
		{
			num ^= ModeParam.GetHashCode();
		}
		if (SkipMatch)
		{
			num ^= SkipMatch.GetHashCode();
		}
		if (LobbyModeId != 0)
		{
			num ^= LobbyModeId.GetHashCode();
		}
		if (Recruit)
		{
			num ^= Recruit.GetHashCode();
		}
		if (TeamUp)
		{
			num ^= TeamUp.GetHashCode();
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
		if (TeamId != 0L)
		{
			output.WriteRawTag(8);
			output.WriteUInt64(TeamId);
		}
		allUsers_.WriteTo(output, _repeated_allUsers_codec);
		if (ModeId != 0)
		{
			output.WriteRawTag(24);
			output.WriteInt32(ModeId);
		}
		if (TeamState != 0)
		{
			output.WriteRawTag(32);
			output.WriteInt32(TeamState);
		}
		if (StartMatchTime != 0L)
		{
			output.WriteRawTag(40);
			output.WriteInt64(StartMatchTime);
		}
		if (ModeParam != 0)
		{
			output.WriteRawTag(48);
			output.WriteInt32(ModeParam);
		}
		if (SkipMatch)
		{
			output.WriteRawTag(56);
			output.WriteBool(SkipMatch);
		}
		if (LobbyModeId != 0)
		{
			output.WriteRawTag(64);
			output.WriteInt32(LobbyModeId);
		}
		if (Recruit)
		{
			output.WriteRawTag(72);
			output.WriteBool(Recruit);
		}
		if (TeamUp)
		{
			output.WriteRawTag(80);
			output.WriteBool(TeamUp);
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
		if (TeamId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(TeamId);
		}
		num += allUsers_.CalculateSize(_repeated_allUsers_codec);
		if (ModeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ModeId);
		}
		if (TeamState != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TeamState);
		}
		if (StartMatchTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(StartMatchTime);
		}
		if (ModeParam != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ModeParam);
		}
		if (SkipMatch)
		{
			num += 2;
		}
		if (LobbyModeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LobbyModeId);
		}
		if (Recruit)
		{
			num += 2;
		}
		if (TeamUp)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GameBattleTeam other)
	{
		if (other != null)
		{
			if (other.TeamId != 0L)
			{
				TeamId = other.TeamId;
			}
			allUsers_.Add(other.allUsers_);
			if (other.ModeId != 0)
			{
				ModeId = other.ModeId;
			}
			if (other.TeamState != 0)
			{
				TeamState = other.TeamState;
			}
			if (other.StartMatchTime != 0L)
			{
				StartMatchTime = other.StartMatchTime;
			}
			if (other.ModeParam != 0)
			{
				ModeParam = other.ModeParam;
			}
			if (other.SkipMatch)
			{
				SkipMatch = other.SkipMatch;
			}
			if (other.LobbyModeId != 0)
			{
				LobbyModeId = other.LobbyModeId;
			}
			if (other.Recruit)
			{
				Recruit = other.Recruit;
			}
			if (other.TeamUp)
			{
				TeamUp = other.TeamUp;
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
				TeamId = input.ReadUInt64();
				break;
			case 18u:
				allUsers_.AddEntriesFrom(input, _repeated_allUsers_codec);
				break;
			case 24u:
				ModeId = input.ReadInt32();
				break;
			case 32u:
				TeamState = input.ReadInt32();
				break;
			case 40u:
				StartMatchTime = input.ReadInt64();
				break;
			case 48u:
				ModeParam = input.ReadInt32();
				break;
			case 56u:
				SkipMatch = input.ReadBool();
				break;
			case 64u:
				LobbyModeId = input.ReadInt32();
				break;
			case 72u:
				Recruit = input.ReadBool();
				break;
			case 80u:
				TeamUp = input.ReadBool();
				break;
			}
		}
	}
}
