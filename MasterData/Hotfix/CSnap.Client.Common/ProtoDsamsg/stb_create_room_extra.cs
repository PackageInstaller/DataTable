using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoDsamsg;

public sealed class stb_create_room_extra : IMessage<stb_create_room_extra>, IMessage, IEquatable<stb_create_room_extra>, IDeepCloneable<stb_create_room_extra>
{
	private static readonly MessageParser<stb_create_room_extra> _parser = new MessageParser<stb_create_room_extra>(() => new stb_create_room_extra());

	private UnknownFieldSet _unknownFields;

	public const int MapIdFieldNumber = 1;

	private int mapId_;

	public const int BattleIdFieldNumber = 2;

	private int battleId_;

	public const int ExtendModeIdFieldNumber = 3;

	private int extendModeId_;

	public const int MapGroupIdFieldNumber = 4;

	private int mapGroupId_;

	public const int ModeParamFieldNumber = 5;

	private int modeParam_;

	public const int InitMemberCountFieldNumber = 6;

	private int initMemberCount_;

	public const int IsAiTestModeFieldNumber = 7;

	private bool isAiTestMode_;

	public const int GameWayFieldNumber = 8;

	private int gameWay_;

	public const int LobbyControlFieldNumber = 9;

	private static readonly MapField<int, int>.Codec _map_lobbyControl_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 74u);

	private readonly MapField<int, int> lobbyControl_ = new MapField<int, int>();

	[DebuggerNonUserCode]
	public static MessageParser<stb_create_room_extra> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => DsDsaReflection.Descriptor.MessageTypes.get_Item(12);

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
	public int BattleId
	{
		get
		{
			return battleId_;
		}
		set
		{
			battleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ExtendModeId
	{
		get
		{
			return extendModeId_;
		}
		set
		{
			extendModeId_ = value;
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
	public int InitMemberCount
	{
		get
		{
			return initMemberCount_;
		}
		set
		{
			initMemberCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsAiTestMode
	{
		get
		{
			return isAiTestMode_;
		}
		set
		{
			isAiTestMode_ = value;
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
	public stb_create_room_extra()
	{
	}

	[DebuggerNonUserCode]
	public stb_create_room_extra(stb_create_room_extra other)
		: this()
	{
		mapId_ = other.mapId_;
		battleId_ = other.battleId_;
		extendModeId_ = other.extendModeId_;
		mapGroupId_ = other.mapGroupId_;
		modeParam_ = other.modeParam_;
		initMemberCount_ = other.initMemberCount_;
		isAiTestMode_ = other.isAiTestMode_;
		gameWay_ = other.gameWay_;
		lobbyControl_ = other.lobbyControl_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public stb_create_room_extra Clone()
	{
		return new stb_create_room_extra(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as stb_create_room_extra);
	}

	[DebuggerNonUserCode]
	public bool Equals(stb_create_room_extra other)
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
		if (BattleId != other.BattleId)
		{
			return false;
		}
		if (ExtendModeId != other.ExtendModeId)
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
		if (InitMemberCount != other.InitMemberCount)
		{
			return false;
		}
		if (IsAiTestMode != other.IsAiTestMode)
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
		if (BattleId != 0)
		{
			num ^= BattleId.GetHashCode();
		}
		if (ExtendModeId != 0)
		{
			num ^= ExtendModeId.GetHashCode();
		}
		if (MapGroupId != 0)
		{
			num ^= MapGroupId.GetHashCode();
		}
		if (ModeParam != 0)
		{
			num ^= ModeParam.GetHashCode();
		}
		if (InitMemberCount != 0)
		{
			num ^= InitMemberCount.GetHashCode();
		}
		if (IsAiTestMode)
		{
			num ^= IsAiTestMode.GetHashCode();
		}
		if (GameWay != 0)
		{
			num ^= GameWay.GetHashCode();
		}
		num ^= LobbyControl.GetHashCode();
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
		if (BattleId != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(BattleId);
		}
		if (ExtendModeId != 0)
		{
			output.WriteRawTag(24);
			output.WriteInt32(ExtendModeId);
		}
		if (MapGroupId != 0)
		{
			output.WriteRawTag(32);
			output.WriteInt32(MapGroupId);
		}
		if (ModeParam != 0)
		{
			output.WriteRawTag(40);
			output.WriteInt32(ModeParam);
		}
		if (InitMemberCount != 0)
		{
			output.WriteRawTag(48);
			output.WriteInt32(InitMemberCount);
		}
		if (IsAiTestMode)
		{
			output.WriteRawTag(56);
			output.WriteBool(IsAiTestMode);
		}
		if (GameWay != 0)
		{
			output.WriteRawTag(64);
			output.WriteInt32(GameWay);
		}
		lobbyControl_.WriteTo(output, _map_lobbyControl_codec);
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
		if (BattleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleId);
		}
		if (ExtendModeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ExtendModeId);
		}
		if (MapGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MapGroupId);
		}
		if (ModeParam != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ModeParam);
		}
		if (InitMemberCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InitMemberCount);
		}
		if (IsAiTestMode)
		{
			num += 2;
		}
		if (GameWay != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GameWay);
		}
		num += lobbyControl_.CalculateSize(_map_lobbyControl_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(stb_create_room_extra other)
	{
		if (other != null)
		{
			if (other.MapId != 0)
			{
				MapId = other.MapId;
			}
			if (other.BattleId != 0)
			{
				BattleId = other.BattleId;
			}
			if (other.ExtendModeId != 0)
			{
				ExtendModeId = other.ExtendModeId;
			}
			if (other.MapGroupId != 0)
			{
				MapGroupId = other.MapGroupId;
			}
			if (other.ModeParam != 0)
			{
				ModeParam = other.ModeParam;
			}
			if (other.InitMemberCount != 0)
			{
				InitMemberCount = other.InitMemberCount;
			}
			if (other.IsAiTestMode)
			{
				IsAiTestMode = other.IsAiTestMode;
			}
			if (other.GameWay != 0)
			{
				GameWay = other.GameWay;
			}
			lobbyControl_.Add(other.lobbyControl_);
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
			case 16u:
				BattleId = input.ReadInt32();
				break;
			case 24u:
				ExtendModeId = input.ReadInt32();
				break;
			case 32u:
				MapGroupId = input.ReadInt32();
				break;
			case 40u:
				ModeParam = input.ReadInt32();
				break;
			case 48u:
				InitMemberCount = input.ReadInt32();
				break;
			case 56u:
				IsAiTestMode = input.ReadBool();
				break;
			case 64u:
				GameWay = input.ReadInt32();
				break;
			case 74u:
				lobbyControl_.AddEntriesFrom(input, _map_lobbyControl_codec);
				break;
			}
		}
	}
}
