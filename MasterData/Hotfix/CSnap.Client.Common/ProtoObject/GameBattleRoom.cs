using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class GameBattleRoom : IMessage<GameBattleRoom>, IMessage, IEquatable<GameBattleRoom>, IDeepCloneable<GameBattleRoom>
{
	private static readonly MessageParser<GameBattleRoom> _parser = new MessageParser<GameBattleRoom>(() => new GameBattleRoom());

	private UnknownFieldSet _unknownFields;

	public const int RoomIdFieldNumber = 1;

	private uint roomId_;

	public const int AllUsersFieldNumber = 2;

	private static readonly FieldCodec<UserBattleShowInfo> _repeated_allUsers_codec = FieldCodec.ForMessage(18u, UserBattleShowInfo.Parser);

	private readonly RepeatedField<UserBattleShowInfo> allUsers_ = new RepeatedField<UserBattleShowInfo>();

	public const int BattleTypeFieldNumber = 3;

	private int battleType_;

	public const int MapIdFieldNumber = 4;

	private int mapId_;

	public const int RoomNameFieldNumber = 5;

	private string roomName_ = "";

	public const int SettingFieldNumber = 6;

	private static readonly MapField<int, int>.Codec _map_setting_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 50u);

	private readonly MapField<int, int> setting_ = new MapField<int, int>();

	public const int RoomStateFieldNumber = 7;

	private int roomState_;

	public const int RoomTypeFieldNumber = 8;

	private int roomType_;

	public const int MapGroupIdFieldNumber = 9;

	private int mapGroupId_;

	public const int ModeParamFieldNumber = 10;

	private int modeParam_;

	public const int LobbyModeIdFieldNumber = 11;

	private int lobbyModeId_;

	public const int SpectatorsFieldNumber = 12;

	private static readonly FieldCodec<UserBaseSimpleShow> _repeated_spectators_codec = FieldCodec.ForMessage(98u, UserBaseSimpleShow.Parser);

	private readonly RepeatedField<UserBaseSimpleShow> spectators_ = new RepeatedField<UserBaseSimpleShow>();

	public const int AllSpectatorFieldNumber = 13;

	private static readonly FieldCodec<UserBattleShowInfo> _repeated_allSpectator_codec = FieldCodec.ForMessage(106u, UserBattleShowInfo.Parser);

	private readonly RepeatedField<UserBattleShowInfo> allSpectator_ = new RepeatedField<UserBattleShowInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<GameBattleRoom> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public uint RoomId
	{
		get
		{
			return roomId_;
		}
		set
		{
			roomId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<UserBattleShowInfo> AllUsers => allUsers_;

	[DebuggerNonUserCode]
	public int BattleType
	{
		get
		{
			return battleType_;
		}
		set
		{
			battleType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MapId
	{
		get
		{
			return mapId_;
		}
		set
		{
			mapId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string RoomName
	{
		get
		{
			return roomName_;
		}
		set
		{
			roomName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public MapField<int, int> Setting => setting_;

	[DebuggerNonUserCode]
	public int RoomState
	{
		get
		{
			return roomState_;
		}
		set
		{
			roomState_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RoomType
	{
		get
		{
			return roomType_;
		}
		set
		{
			roomType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MapGroupId
	{
		get
		{
			return mapGroupId_;
		}
		set
		{
			mapGroupId_ = value;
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
	public RepeatedField<UserBaseSimpleShow> Spectators => spectators_;

	[DebuggerNonUserCode]
	public RepeatedField<UserBattleShowInfo> AllSpectator => allSpectator_;

	[DebuggerNonUserCode]
	public GameBattleRoom()
	{
	}

	[DebuggerNonUserCode]
	public GameBattleRoom(GameBattleRoom other)
		: this()
	{
		roomId_ = other.roomId_;
		allUsers_ = other.allUsers_.Clone();
		battleType_ = other.battleType_;
		mapId_ = other.mapId_;
		roomName_ = other.roomName_;
		setting_ = other.setting_.Clone();
		roomState_ = other.roomState_;
		roomType_ = other.roomType_;
		mapGroupId_ = other.mapGroupId_;
		modeParam_ = other.modeParam_;
		lobbyModeId_ = other.lobbyModeId_;
		spectators_ = other.spectators_.Clone();
		allSpectator_ = other.allSpectator_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public GameBattleRoom Clone()
	{
		return new GameBattleRoom(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as GameBattleRoom);
	}

	[DebuggerNonUserCode]
	public bool Equals(GameBattleRoom other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (RoomId != other.RoomId)
		{
			return false;
		}
		if (!allUsers_.Equals(other.allUsers_))
		{
			return false;
		}
		if (BattleType != other.BattleType)
		{
			return false;
		}
		if (MapId != other.MapId)
		{
			return false;
		}
		if (RoomName != other.RoomName)
		{
			return false;
		}
		if (!Setting.Equals(other.Setting))
		{
			return false;
		}
		if (RoomState != other.RoomState)
		{
			return false;
		}
		if (RoomType != other.RoomType)
		{
			return false;
		}
		if (MapGroupId != other.MapGroupId)
		{
			return false;
		}
		if (ModeParam != other.ModeParam)
		{
			return false;
		}
		if (LobbyModeId != other.LobbyModeId)
		{
			return false;
		}
		if (!spectators_.Equals(other.spectators_))
		{
			return false;
		}
		if (!allSpectator_.Equals(other.allSpectator_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (RoomId != 0)
		{
			num ^= RoomId.GetHashCode();
		}
		num ^= allUsers_.GetHashCode();
		if (BattleType != 0)
		{
			num ^= BattleType.GetHashCode();
		}
		if (MapId != 0)
		{
			num ^= MapId.GetHashCode();
		}
		if (RoomName.Length != 0)
		{
			num ^= RoomName.GetHashCode();
		}
		num ^= Setting.GetHashCode();
		if (RoomState != 0)
		{
			num ^= RoomState.GetHashCode();
		}
		if (RoomType != 0)
		{
			num ^= RoomType.GetHashCode();
		}
		if (MapGroupId != 0)
		{
			num ^= MapGroupId.GetHashCode();
		}
		if (ModeParam != 0)
		{
			num ^= ModeParam.GetHashCode();
		}
		if (LobbyModeId != 0)
		{
			num ^= LobbyModeId.GetHashCode();
		}
		num ^= spectators_.GetHashCode();
		num ^= allSpectator_.GetHashCode();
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
		if (RoomId != 0)
		{
			output.WriteRawTag(8);
			output.WriteUInt32(RoomId);
		}
		allUsers_.WriteTo(output, _repeated_allUsers_codec);
		if (BattleType != 0)
		{
			output.WriteRawTag(24);
			output.WriteInt32(BattleType);
		}
		if (MapId != 0)
		{
			output.WriteRawTag(32);
			output.WriteInt32(MapId);
		}
		if (RoomName.Length != 0)
		{
			output.WriteRawTag(42);
			output.WriteString(RoomName);
		}
		setting_.WriteTo(output, _map_setting_codec);
		if (RoomState != 0)
		{
			output.WriteRawTag(56);
			output.WriteInt32(RoomState);
		}
		if (RoomType != 0)
		{
			output.WriteRawTag(64);
			output.WriteInt32(RoomType);
		}
		if (MapGroupId != 0)
		{
			output.WriteRawTag(72);
			output.WriteInt32(MapGroupId);
		}
		if (ModeParam != 0)
		{
			output.WriteRawTag(80);
			output.WriteInt32(ModeParam);
		}
		if (LobbyModeId != 0)
		{
			output.WriteRawTag(88);
			output.WriteInt32(LobbyModeId);
		}
		spectators_.WriteTo(output, _repeated_spectators_codec);
		allSpectator_.WriteTo(output, _repeated_allSpectator_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (RoomId != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(RoomId);
		}
		num += allUsers_.CalculateSize(_repeated_allUsers_codec);
		if (BattleType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleType);
		}
		if (MapId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MapId);
		}
		if (RoomName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(RoomName);
		}
		num += setting_.CalculateSize(_map_setting_codec);
		if (RoomState != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoomState);
		}
		if (RoomType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoomType);
		}
		if (MapGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MapGroupId);
		}
		if (ModeParam != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ModeParam);
		}
		if (LobbyModeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LobbyModeId);
		}
		num += spectators_.CalculateSize(_repeated_spectators_codec);
		num += allSpectator_.CalculateSize(_repeated_allSpectator_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GameBattleRoom other)
	{
		if (other != null)
		{
			if (other.RoomId != 0)
			{
				RoomId = other.RoomId;
			}
			allUsers_.Add(other.allUsers_);
			if (other.BattleType != 0)
			{
				BattleType = other.BattleType;
			}
			if (other.MapId != 0)
			{
				MapId = other.MapId;
			}
			if (other.RoomName.Length != 0)
			{
				RoomName = other.RoomName;
			}
			setting_.Add(other.setting_);
			if (other.RoomState != 0)
			{
				RoomState = other.RoomState;
			}
			if (other.RoomType != 0)
			{
				RoomType = other.RoomType;
			}
			if (other.MapGroupId != 0)
			{
				MapGroupId = other.MapGroupId;
			}
			if (other.ModeParam != 0)
			{
				ModeParam = other.ModeParam;
			}
			if (other.LobbyModeId != 0)
			{
				LobbyModeId = other.LobbyModeId;
			}
			spectators_.Add(other.spectators_);
			allSpectator_.Add(other.allSpectator_);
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
				RoomId = input.ReadUInt32();
				break;
			case 18u:
				allUsers_.AddEntriesFrom(input, _repeated_allUsers_codec);
				break;
			case 24u:
				BattleType = input.ReadInt32();
				break;
			case 32u:
				MapId = input.ReadInt32();
				break;
			case 42u:
				RoomName = input.ReadString();
				break;
			case 50u:
				setting_.AddEntriesFrom(input, _map_setting_codec);
				break;
			case 56u:
				RoomState = input.ReadInt32();
				break;
			case 64u:
				RoomType = input.ReadInt32();
				break;
			case 72u:
				MapGroupId = input.ReadInt32();
				break;
			case 80u:
				ModeParam = input.ReadInt32();
				break;
			case 88u:
				LobbyModeId = input.ReadInt32();
				break;
			case 98u:
				spectators_.AddEntriesFrom(input, _repeated_spectators_codec);
				break;
			case 106u:
				allSpectator_.AddEntriesFrom(input, _repeated_allSpectator_codec);
				break;
			}
		}
	}
}
