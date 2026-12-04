using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class GameBattleRoomOverview : IMessage<GameBattleRoomOverview>, IMessage, IEquatable<GameBattleRoomOverview>, IDeepCloneable<GameBattleRoomOverview>
{
	private static readonly MessageParser<GameBattleRoomOverview> _parser = new MessageParser<GameBattleRoomOverview>(() => new GameBattleRoomOverview());

	private UnknownFieldSet _unknownFields;

	public const int RoomIdFieldNumber = 1;

	private uint roomId_;

	public const int RoomNameFieldNumber = 2;

	private string roomName_ = "";

	public const int BattleTypeFieldNumber = 3;

	private int battleType_;

	public const int MapIdFieldNumber = 4;

	private int mapId_;

	public const int RoomStateFieldNumber = 5;

	private int roomState_;

	public const int CountFieldNumber = 6;

	private int count_;

	public const int CountLimitFieldNumber = 7;

	private int countLimit_;

	public const int RoomTypeFieldNumber = 8;

	private int roomType_;

	public const int SettingFieldNumber = 9;

	private static readonly MapField<int, int>.Codec _map_setting_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 74u);

	private readonly MapField<int, int> setting_ = new MapField<int, int>();

	public const int LobbyModeIdFieldNumber = 10;

	private int lobbyModeId_;

	public const int SpectatorCountFieldNumber = 11;

	private int spectatorCount_;

	public const int SpectatorLimitFieldNumber = 12;

	private int spectatorLimit_;

	public const int RoomOwnerIdFieldNumber = 13;

	private uint roomOwnerId_;

	[DebuggerNonUserCode]
	public static MessageParser<GameBattleRoomOverview> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleReflection.Descriptor.MessageTypes.get_Item(3);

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
	public int Count
	{
		get
		{
			return count_;
		}
		set
		{
			count_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CountLimit
	{
		get
		{
			return countLimit_;
		}
		set
		{
			countLimit_ = value;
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
	public MapField<int, int> Setting => setting_;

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
	public int SpectatorCount
	{
		get
		{
			return spectatorCount_;
		}
		set
		{
			spectatorCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SpectatorLimit
	{
		get
		{
			return spectatorLimit_;
		}
		set
		{
			spectatorLimit_ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint RoomOwnerId
	{
		get
		{
			return roomOwnerId_;
		}
		set
		{
			roomOwnerId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public GameBattleRoomOverview()
	{
	}

	[DebuggerNonUserCode]
	public GameBattleRoomOverview(GameBattleRoomOverview other)
		: this()
	{
		roomId_ = other.roomId_;
		roomName_ = other.roomName_;
		battleType_ = other.battleType_;
		mapId_ = other.mapId_;
		roomState_ = other.roomState_;
		count_ = other.count_;
		countLimit_ = other.countLimit_;
		roomType_ = other.roomType_;
		setting_ = other.setting_.Clone();
		lobbyModeId_ = other.lobbyModeId_;
		spectatorCount_ = other.spectatorCount_;
		spectatorLimit_ = other.spectatorLimit_;
		roomOwnerId_ = other.roomOwnerId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public GameBattleRoomOverview Clone()
	{
		return new GameBattleRoomOverview(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as GameBattleRoomOverview);
	}

	[DebuggerNonUserCode]
	public bool Equals(GameBattleRoomOverview other)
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
		if (RoomName != other.RoomName)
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
		if (RoomState != other.RoomState)
		{
			return false;
		}
		if (Count != other.Count)
		{
			return false;
		}
		if (CountLimit != other.CountLimit)
		{
			return false;
		}
		if (RoomType != other.RoomType)
		{
			return false;
		}
		if (!Setting.Equals(other.Setting))
		{
			return false;
		}
		if (LobbyModeId != other.LobbyModeId)
		{
			return false;
		}
		if (SpectatorCount != other.SpectatorCount)
		{
			return false;
		}
		if (SpectatorLimit != other.SpectatorLimit)
		{
			return false;
		}
		if (RoomOwnerId != other.RoomOwnerId)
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
		if (RoomName.Length != 0)
		{
			num ^= RoomName.GetHashCode();
		}
		if (BattleType != 0)
		{
			num ^= BattleType.GetHashCode();
		}
		if (MapId != 0)
		{
			num ^= MapId.GetHashCode();
		}
		if (RoomState != 0)
		{
			num ^= RoomState.GetHashCode();
		}
		if (Count != 0)
		{
			num ^= Count.GetHashCode();
		}
		if (CountLimit != 0)
		{
			num ^= CountLimit.GetHashCode();
		}
		if (RoomType != 0)
		{
			num ^= RoomType.GetHashCode();
		}
		num ^= Setting.GetHashCode();
		if (LobbyModeId != 0)
		{
			num ^= LobbyModeId.GetHashCode();
		}
		if (SpectatorCount != 0)
		{
			num ^= SpectatorCount.GetHashCode();
		}
		if (SpectatorLimit != 0)
		{
			num ^= SpectatorLimit.GetHashCode();
		}
		if (RoomOwnerId != 0)
		{
			num ^= RoomOwnerId.GetHashCode();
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
		if (RoomId != 0)
		{
			output.WriteRawTag(8);
			output.WriteUInt32(RoomId);
		}
		if (RoomName.Length != 0)
		{
			output.WriteRawTag(18);
			output.WriteString(RoomName);
		}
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
		if (RoomState != 0)
		{
			output.WriteRawTag(40);
			output.WriteInt32(RoomState);
		}
		if (Count != 0)
		{
			output.WriteRawTag(48);
			output.WriteInt32(Count);
		}
		if (CountLimit != 0)
		{
			output.WriteRawTag(56);
			output.WriteInt32(CountLimit);
		}
		if (RoomType != 0)
		{
			output.WriteRawTag(64);
			output.WriteInt32(RoomType);
		}
		setting_.WriteTo(output, _map_setting_codec);
		if (LobbyModeId != 0)
		{
			output.WriteRawTag(80);
			output.WriteInt32(LobbyModeId);
		}
		if (SpectatorCount != 0)
		{
			output.WriteRawTag(88);
			output.WriteInt32(SpectatorCount);
		}
		if (SpectatorLimit != 0)
		{
			output.WriteRawTag(96);
			output.WriteInt32(SpectatorLimit);
		}
		if (RoomOwnerId != 0)
		{
			output.WriteRawTag(104);
			output.WriteUInt32(RoomOwnerId);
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
		if (RoomId != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(RoomId);
		}
		if (RoomName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(RoomName);
		}
		if (BattleType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleType);
		}
		if (MapId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MapId);
		}
		if (RoomState != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoomState);
		}
		if (Count != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Count);
		}
		if (CountLimit != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CountLimit);
		}
		if (RoomType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoomType);
		}
		num += setting_.CalculateSize(_map_setting_codec);
		if (LobbyModeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LobbyModeId);
		}
		if (SpectatorCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SpectatorCount);
		}
		if (SpectatorLimit != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SpectatorLimit);
		}
		if (RoomOwnerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(RoomOwnerId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GameBattleRoomOverview other)
	{
		if (other != null)
		{
			if (other.RoomId != 0)
			{
				RoomId = other.RoomId;
			}
			if (other.RoomName.Length != 0)
			{
				RoomName = other.RoomName;
			}
			if (other.BattleType != 0)
			{
				BattleType = other.BattleType;
			}
			if (other.MapId != 0)
			{
				MapId = other.MapId;
			}
			if (other.RoomState != 0)
			{
				RoomState = other.RoomState;
			}
			if (other.Count != 0)
			{
				Count = other.Count;
			}
			if (other.CountLimit != 0)
			{
				CountLimit = other.CountLimit;
			}
			if (other.RoomType != 0)
			{
				RoomType = other.RoomType;
			}
			setting_.Add(other.setting_);
			if (other.LobbyModeId != 0)
			{
				LobbyModeId = other.LobbyModeId;
			}
			if (other.SpectatorCount != 0)
			{
				SpectatorCount = other.SpectatorCount;
			}
			if (other.SpectatorLimit != 0)
			{
				SpectatorLimit = other.SpectatorLimit;
			}
			if (other.RoomOwnerId != 0)
			{
				RoomOwnerId = other.RoomOwnerId;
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
				RoomId = input.ReadUInt32();
				break;
			case 18u:
				RoomName = input.ReadString();
				break;
			case 24u:
				BattleType = input.ReadInt32();
				break;
			case 32u:
				MapId = input.ReadInt32();
				break;
			case 40u:
				RoomState = input.ReadInt32();
				break;
			case 48u:
				Count = input.ReadInt32();
				break;
			case 56u:
				CountLimit = input.ReadInt32();
				break;
			case 64u:
				RoomType = input.ReadInt32();
				break;
			case 74u:
				setting_.AddEntriesFrom(input, _map_setting_codec);
				break;
			case 80u:
				LobbyModeId = input.ReadInt32();
				break;
			case 88u:
				SpectatorCount = input.ReadInt32();
				break;
			case 96u:
				SpectatorLimit = input.ReadInt32();
				break;
			case 104u:
				RoomOwnerId = input.ReadUInt32();
				break;
			}
		}
	}
}
