using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoObject;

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

	public const int TeamFieldNumber = 6;

	private player_team team_;

	public const int IsAiFieldNumber = 7;

	private bool isAi_;

	public const int DsVersionFieldNumber = 8;

	private int dsVersion_;

	public const int UserParamFieldNumber = 9;

	private static readonly MapField<int, long>.Codec _map_userParam_codec = new MapField<int, long>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt64(16u), 74u);

	private readonly MapField<int, long> userParam_ = new MapField<int, long>();

	public const int NameplateIdFieldNumber = 11;

	private int nameplateId_;

	public const int IsSpectatorFieldNumber = 12;

	private bool isSpectator_;

	public const int AfkCheckLevelFieldNumber = 13;

	private int afkCheckLevel_;

	[DebuggerNonUserCode]
	public static MessageParser<player_join_room> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => DsaBattleReflection.Descriptor.MessageTypes.get_Item(0);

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
	public player_team Team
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
	public int DsVersion
	{
		get
		{
			return dsVersion_;
		}
		set
		{
			dsVersion_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<int, long> UserParam => userParam_;

	[DebuggerNonUserCode]
	public int NameplateId
	{
		get
		{
			return nameplateId_;
		}
		set
		{
			nameplateId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsSpectator
	{
		get
		{
			return isSpectator_;
		}
		set
		{
			isSpectator_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AfkCheckLevel
	{
		get
		{
			return afkCheckLevel_;
		}
		set
		{
			afkCheckLevel_ = value;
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
		team_ = ((other.team_ != null) ? other.team_.Clone() : null);
		isAi_ = other.isAi_;
		dsVersion_ = other.dsVersion_;
		userParam_ = other.userParam_.Clone();
		nameplateId_ = other.nameplateId_;
		isSpectator_ = other.isSpectator_;
		afkCheckLevel_ = other.afkCheckLevel_;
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
		if (!object.Equals(Team, other.Team))
		{
			return false;
		}
		if (IsAi != other.IsAi)
		{
			return false;
		}
		if (DsVersion != other.DsVersion)
		{
			return false;
		}
		if (!UserParam.Equals(other.UserParam))
		{
			return false;
		}
		if (NameplateId != other.NameplateId)
		{
			return false;
		}
		if (IsSpectator != other.IsSpectator)
		{
			return false;
		}
		if (AfkCheckLevel != other.AfkCheckLevel)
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
		if (team_ != null)
		{
			num ^= Team.GetHashCode();
		}
		if (IsAi)
		{
			num ^= IsAi.GetHashCode();
		}
		if (DsVersion != 0)
		{
			num ^= DsVersion.GetHashCode();
		}
		num ^= UserParam.GetHashCode();
		if (NameplateId != 0)
		{
			num ^= NameplateId.GetHashCode();
		}
		if (IsSpectator)
		{
			num ^= IsSpectator.GetHashCode();
		}
		if (AfkCheckLevel != 0)
		{
			num ^= AfkCheckLevel.GetHashCode();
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
		if (team_ != null)
		{
			output.WriteRawTag(50);
			output.WriteMessage(Team);
		}
		if (IsAi)
		{
			output.WriteRawTag(56);
			output.WriteBool(IsAi);
		}
		if (DsVersion != 0)
		{
			output.WriteRawTag(64);
			output.WriteInt32(DsVersion);
		}
		userParam_.WriteTo(output, _map_userParam_codec);
		if (NameplateId != 0)
		{
			output.WriteRawTag(88);
			output.WriteInt32(NameplateId);
		}
		if (IsSpectator)
		{
			output.WriteRawTag(96);
			output.WriteBool(IsSpectator);
		}
		if (AfkCheckLevel != 0)
		{
			output.WriteRawTag(104);
			output.WriteInt32(AfkCheckLevel);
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
		if (team_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Team);
		}
		if (IsAi)
		{
			num += 2;
		}
		if (DsVersion != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DsVersion);
		}
		num += userParam_.CalculateSize(_map_userParam_codec);
		if (NameplateId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NameplateId);
		}
		if (IsSpectator)
		{
			num += 2;
		}
		if (AfkCheckLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AfkCheckLevel);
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
		if (other == null)
		{
			return;
		}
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
		if (other.team_ != null)
		{
			if (team_ == null)
			{
				Team = new player_team();
			}
			Team.MergeFrom(other.Team);
		}
		if (other.IsAi)
		{
			IsAi = other.IsAi;
		}
		if (other.DsVersion != 0)
		{
			DsVersion = other.DsVersion;
		}
		userParam_.Add(other.userParam_);
		if (other.NameplateId != 0)
		{
			NameplateId = other.NameplateId;
		}
		if (other.IsSpectator)
		{
			IsSpectator = other.IsSpectator;
		}
		if (other.AfkCheckLevel != 0)
		{
			AfkCheckLevel = other.AfkCheckLevel;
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
			case 50u:
				if (team_ == null)
				{
					Team = new player_team();
				}
				input.ReadMessage(Team);
				break;
			case 56u:
				IsAi = input.ReadBool();
				break;
			case 64u:
				DsVersion = input.ReadInt32();
				break;
			case 74u:
				userParam_.AddEntriesFrom(input, _map_userParam_codec);
				break;
			case 88u:
				NameplateId = input.ReadInt32();
				break;
			case 96u:
				IsSpectator = input.ReadBool();
				break;
			case 104u:
				AfkCheckLevel = input.ReadInt32();
				break;
			}
		}
	}
}
