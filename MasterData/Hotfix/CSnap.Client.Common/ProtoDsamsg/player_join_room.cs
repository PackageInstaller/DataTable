using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoDsamsg;

public sealed class player_join_room : IMessage<player_join_room>, IMessage, IEquatable<player_join_room>, IDeepCloneable<player_join_room>
{
	private static readonly MessageParser<player_join_room> _parser = new MessageParser<player_join_room>(() => new player_join_room());

	private UnknownFieldSet _unknownFields;

	public const int PlayerIdFieldNumber = 1;

	private uint playerId_;

	public const int PlayerNameFieldNumber = 2;

	private string playerName_ = "";

	public const int TeamIdFieldNumber = 3;

	private uint teamId_;

	public const int TeamIndexFieldNumber = 4;

	private uint teamIndex_;

	public const int RoleIdFieldNumber = 5;

	private uint roleId_;

	public const int IsAiFieldNumber = 6;

	private bool isAi_;

	[DebuggerNonUserCode]
	public static MessageParser<player_join_room> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => DsDsaReflection.Descriptor.MessageTypes.get_Item(11);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public uint PlayerId
	{
		get
		{
			return playerId_;
		}
		set
		{
			playerId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string PlayerName
	{
		get
		{
			return playerName_;
		}
		set
		{
			playerName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint TeamId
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
	public uint TeamIndex
	{
		get
		{
			return teamIndex_;
		}
		set
		{
			teamIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint RoleId
	{
		get
		{
			return roleId_;
		}
		set
		{
			roleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsAi
	{
		get
		{
			return isAi_;
		}
		set
		{
			isAi_ = value;
		}
	}

	[DebuggerNonUserCode]
	public player_join_room()
	{
	}

	[DebuggerNonUserCode]
	public player_join_room(player_join_room other)
		: this()
	{
		playerId_ = other.playerId_;
		playerName_ = other.playerName_;
		teamId_ = other.teamId_;
		teamIndex_ = other.teamIndex_;
		roleId_ = other.roleId_;
		isAi_ = other.isAi_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public player_join_room Clone()
	{
		return new player_join_room(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as player_join_room);
	}

	[DebuggerNonUserCode]
	public bool Equals(player_join_room other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (PlayerId != other.PlayerId)
		{
			return false;
		}
		if (PlayerName != other.PlayerName)
		{
			return false;
		}
		if (TeamId != other.TeamId)
		{
			return false;
		}
		if (TeamIndex != other.TeamIndex)
		{
			return false;
		}
		if (RoleId != other.RoleId)
		{
			return false;
		}
		if (IsAi != other.IsAi)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (PlayerId != 0)
		{
			num ^= PlayerId.GetHashCode();
		}
		if (PlayerName.Length != 0)
		{
			num ^= PlayerName.GetHashCode();
		}
		if (TeamId != 0)
		{
			num ^= TeamId.GetHashCode();
		}
		if (TeamIndex != 0)
		{
			num ^= TeamIndex.GetHashCode();
		}
		if (RoleId != 0)
		{
			num ^= RoleId.GetHashCode();
		}
		if (IsAi)
		{
			num ^= IsAi.GetHashCode();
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
		if (PlayerId != 0)
		{
			output.WriteRawTag(8);
			output.WriteUInt32(PlayerId);
		}
		if (PlayerName.Length != 0)
		{
			output.WriteRawTag(18);
			output.WriteString(PlayerName);
		}
		if (TeamId != 0)
		{
			output.WriteRawTag(24);
			output.WriteUInt32(TeamId);
		}
		if (TeamIndex != 0)
		{
			output.WriteRawTag(32);
			output.WriteUInt32(TeamIndex);
		}
		if (RoleId != 0)
		{
			output.WriteRawTag(40);
			output.WriteUInt32(RoleId);
		}
		if (IsAi)
		{
			output.WriteRawTag(48);
			output.WriteBool(IsAi);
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
		if (PlayerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PlayerId);
		}
		if (PlayerName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PlayerName);
		}
		if (TeamId != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(TeamId);
		}
		if (TeamIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(TeamIndex);
		}
		if (RoleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(RoleId);
		}
		if (IsAi)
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
	public void MergeFrom(player_join_room other)
	{
		if (other != null)
		{
			if (other.PlayerId != 0)
			{
				PlayerId = other.PlayerId;
			}
			if (other.PlayerName.Length != 0)
			{
				PlayerName = other.PlayerName;
			}
			if (other.TeamId != 0)
			{
				TeamId = other.TeamId;
			}
			if (other.TeamIndex != 0)
			{
				TeamIndex = other.TeamIndex;
			}
			if (other.RoleId != 0)
			{
				RoleId = other.RoleId;
			}
			if (other.IsAi)
			{
				IsAi = other.IsAi;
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
				PlayerId = input.ReadUInt32();
				break;
			case 18u:
				PlayerName = input.ReadString();
				break;
			case 24u:
				TeamId = input.ReadUInt32();
				break;
			case 32u:
				TeamIndex = input.ReadUInt32();
				break;
			case 40u:
				RoleId = input.ReadUInt32();
				break;
			case 48u:
				IsAi = input.ReadBool();
				break;
			}
		}
	}
}
