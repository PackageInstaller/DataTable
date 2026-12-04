using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class SC_AllowJoinBattle : IMessage<SC_AllowJoinBattle>, IMessage, IEquatable<SC_AllowJoinBattle>, IDeepCloneable<SC_AllowJoinBattle>
{
	private static readonly MessageParser<SC_AllowJoinBattle> _parser = new MessageParser<SC_AllowJoinBattle>(() => new SC_AllowJoinBattle());

	private UnknownFieldSet _unknownFields;

	public const int DsAddrFieldNumber = 1;

	private string dsAddr_ = "";

	public const int BattleIdFieldNumber = 2;

	private int battleId_;

	public const int MapIdFieldNumber = 3;

	private int mapId_;

	public const int ExtendModeIdFieldNumber = 4;

	private int extendModeId_;

	public const int ReconnectFieldNumber = 5;

	private bool reconnect_;

	public const int RoomTypeFieldNumber = 6;

	private int roomType_;

	public const int SpectatorFieldNumber = 7;

	private bool spectator_;

	public const int AllUsersFieldNumber = 10;

	private static readonly FieldCodec<UserBattleSimpleShow> _repeated_allUsers_codec = FieldCodec.ForMessage(82u, UserBattleSimpleShow.Parser);

	private readonly RepeatedField<UserBattleSimpleShow> allUsers_ = new RepeatedField<UserBattleSimpleShow>();

	[DebuggerNonUserCode]
	public static MessageParser<SC_AllowJoinBattle> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleReflection.Descriptor.MessageTypes.get_Item(6);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public string DsAddr
	{
		get
		{
			return dsAddr_;
		}
		set
		{
			dsAddr_ = ProtoPreconditions.CheckNotNull(value, "value");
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
	public bool Reconnect
	{
		get
		{
			return reconnect_;
		}
		set
		{
			reconnect_ = value;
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
	public bool Spectator
	{
		get
		{
			return spectator_;
		}
		set
		{
			spectator_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<UserBattleSimpleShow> AllUsers => allUsers_;

	[DebuggerNonUserCode]
	public SC_AllowJoinBattle()
	{
	}

	[DebuggerNonUserCode]
	public SC_AllowJoinBattle(SC_AllowJoinBattle other)
		: this()
	{
		dsAddr_ = other.dsAddr_;
		battleId_ = other.battleId_;
		mapId_ = other.mapId_;
		extendModeId_ = other.extendModeId_;
		reconnect_ = other.reconnect_;
		roomType_ = other.roomType_;
		spectator_ = other.spectator_;
		allUsers_ = other.allUsers_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_AllowJoinBattle Clone()
	{
		return new SC_AllowJoinBattle(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_AllowJoinBattle);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_AllowJoinBattle other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (DsAddr != other.DsAddr)
		{
			return false;
		}
		if (BattleId != other.BattleId)
		{
			return false;
		}
		if (MapId != other.MapId)
		{
			return false;
		}
		if (ExtendModeId != other.ExtendModeId)
		{
			return false;
		}
		if (Reconnect != other.Reconnect)
		{
			return false;
		}
		if (RoomType != other.RoomType)
		{
			return false;
		}
		if (Spectator != other.Spectator)
		{
			return false;
		}
		if (!allUsers_.Equals(other.allUsers_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (DsAddr.Length != 0)
		{
			num ^= DsAddr.GetHashCode();
		}
		if (BattleId != 0)
		{
			num ^= BattleId.GetHashCode();
		}
		if (MapId != 0)
		{
			num ^= MapId.GetHashCode();
		}
		if (ExtendModeId != 0)
		{
			num ^= ExtendModeId.GetHashCode();
		}
		if (Reconnect)
		{
			num ^= Reconnect.GetHashCode();
		}
		if (RoomType != 0)
		{
			num ^= RoomType.GetHashCode();
		}
		if (Spectator)
		{
			num ^= Spectator.GetHashCode();
		}
		num ^= allUsers_.GetHashCode();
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
		if (DsAddr.Length != 0)
		{
			output.WriteRawTag(10);
			output.WriteString(DsAddr);
		}
		if (BattleId != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(BattleId);
		}
		if (MapId != 0)
		{
			output.WriteRawTag(24);
			output.WriteInt32(MapId);
		}
		if (ExtendModeId != 0)
		{
			output.WriteRawTag(32);
			output.WriteInt32(ExtendModeId);
		}
		if (Reconnect)
		{
			output.WriteRawTag(40);
			output.WriteBool(Reconnect);
		}
		if (RoomType != 0)
		{
			output.WriteRawTag(48);
			output.WriteInt32(RoomType);
		}
		if (Spectator)
		{
			output.WriteRawTag(56);
			output.WriteBool(Spectator);
		}
		allUsers_.WriteTo(output, _repeated_allUsers_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (DsAddr.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DsAddr);
		}
		if (BattleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleId);
		}
		if (MapId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MapId);
		}
		if (ExtendModeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ExtendModeId);
		}
		if (Reconnect)
		{
			num += 2;
		}
		if (RoomType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoomType);
		}
		if (Spectator)
		{
			num += 2;
		}
		num += allUsers_.CalculateSize(_repeated_allUsers_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_AllowJoinBattle other)
	{
		if (other != null)
		{
			if (other.DsAddr.Length != 0)
			{
				DsAddr = other.DsAddr;
			}
			if (other.BattleId != 0)
			{
				BattleId = other.BattleId;
			}
			if (other.MapId != 0)
			{
				MapId = other.MapId;
			}
			if (other.ExtendModeId != 0)
			{
				ExtendModeId = other.ExtendModeId;
			}
			if (other.Reconnect)
			{
				Reconnect = other.Reconnect;
			}
			if (other.RoomType != 0)
			{
				RoomType = other.RoomType;
			}
			if (other.Spectator)
			{
				Spectator = other.Spectator;
			}
			allUsers_.Add(other.allUsers_);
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
			case 10u:
				DsAddr = input.ReadString();
				break;
			case 16u:
				BattleId = input.ReadInt32();
				break;
			case 24u:
				MapId = input.ReadInt32();
				break;
			case 32u:
				ExtendModeId = input.ReadInt32();
				break;
			case 40u:
				Reconnect = input.ReadBool();
				break;
			case 48u:
				RoomType = input.ReadInt32();
				break;
			case 56u:
				Spectator = input.ReadBool();
				break;
			case 82u:
				allUsers_.AddEntriesFrom(input, _repeated_allUsers_codec);
				break;
			}
		}
	}
}
