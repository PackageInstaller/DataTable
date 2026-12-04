using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class GameBattleTeamView : IMessage<GameBattleTeamView>, IMessage, IEquatable<GameBattleTeamView>, IDeepCloneable<GameBattleTeamView>
{
	private static readonly MessageParser<GameBattleTeamView> _parser = new MessageParser<GameBattleTeamView>(() => new GameBattleTeamView());

	private UnknownFieldSet _unknownFields;

	public const int TeamIdFieldNumber = 1;

	private ulong teamId_;

	public const int LobbyModeIdFieldNumber = 2;

	private int lobbyModeId_;

	public const int JoinCondFieldNumber = 3;

	private static readonly MapField<int, int>.Codec _map_joinCond_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 26u);

	private readonly MapField<int, int> joinCond_ = new MapField<int, int>();

	public const int TeamMembersFieldNumber = 4;

	private static readonly FieldCodec<UserMatchBattleViewInfo> _repeated_teamMembers_codec = FieldCodec.ForMessage(34u, UserMatchBattleViewInfo.Parser);

	private readonly RepeatedField<UserMatchBattleViewInfo> teamMembers_ = new RepeatedField<UserMatchBattleViewInfo>();

	public const int DanFieldNumber = 5;

	private int dan_;

	[DebuggerNonUserCode]
	public static MessageParser<GameBattleTeamView> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleMatchReflection.Descriptor.MessageTypes.get_Item(5);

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
	public MapField<int, int> JoinCond => joinCond_;

	[DebuggerNonUserCode]
	public RepeatedField<UserMatchBattleViewInfo> TeamMembers => teamMembers_;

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
	public GameBattleTeamView()
	{
	}

	[DebuggerNonUserCode]
	public GameBattleTeamView(GameBattleTeamView other)
		: this()
	{
		teamId_ = other.teamId_;
		lobbyModeId_ = other.lobbyModeId_;
		joinCond_ = other.joinCond_.Clone();
		teamMembers_ = other.teamMembers_.Clone();
		dan_ = other.dan_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public GameBattleTeamView Clone()
	{
		return new GameBattleTeamView(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as GameBattleTeamView);
	}

	[DebuggerNonUserCode]
	public bool Equals(GameBattleTeamView other)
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
		if (LobbyModeId != other.LobbyModeId)
		{
			return false;
		}
		if (!JoinCond.Equals(other.JoinCond))
		{
			return false;
		}
		if (!teamMembers_.Equals(other.teamMembers_))
		{
			return false;
		}
		if (Dan != other.Dan)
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
		if (LobbyModeId != 0)
		{
			num ^= LobbyModeId.GetHashCode();
		}
		num ^= JoinCond.GetHashCode();
		num ^= teamMembers_.GetHashCode();
		if (Dan != 0)
		{
			num ^= Dan.GetHashCode();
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
		if (LobbyModeId != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(LobbyModeId);
		}
		joinCond_.WriteTo(output, _map_joinCond_codec);
		teamMembers_.WriteTo(output, _repeated_teamMembers_codec);
		if (Dan != 0)
		{
			output.WriteRawTag(40);
			output.WriteInt32(Dan);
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
		if (LobbyModeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LobbyModeId);
		}
		num += joinCond_.CalculateSize(_map_joinCond_codec);
		num += teamMembers_.CalculateSize(_repeated_teamMembers_codec);
		if (Dan != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Dan);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GameBattleTeamView other)
	{
		if (other != null)
		{
			if (other.TeamId != 0L)
			{
				TeamId = other.TeamId;
			}
			if (other.LobbyModeId != 0)
			{
				LobbyModeId = other.LobbyModeId;
			}
			joinCond_.Add(other.joinCond_);
			teamMembers_.Add(other.teamMembers_);
			if (other.Dan != 0)
			{
				Dan = other.Dan;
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
			case 16u:
				LobbyModeId = input.ReadInt32();
				break;
			case 26u:
				joinCond_.AddEntriesFrom(input, _map_joinCond_codec);
				break;
			case 34u:
				teamMembers_.AddEntriesFrom(input, _repeated_teamMembers_codec);
				break;
			case 40u:
				Dan = input.ReadInt32();
				break;
			}
		}
	}
}
