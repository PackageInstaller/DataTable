using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class RoomSettlement : IMessage<RoomSettlement>, IMessage, IEquatable<RoomSettlement>, IDeepCloneable<RoomSettlement>
{
	private static readonly MessageParser<RoomSettlement> _parser = new MessageParser<RoomSettlement>(() => new RoomSettlement());

	private UnknownFieldSet _unknownFields;

	public const int MapIdFieldNumber = 1;

	private int mapId_;

	public const int BattleTypeFieldNumber = 2;

	private int battleType_;

	public const int SettleShowUsersFieldNumber = 3;

	private static readonly FieldCodec<UserSettleShowInfo> _repeated_settleShowUsers_codec = FieldCodec.ForMessage(26u, UserSettleShowInfo.Parser);

	private readonly RepeatedField<UserSettleShowInfo> settleShowUsers_ = new RepeatedField<UserSettleShowInfo>();

	public const int ResultFieldNumber = 4;

	private int result_;

	public const int SettleTimeFieldNumber = 5;

	private long settleTime_;

	public const int RoomTypeFieldNumber = 6;

	private int roomType_;

	public const int ModeParamFieldNumber = 7;

	private int modeParam_;

	public const int CampStatisticFieldNumber = 10;

	private static readonly MapField<int, CampStatistic>.Codec _map_campStatistic_codec = new MapField<int, CampStatistic>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForMessage(18u, ProtoObject.CampStatistic.Parser), 82u);

	private readonly MapField<int, CampStatistic> campStatistic_ = new MapField<int, CampStatistic>();

	public const int DuringTimeFieldNumber = 11;

	private int duringTime_;

	public const int SettlementGuidFieldNumber = 12;

	private ulong settlementGuid_;

	public const int MapGroupIdFieldNumber = 13;

	private int mapGroupId_;

	public const int LobbyModeIdFieldNumber = 14;

	private int lobbyModeId_;

	public const int BattleIdFieldNumber = 15;

	private int battleId_;

	public const int WinnerCampFieldNumber = 16;

	private int winnerCamp_;

	public const int GameWayFieldNumber = 17;

	private int gameWay_;

	[DebuggerNonUserCode]
	public static MessageParser<RoomSettlement> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleReflection.Descriptor.MessageTypes.get_Item(10);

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
	public RepeatedField<UserSettleShowInfo> SettleShowUsers => settleShowUsers_;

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
	public MapField<int, CampStatistic> CampStatistic => campStatistic_;

	[DebuggerNonUserCode]
	public int DuringTime
	{
		get
		{
			return duringTime_;
		}
		set
		{
			duringTime_ = value;
		}
	}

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
	public int WinnerCamp
	{
		get
		{
			return winnerCamp_;
		}
		set
		{
			winnerCamp_ = value;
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
	public RoomSettlement()
	{
	}

	[DebuggerNonUserCode]
	public RoomSettlement(RoomSettlement other)
		: this()
	{
		mapId_ = other.mapId_;
		battleType_ = other.battleType_;
		settleShowUsers_ = other.settleShowUsers_.Clone();
		result_ = other.result_;
		settleTime_ = other.settleTime_;
		roomType_ = other.roomType_;
		modeParam_ = other.modeParam_;
		campStatistic_ = other.campStatistic_.Clone();
		duringTime_ = other.duringTime_;
		settlementGuid_ = other.settlementGuid_;
		mapGroupId_ = other.mapGroupId_;
		lobbyModeId_ = other.lobbyModeId_;
		battleId_ = other.battleId_;
		winnerCamp_ = other.winnerCamp_;
		gameWay_ = other.gameWay_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public RoomSettlement Clone()
	{
		return new RoomSettlement(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as RoomSettlement);
	}

	[DebuggerNonUserCode]
	public bool Equals(RoomSettlement other)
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
		if (BattleType != other.BattleType)
		{
			return false;
		}
		if (!settleShowUsers_.Equals(other.settleShowUsers_))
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
		if (RoomType != other.RoomType)
		{
			return false;
		}
		if (ModeParam != other.ModeParam)
		{
			return false;
		}
		if (!CampStatistic.Equals(other.CampStatistic))
		{
			return false;
		}
		if (DuringTime != other.DuringTime)
		{
			return false;
		}
		if (SettlementGuid != other.SettlementGuid)
		{
			return false;
		}
		if (MapGroupId != other.MapGroupId)
		{
			return false;
		}
		if (LobbyModeId != other.LobbyModeId)
		{
			return false;
		}
		if (BattleId != other.BattleId)
		{
			return false;
		}
		if (WinnerCamp != other.WinnerCamp)
		{
			return false;
		}
		if (GameWay != other.GameWay)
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
		if (BattleType != 0)
		{
			num ^= BattleType.GetHashCode();
		}
		num ^= settleShowUsers_.GetHashCode();
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (SettleTime != 0L)
		{
			num ^= SettleTime.GetHashCode();
		}
		if (RoomType != 0)
		{
			num ^= RoomType.GetHashCode();
		}
		if (ModeParam != 0)
		{
			num ^= ModeParam.GetHashCode();
		}
		num ^= CampStatistic.GetHashCode();
		if (DuringTime != 0)
		{
			num ^= DuringTime.GetHashCode();
		}
		if (SettlementGuid != 0L)
		{
			num ^= SettlementGuid.GetHashCode();
		}
		if (MapGroupId != 0)
		{
			num ^= MapGroupId.GetHashCode();
		}
		if (LobbyModeId != 0)
		{
			num ^= LobbyModeId.GetHashCode();
		}
		if (BattleId != 0)
		{
			num ^= BattleId.GetHashCode();
		}
		if (WinnerCamp != 0)
		{
			num ^= WinnerCamp.GetHashCode();
		}
		if (GameWay != 0)
		{
			num ^= GameWay.GetHashCode();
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
		if (BattleType != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(BattleType);
		}
		settleShowUsers_.WriteTo(output, _repeated_settleShowUsers_codec);
		if (Result != 0)
		{
			output.WriteRawTag(32);
			output.WriteInt32(Result);
		}
		if (SettleTime != 0L)
		{
			output.WriteRawTag(40);
			output.WriteInt64(SettleTime);
		}
		if (RoomType != 0)
		{
			output.WriteRawTag(48);
			output.WriteInt32(RoomType);
		}
		if (ModeParam != 0)
		{
			output.WriteRawTag(56);
			output.WriteInt32(ModeParam);
		}
		campStatistic_.WriteTo(output, _map_campStatistic_codec);
		if (DuringTime != 0)
		{
			output.WriteRawTag(88);
			output.WriteInt32(DuringTime);
		}
		if (SettlementGuid != 0L)
		{
			output.WriteRawTag(96);
			output.WriteUInt64(SettlementGuid);
		}
		if (MapGroupId != 0)
		{
			output.WriteRawTag(104);
			output.WriteInt32(MapGroupId);
		}
		if (LobbyModeId != 0)
		{
			output.WriteRawTag(112);
			output.WriteInt32(LobbyModeId);
		}
		if (BattleId != 0)
		{
			output.WriteRawTag(120);
			output.WriteInt32(BattleId);
		}
		if (WinnerCamp != 0)
		{
			output.WriteRawTag(128, 1);
			output.WriteInt32(WinnerCamp);
		}
		if (GameWay != 0)
		{
			output.WriteRawTag(136, 1);
			output.WriteInt32(GameWay);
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
		if (BattleType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleType);
		}
		num += settleShowUsers_.CalculateSize(_repeated_settleShowUsers_codec);
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (SettleTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(SettleTime);
		}
		if (RoomType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoomType);
		}
		if (ModeParam != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ModeParam);
		}
		num += campStatistic_.CalculateSize(_map_campStatistic_codec);
		if (DuringTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DuringTime);
		}
		if (SettlementGuid != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(SettlementGuid);
		}
		if (MapGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MapGroupId);
		}
		if (LobbyModeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LobbyModeId);
		}
		if (BattleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleId);
		}
		if (WinnerCamp != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(WinnerCamp);
		}
		if (GameWay != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(GameWay);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(RoomSettlement other)
	{
		if (other != null)
		{
			if (other.MapId != 0)
			{
				MapId = other.MapId;
			}
			if (other.BattleType != 0)
			{
				BattleType = other.BattleType;
			}
			settleShowUsers_.Add(other.settleShowUsers_);
			if (other.Result != 0)
			{
				Result = other.Result;
			}
			if (other.SettleTime != 0L)
			{
				SettleTime = other.SettleTime;
			}
			if (other.RoomType != 0)
			{
				RoomType = other.RoomType;
			}
			if (other.ModeParam != 0)
			{
				ModeParam = other.ModeParam;
			}
			campStatistic_.Add(other.campStatistic_);
			if (other.DuringTime != 0)
			{
				DuringTime = other.DuringTime;
			}
			if (other.SettlementGuid != 0L)
			{
				SettlementGuid = other.SettlementGuid;
			}
			if (other.MapGroupId != 0)
			{
				MapGroupId = other.MapGroupId;
			}
			if (other.LobbyModeId != 0)
			{
				LobbyModeId = other.LobbyModeId;
			}
			if (other.BattleId != 0)
			{
				BattleId = other.BattleId;
			}
			if (other.WinnerCamp != 0)
			{
				WinnerCamp = other.WinnerCamp;
			}
			if (other.GameWay != 0)
			{
				GameWay = other.GameWay;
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
			case 16u:
				BattleType = input.ReadInt32();
				break;
			case 26u:
				settleShowUsers_.AddEntriesFrom(input, _repeated_settleShowUsers_codec);
				break;
			case 32u:
				Result = input.ReadInt32();
				break;
			case 40u:
				SettleTime = input.ReadInt64();
				break;
			case 48u:
				RoomType = input.ReadInt32();
				break;
			case 56u:
				ModeParam = input.ReadInt32();
				break;
			case 82u:
				campStatistic_.AddEntriesFrom(input, _map_campStatistic_codec);
				break;
			case 88u:
				DuringTime = input.ReadInt32();
				break;
			case 96u:
				SettlementGuid = input.ReadUInt64();
				break;
			case 104u:
				MapGroupId = input.ReadInt32();
				break;
			case 112u:
				LobbyModeId = input.ReadInt32();
				break;
			case 120u:
				BattleId = input.ReadInt32();
				break;
			case 128u:
				WinnerCamp = input.ReadInt32();
				break;
			case 136u:
				GameWay = input.ReadInt32();
				break;
			}
		}
	}
}
