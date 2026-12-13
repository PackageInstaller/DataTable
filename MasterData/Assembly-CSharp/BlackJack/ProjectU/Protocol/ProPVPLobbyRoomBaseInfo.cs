using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProPVPLobbyRoomBaseInfo : IMessage<ProPVPLobbyRoomBaseInfo>, IMessage, IEquatable<ProPVPLobbyRoomBaseInfo>, IDeepCloneable<ProPVPLobbyRoomBaseInfo>
{
	private static readonly MessageParser<ProPVPLobbyRoomBaseInfo> _parser = new MessageParser<ProPVPLobbyRoomBaseInfo>(() => new ProPVPLobbyRoomBaseInfo());

	private UnknownFieldSet _unknownFields;

	public const int InitInfoFieldNumber = 1;

	private ProPVPLobbyRoomInitInfo InitInfo_;

	public const int PlayerInfosFieldNumber = 2;

	private static readonly MapField<string, ProPVPLobbyRoomPlayerBaseInfo>.Codec _map_PlayerInfos_codec = new MapField<string, ProPVPLobbyRoomPlayerBaseInfo>.Codec(FieldCodec.ForString(10u), FieldCodec.ForMessage(18u, ProPVPLobbyRoomPlayerBaseInfo.Parser), 18u);

	private readonly MapField<string, ProPVPLobbyRoomPlayerBaseInfo> PlayerInfos_ = new MapField<string, ProPVPLobbyRoomPlayerBaseInfo>();

	public const int RoomIdFieldNumber = 3;

	private int RoomId_;

	public const int RoomSessionFieldNumber = 4;

	private ulong RoomSession_;

	public const int GameSessionIdFieldNumber = 5;

	private ulong GameSessionId_;

	public const int RoomStateFieldNumber = 6;

	private int RoomState_;

	public const int CreateTimeFieldNumber = 7;

	private long CreateTime_;

	public const int HostUserIdFieldNumber = 8;

	private string HostUserId_ = "";

	public const int PlayerStateFieldNumber = 9;

	private static readonly MapField<string, bool>.Codec _map_PlayerState_codec = new MapField<string, bool>.Codec(FieldCodec.ForString(10u), FieldCodec.ForBool(16u), 74u);

	private readonly MapField<string, bool> PlayerState_ = new MapField<string, bool>();

	public const int DisconnectUserIdsFieldNumber = 10;

	private static readonly FieldCodec<string> _repeated_DisconnectUserIds_codec = FieldCodec.ForString(82u);

	private readonly RepeatedField<string> DisconnectUserIds_ = new RepeatedField<string>();

	[DebuggerNonUserCode]
	public static MessageParser<ProPVPLobbyRoomBaseInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PVPLobbyReflection.Descriptor.MessageTypes.get_Item(27);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProPVPLobbyRoomInitInfo InitInfo
	{
		get
		{
			return InitInfo_;
		}
		set
		{
			InitInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<string, ProPVPLobbyRoomPlayerBaseInfo> PlayerInfos => PlayerInfos_;

	[DebuggerNonUserCode]
	public int RoomId
	{
		get
		{
			return RoomId_;
		}
		set
		{
			RoomId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ulong RoomSession
	{
		get
		{
			return RoomSession_;
		}
		set
		{
			RoomSession_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ulong GameSessionId
	{
		get
		{
			return GameSessionId_;
		}
		set
		{
			GameSessionId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RoomState
	{
		get
		{
			return RoomState_;
		}
		set
		{
			RoomState_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long CreateTime
	{
		get
		{
			return CreateTime_;
		}
		set
		{
			CreateTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string HostUserId
	{
		get
		{
			return HostUserId_;
		}
		set
		{
			HostUserId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public MapField<string, bool> PlayerState => PlayerState_;

	[DebuggerNonUserCode]
	public RepeatedField<string> DisconnectUserIds => DisconnectUserIds_;

	[DebuggerNonUserCode]
	public ProPVPLobbyRoomBaseInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProPVPLobbyRoomBaseInfo(ProPVPLobbyRoomBaseInfo _1)
		: this()
	{
		InitInfo_ = ((_1.InitInfo_ != null) ? _1.InitInfo_.Clone() : null);
		PlayerInfos_ = _1.PlayerInfos_.Clone();
		RoomId_ = _1.RoomId_;
		RoomSession_ = _1.RoomSession_;
		GameSessionId_ = _1.GameSessionId_;
		RoomState_ = _1.RoomState_;
		CreateTime_ = _1.CreateTime_;
		HostUserId_ = _1.HostUserId_;
		PlayerState_ = _1.PlayerState_.Clone();
		DisconnectUserIds_ = _1.DisconnectUserIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPVPLobbyRoomBaseInfo Clone()
	{
		return new ProPVPLobbyRoomBaseInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProPVPLobbyRoomBaseInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPVPLobbyRoomBaseInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!object.Equals(InitInfo, _1.InitInfo))
		{
			return false;
		}
		if (!PlayerInfos.Equals(_1.PlayerInfos))
		{
			return false;
		}
		if (RoomId != _1.RoomId)
		{
			return false;
		}
		if (RoomSession != _1.RoomSession)
		{
			return false;
		}
		if (GameSessionId != _1.GameSessionId)
		{
			return false;
		}
		if (RoomState != _1.RoomState)
		{
			return false;
		}
		if (CreateTime != _1.CreateTime)
		{
			return false;
		}
		if (HostUserId != _1.HostUserId)
		{
			return false;
		}
		if (!PlayerState.Equals(_1.PlayerState))
		{
			return false;
		}
		if (!DisconnectUserIds_.Equals(_1.DisconnectUserIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (InitInfo_ != null)
		{
			num ^= InitInfo.GetHashCode();
		}
		num ^= PlayerInfos.GetHashCode();
		if (RoomId != 0)
		{
			num ^= RoomId.GetHashCode();
		}
		if (RoomSession != 0L)
		{
			num ^= RoomSession.GetHashCode();
		}
		if (GameSessionId != 0L)
		{
			num ^= GameSessionId.GetHashCode();
		}
		if (RoomState != 0)
		{
			num ^= RoomState.GetHashCode();
		}
		if (CreateTime != 0L)
		{
			num ^= CreateTime.GetHashCode();
		}
		if (HostUserId.Length != 0)
		{
			num ^= HostUserId.GetHashCode();
		}
		num ^= PlayerState.GetHashCode();
		num ^= DisconnectUserIds_.GetHashCode();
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (InitInfo_ != null)
		{
			_1.WriteRawTag(10);
			_1.WriteMessage(InitInfo);
		}
		PlayerInfos_.WriteTo(_1, _map_PlayerInfos_codec);
		if (RoomId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(RoomId);
		}
		if (RoomSession != 0L)
		{
			_1.WriteRawTag(32);
			_1.WriteUInt64(RoomSession);
		}
		if (GameSessionId != 0L)
		{
			_1.WriteRawTag(40);
			_1.WriteUInt64(GameSessionId);
		}
		if (RoomState != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(RoomState);
		}
		if (CreateTime != 0L)
		{
			_1.WriteRawTag(56);
			_1.WriteInt64(CreateTime);
		}
		if (HostUserId.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(HostUserId);
		}
		PlayerState_.WriteTo(_1, _map_PlayerState_codec);
		DisconnectUserIds_.WriteTo(_1, _repeated_DisconnectUserIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (InitInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(InitInfo);
		}
		num += PlayerInfos_.CalculateSize(_map_PlayerInfos_codec);
		if (RoomId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoomId);
		}
		if (RoomSession != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(RoomSession);
		}
		if (GameSessionId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(GameSessionId);
		}
		if (RoomState != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoomState);
		}
		if (CreateTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(CreateTime);
		}
		if (HostUserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HostUserId);
		}
		num += PlayerState_.CalculateSize(_map_PlayerState_codec);
		num += DisconnectUserIds_.CalculateSize(_repeated_DisconnectUserIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProPVPLobbyRoomBaseInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.InitInfo_ != null)
		{
			if (InitInfo_ == null)
			{
				InitInfo_ = new ProPVPLobbyRoomInitInfo();
			}
			InitInfo.MergeFrom(_1.InitInfo);
		}
		PlayerInfos_.Add(_1.PlayerInfos_);
		if (_1.RoomId != 0)
		{
			RoomId = _1.RoomId;
		}
		if (_1.RoomSession != 0L)
		{
			RoomSession = _1.RoomSession;
		}
		if (_1.GameSessionId != 0L)
		{
			GameSessionId = _1.GameSessionId;
		}
		if (_1.RoomState != 0)
		{
			RoomState = _1.RoomState;
		}
		if (_1.CreateTime != 0L)
		{
			CreateTime = _1.CreateTime;
		}
		if (_1.HostUserId.Length != 0)
		{
			HostUserId = _1.HostUserId;
		}
		PlayerState_.Add(_1.PlayerState_);
		DisconnectUserIds_.Add(_1.DisconnectUserIds_);
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				break;
			case 10u:
				if (InitInfo_ == null)
				{
					InitInfo_ = new ProPVPLobbyRoomInitInfo();
				}
				_1.ReadMessage(InitInfo_);
				break;
			case 18u:
				PlayerInfos_.AddEntriesFrom(_1, _map_PlayerInfos_codec);
				break;
			case 24u:
				RoomId = _1.ReadInt32();
				break;
			case 32u:
				RoomSession = _1.ReadUInt64();
				break;
			case 40u:
				GameSessionId = _1.ReadUInt64();
				break;
			case 48u:
				RoomState = _1.ReadInt32();
				break;
			case 56u:
				CreateTime = _1.ReadInt64();
				break;
			case 66u:
				HostUserId = _1.ReadString();
				break;
			case 74u:
				PlayerState_.AddEntriesFrom(_1, _map_PlayerState_codec);
				break;
			case 82u:
				DisconnectUserIds_.AddEntriesFrom(_1, _repeated_DisconnectUserIds_codec);
				break;
			}
		}
	}
}
