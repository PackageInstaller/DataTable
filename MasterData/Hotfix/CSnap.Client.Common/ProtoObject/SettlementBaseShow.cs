using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class SettlementBaseShow : IMessage<SettlementBaseShow>, IMessage, IEquatable<SettlementBaseShow>, IDeepCloneable<SettlementBaseShow>
{
	private static readonly MessageParser<SettlementBaseShow> _parser = new MessageParser<SettlementBaseShow>(() => new SettlementBaseShow());

	private UnknownFieldSet _unknownFields;

	public const int SettlementGuidFieldNumber = 1;

	private ulong settlementGuid_;

	public const int ResultFieldNumber = 2;

	private int result_;

	public const int SettleTimeFieldNumber = 3;

	private long settleTime_;

	public const int DuringFieldNumber = 4;

	private int during_;

	public const int MapIdFieldNumber = 5;

	private int mapId_;

	public const int MvpFieldNumber = 6;

	private bool mvp_;

	public const int DataFieldNumber = 8;

	private static readonly MapField<int, long>.Codec _map_data_codec = new MapField<int, long>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt64(16u), 66u);

	private readonly MapField<int, long> data_ = new MapField<int, long>();

	public const int TroopFieldNumber = 9;

	private static readonly FieldCodec<int> _repeated_troop_codec = FieldCodec.ForInt32(74u);

	private readonly RepeatedField<int> troop_ = new RepeatedField<int>();

	public const int RoomTypeFieldNumber = 10;

	private int roomType_;

	public const int LobbyModeIdFieldNumber = 11;

	private int lobbyModeId_;

	[DebuggerNonUserCode]
	public static MessageParser<SettlementBaseShow> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleReflection.Descriptor.MessageTypes.get_Item(16);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ulong SettlementGuid
	{
		get
		{
			return settlementGuid_;
		}
		set
		{
			settlementGuid_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return result_;
		}
		set
		{
			result_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long SettleTime
	{
		get
		{
			return settleTime_;
		}
		set
		{
			settleTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int During
	{
		get
		{
			return during_;
		}
		set
		{
			during_ = value;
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
	public bool Mvp
	{
		get
		{
			return mvp_;
		}
		set
		{
			mvp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<int, long> Data => data_;

	[DebuggerNonUserCode]
	public RepeatedField<int> Troop => troop_;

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
	public SettlementBaseShow()
	{
	}

	[DebuggerNonUserCode]
	public SettlementBaseShow(SettlementBaseShow other)
		: this()
	{
		settlementGuid_ = other.settlementGuid_;
		result_ = other.result_;
		settleTime_ = other.settleTime_;
		during_ = other.during_;
		mapId_ = other.mapId_;
		mvp_ = other.mvp_;
		data_ = other.data_.Clone();
		troop_ = other.troop_.Clone();
		roomType_ = other.roomType_;
		lobbyModeId_ = other.lobbyModeId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SettlementBaseShow Clone()
	{
		return new SettlementBaseShow(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SettlementBaseShow);
	}

	[DebuggerNonUserCode]
	public bool Equals(SettlementBaseShow other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (SettlementGuid != other.SettlementGuid)
		{
			return false;
		}
		if (Result != other.Result)
		{
			return false;
		}
		if (SettleTime != other.SettleTime)
		{
			return false;
		}
		if (During != other.During)
		{
			return false;
		}
		if (MapId != other.MapId)
		{
			return false;
		}
		if (Mvp != other.Mvp)
		{
			return false;
		}
		if (!Data.Equals(other.Data))
		{
			return false;
		}
		if (!troop_.Equals(other.troop_))
		{
			return false;
		}
		if (RoomType != other.RoomType)
		{
			return false;
		}
		if (LobbyModeId != other.LobbyModeId)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (SettlementGuid != 0L)
		{
			num ^= SettlementGuid.GetHashCode();
		}
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (SettleTime != 0L)
		{
			num ^= SettleTime.GetHashCode();
		}
		if (During != 0)
		{
			num ^= During.GetHashCode();
		}
		if (MapId != 0)
		{
			num ^= MapId.GetHashCode();
		}
		if (Mvp)
		{
			num ^= Mvp.GetHashCode();
		}
		num ^= Data.GetHashCode();
		num ^= troop_.GetHashCode();
		if (RoomType != 0)
		{
			num ^= RoomType.GetHashCode();
		}
		if (LobbyModeId != 0)
		{
			num ^= LobbyModeId.GetHashCode();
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
		if (SettlementGuid != 0L)
		{
			output.WriteRawTag(8);
			output.WriteUInt64(SettlementGuid);
		}
		if (Result != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(Result);
		}
		if (SettleTime != 0L)
		{
			output.WriteRawTag(24);
			output.WriteInt64(SettleTime);
		}
		if (During != 0)
		{
			output.WriteRawTag(32);
			output.WriteInt32(During);
		}
		if (MapId != 0)
		{
			output.WriteRawTag(40);
			output.WriteInt32(MapId);
		}
		if (Mvp)
		{
			output.WriteRawTag(48);
			output.WriteBool(Mvp);
		}
		data_.WriteTo(output, _map_data_codec);
		troop_.WriteTo(output, _repeated_troop_codec);
		if (RoomType != 0)
		{
			output.WriteRawTag(80);
			output.WriteInt32(RoomType);
		}
		if (LobbyModeId != 0)
		{
			output.WriteRawTag(88);
			output.WriteInt32(LobbyModeId);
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
		if (SettlementGuid != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(SettlementGuid);
		}
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (SettleTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(SettleTime);
		}
		if (During != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(During);
		}
		if (MapId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MapId);
		}
		if (Mvp)
		{
			num += 2;
		}
		num += data_.CalculateSize(_map_data_codec);
		num += troop_.CalculateSize(_repeated_troop_codec);
		if (RoomType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoomType);
		}
		if (LobbyModeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LobbyModeId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SettlementBaseShow other)
	{
		if (other != null)
		{
			if (other.SettlementGuid != 0L)
			{
				SettlementGuid = other.SettlementGuid;
			}
			if (other.Result != 0)
			{
				Result = other.Result;
			}
			if (other.SettleTime != 0L)
			{
				SettleTime = other.SettleTime;
			}
			if (other.During != 0)
			{
				During = other.During;
			}
			if (other.MapId != 0)
			{
				MapId = other.MapId;
			}
			if (other.Mvp)
			{
				Mvp = other.Mvp;
			}
			data_.Add(other.data_);
			troop_.Add(other.troop_);
			if (other.RoomType != 0)
			{
				RoomType = other.RoomType;
			}
			if (other.LobbyModeId != 0)
			{
				LobbyModeId = other.LobbyModeId;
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
				SettlementGuid = input.ReadUInt64();
				break;
			case 16u:
				Result = input.ReadInt32();
				break;
			case 24u:
				SettleTime = input.ReadInt64();
				break;
			case 32u:
				During = input.ReadInt32();
				break;
			case 40u:
				MapId = input.ReadInt32();
				break;
			case 48u:
				Mvp = input.ReadBool();
				break;
			case 66u:
				data_.AddEntriesFrom(input, _map_data_codec);
				break;
			case 72u:
			case 74u:
				troop_.AddEntriesFrom(input, _repeated_troop_codec);
				break;
			case 80u:
				RoomType = input.ReadInt32();
				break;
			case 88u:
				LobbyModeId = input.ReadInt32();
				break;
			}
		}
	}
}
