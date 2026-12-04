using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class CreateRoomParam : IMessage<CreateRoomParam>, IMessage, IEquatable<CreateRoomParam>, IDeepCloneable<CreateRoomParam>
{
	private static readonly MessageParser<CreateRoomParam> _parser = new MessageParser<CreateRoomParam>(() => new CreateRoomParam());

	private UnknownFieldSet _unknownFields;

	public const int MapIdFieldNumber = 1;

	private int mapId_;

	public const int NameFieldNumber = 2;

	private string name_ = "";

	public const int SettingFieldNumber = 3;

	private static readonly MapField<int, int>.Codec _map_setting_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 26u);

	private readonly MapField<int, int> setting_ = new MapField<int, int>();

	public const int MatchRoomTypeFieldNumber = 4;

	private string matchRoomType_ = "";

	public const int RoomTypeFieldNumber = 5;

	private int roomType_;

	public const int MapGroupIdFieldNumber = 6;

	private int mapGroupId_;

	public const int ModeParamFieldNumber = 7;

	private int modeParam_;

	public const int OwnerCountryFieldNumber = 8;

	private string ownerCountry_ = "";

	public const int DsVersionFieldNumber = 9;

	private int dsVersion_;

	public const int LobbyModeIdFieldNumber = 10;

	private int lobbyModeId_;

	public const int GameWayFieldNumber = 11;

	private int gameWay_;

	public const int LobbyControlFieldNumber = 12;

	private static readonly MapField<int, int>.Codec _map_lobbyControl_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 98u);

	private readonly MapField<int, int> lobbyControl_ = new MapField<int, int>();

	public const int DsaAreaIdFieldNumber = 13;

	private int dsaAreaId_;

	[DebuggerNonUserCode]
	public static MessageParser<CreateRoomParam> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public string Name
	{
		get
		{
			return name_;
		}
		set
		{
			name_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public MapField<int, int> Setting => setting_;

	[DebuggerNonUserCode]
	public string MatchRoomType
	{
		get
		{
			return matchRoomType_;
		}
		set
		{
			matchRoomType_ = ProtoPreconditions.CheckNotNull(value, "value");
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
	public string OwnerCountry
	{
		get
		{
			return ownerCountry_;
		}
		set
		{
			ownerCountry_ = ProtoPreconditions.CheckNotNull(value, "value");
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
	public int GameWay
	{
		get
		{
			return gameWay_;
		}
		set
		{
			gameWay_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<int, int> LobbyControl => lobbyControl_;

	[DebuggerNonUserCode]
	public int DsaAreaId
	{
		get
		{
			return dsaAreaId_;
		}
		set
		{
			dsaAreaId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CreateRoomParam()
	{
	}

	[DebuggerNonUserCode]
	public CreateRoomParam(CreateRoomParam other)
		: this()
	{
		mapId_ = other.mapId_;
		name_ = other.name_;
		setting_ = other.setting_.Clone();
		matchRoomType_ = other.matchRoomType_;
		roomType_ = other.roomType_;
		mapGroupId_ = other.mapGroupId_;
		modeParam_ = other.modeParam_;
		ownerCountry_ = other.ownerCountry_;
		dsVersion_ = other.dsVersion_;
		lobbyModeId_ = other.lobbyModeId_;
		gameWay_ = other.gameWay_;
		lobbyControl_ = other.lobbyControl_.Clone();
		dsaAreaId_ = other.dsaAreaId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CreateRoomParam Clone()
	{
		return new CreateRoomParam(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CreateRoomParam);
	}

	[DebuggerNonUserCode]
	public bool Equals(CreateRoomParam other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (MapId != other.MapId)
		{
			return false;
		}
		if (Name != other.Name)
		{
			return false;
		}
		if (!Setting.Equals(other.Setting))
		{
			return false;
		}
		if (MatchRoomType != other.MatchRoomType)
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
		if (OwnerCountry != other.OwnerCountry)
		{
			return false;
		}
		if (DsVersion != other.DsVersion)
		{
			return false;
		}
		if (LobbyModeId != other.LobbyModeId)
		{
			return false;
		}
		if (GameWay != other.GameWay)
		{
			return false;
		}
		if (!LobbyControl.Equals(other.LobbyControl))
		{
			return false;
		}
		if (DsaAreaId != other.DsaAreaId)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MapId != 0)
		{
			num ^= MapId.GetHashCode();
		}
		if (Name.Length != 0)
		{
			num ^= Name.GetHashCode();
		}
		num ^= Setting.GetHashCode();
		if (MatchRoomType.Length != 0)
		{
			num ^= MatchRoomType.GetHashCode();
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
		if (OwnerCountry.Length != 0)
		{
			num ^= OwnerCountry.GetHashCode();
		}
		if (DsVersion != 0)
		{
			num ^= DsVersion.GetHashCode();
		}
		if (LobbyModeId != 0)
		{
			num ^= LobbyModeId.GetHashCode();
		}
		if (GameWay != 0)
		{
			num ^= GameWay.GetHashCode();
		}
		num ^= LobbyControl.GetHashCode();
		if (DsaAreaId != 0)
		{
			num ^= DsaAreaId.GetHashCode();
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
		if (MapId != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(MapId);
		}
		if (Name.Length != 0)
		{
			output.WriteRawTag(18);
			output.WriteString(Name);
		}
		setting_.WriteTo(output, _map_setting_codec);
		if (MatchRoomType.Length != 0)
		{
			output.WriteRawTag(34);
			output.WriteString(MatchRoomType);
		}
		if (RoomType != 0)
		{
			output.WriteRawTag(40);
			output.WriteInt32(RoomType);
		}
		if (MapGroupId != 0)
		{
			output.WriteRawTag(48);
			output.WriteInt32(MapGroupId);
		}
		if (ModeParam != 0)
		{
			output.WriteRawTag(56);
			output.WriteInt32(ModeParam);
		}
		if (OwnerCountry.Length != 0)
		{
			output.WriteRawTag(66);
			output.WriteString(OwnerCountry);
		}
		if (DsVersion != 0)
		{
			output.WriteRawTag(72);
			output.WriteInt32(DsVersion);
		}
		if (LobbyModeId != 0)
		{
			output.WriteRawTag(80);
			output.WriteInt32(LobbyModeId);
		}
		if (GameWay != 0)
		{
			output.WriteRawTag(88);
			output.WriteInt32(GameWay);
		}
		lobbyControl_.WriteTo(output, _map_lobbyControl_codec);
		if (DsaAreaId != 0)
		{
			output.WriteRawTag(104);
			output.WriteInt32(DsaAreaId);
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
		if (MapId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MapId);
		}
		if (Name.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Name);
		}
		num += setting_.CalculateSize(_map_setting_codec);
		if (MatchRoomType.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MatchRoomType);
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
		if (OwnerCountry.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OwnerCountry);
		}
		if (DsVersion != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DsVersion);
		}
		if (LobbyModeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LobbyModeId);
		}
		if (GameWay != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GameWay);
		}
		num += lobbyControl_.CalculateSize(_map_lobbyControl_codec);
		if (DsaAreaId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DsaAreaId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CreateRoomParam other)
	{
		if (other != null)
		{
			if (other.MapId != 0)
			{
				MapId = other.MapId;
			}
			if (other.Name.Length != 0)
			{
				Name = other.Name;
			}
			setting_.Add(other.setting_);
			if (other.MatchRoomType.Length != 0)
			{
				MatchRoomType = other.MatchRoomType;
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
			if (other.OwnerCountry.Length != 0)
			{
				OwnerCountry = other.OwnerCountry;
			}
			if (other.DsVersion != 0)
			{
				DsVersion = other.DsVersion;
			}
			if (other.LobbyModeId != 0)
			{
				LobbyModeId = other.LobbyModeId;
			}
			if (other.GameWay != 0)
			{
				GameWay = other.GameWay;
			}
			lobbyControl_.Add(other.lobbyControl_);
			if (other.DsaAreaId != 0)
			{
				DsaAreaId = other.DsaAreaId;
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
				MapId = input.ReadInt32();
				break;
			case 18u:
				Name = input.ReadString();
				break;
			case 26u:
				setting_.AddEntriesFrom(input, _map_setting_codec);
				break;
			case 34u:
				MatchRoomType = input.ReadString();
				break;
			case 40u:
				RoomType = input.ReadInt32();
				break;
			case 48u:
				MapGroupId = input.ReadInt32();
				break;
			case 56u:
				ModeParam = input.ReadInt32();
				break;
			case 66u:
				OwnerCountry = input.ReadString();
				break;
			case 72u:
				DsVersion = input.ReadInt32();
				break;
			case 80u:
				LobbyModeId = input.ReadInt32();
				break;
			case 88u:
				GameWay = input.ReadInt32();
				break;
			case 98u:
				lobbyControl_.AddEntriesFrom(input, _map_lobbyControl_codec);
				break;
			case 104u:
				DsaAreaId = input.ReadInt32();
				break;
			}
		}
	}
}
