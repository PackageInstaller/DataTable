using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class SC_UpdateMatchTeam : IMessage<SC_UpdateMatchTeam>, IMessage, IEquatable<SC_UpdateMatchTeam>, IDeepCloneable<SC_UpdateMatchTeam>
{
	private static readonly MessageParser<SC_UpdateMatchTeam> _parser = new MessageParser<SC_UpdateMatchTeam>(() => new SC_UpdateMatchTeam());

	private UnknownFieldSet _unknownFields;

	public const int ModeIdFieldNumber = 1;

	private int modeId_;

	public const int TeamStateFieldNumber = 2;

	private int teamState_;

	public const int ModeParamFieldNumber = 3;

	private int modeParam_;

	public const int TeamFieldNumber = 4;

	private GameBattleTeam team_;

	public const int SkipMatchFieldNumber = 5;

	private bool skipMatch_;

	public const int LobbyModeIdFieldNumber = 6;

	private int lobbyModeId_;

	public const int RecruitFieldNumber = 7;

	private bool recruit_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_UpdateMatchTeam> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleMatchReflection.Descriptor.MessageTypes.get_Item(9);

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
	public GameBattleTeam Team
	{
		get
		{
			return team_;
		}
		set
		{
			team_ = value;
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
	public SC_UpdateMatchTeam()
	{
	}

	[DebuggerNonUserCode]
	public SC_UpdateMatchTeam(SC_UpdateMatchTeam other)
		: this()
	{
		modeId_ = other.modeId_;
		teamState_ = other.teamState_;
		modeParam_ = other.modeParam_;
		team_ = ((other.team_ != null) ? other.team_.Clone() : null);
		skipMatch_ = other.skipMatch_;
		lobbyModeId_ = other.lobbyModeId_;
		recruit_ = other.recruit_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_UpdateMatchTeam Clone()
	{
		return new SC_UpdateMatchTeam(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_UpdateMatchTeam);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_UpdateMatchTeam other)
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
		if (TeamState != other.TeamState)
		{
			return false;
		}
		if (ModeParam != other.ModeParam)
		{
			return false;
		}
		if (!object.Equals(Team, other.Team))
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
		if (TeamState != 0)
		{
			num ^= TeamState.GetHashCode();
		}
		if (ModeParam != 0)
		{
			num ^= ModeParam.GetHashCode();
		}
		if (team_ != null)
		{
			num ^= Team.GetHashCode();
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
		if (TeamState != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(TeamState);
		}
		if (ModeParam != 0)
		{
			output.WriteRawTag(24);
			output.WriteInt32(ModeParam);
		}
		if (team_ != null)
		{
			output.WriteRawTag(34);
			output.WriteMessage(Team);
		}
		if (SkipMatch)
		{
			output.WriteRawTag(40);
			output.WriteBool(SkipMatch);
		}
		if (LobbyModeId != 0)
		{
			output.WriteRawTag(48);
			output.WriteInt32(LobbyModeId);
		}
		if (Recruit)
		{
			output.WriteRawTag(56);
			output.WriteBool(Recruit);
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
		if (TeamState != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TeamState);
		}
		if (ModeParam != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ModeParam);
		}
		if (team_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Team);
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
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_UpdateMatchTeam other)
	{
		if (other == null)
		{
			return;
		}
		if (other.ModeId != 0)
		{
			ModeId = other.ModeId;
		}
		if (other.TeamState != 0)
		{
			TeamState = other.TeamState;
		}
		if (other.ModeParam != 0)
		{
			ModeParam = other.ModeParam;
		}
		if (other.team_ != null)
		{
			if (team_ == null)
			{
				Team = new GameBattleTeam();
			}
			Team.MergeFrom(other.Team);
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
				ModeId = input.ReadInt32();
				break;
			case 16u:
				TeamState = input.ReadInt32();
				break;
			case 24u:
				ModeParam = input.ReadInt32();
				break;
			case 34u:
				if (team_ == null)
				{
					Team = new GameBattleTeam();
				}
				input.ReadMessage(Team);
				break;
			case 40u:
				SkipMatch = input.ReadBool();
				break;
			case 48u:
				LobbyModeId = input.ReadInt32();
				break;
			case 56u:
				Recruit = input.ReadBool();
				break;
			}
		}
	}
}
