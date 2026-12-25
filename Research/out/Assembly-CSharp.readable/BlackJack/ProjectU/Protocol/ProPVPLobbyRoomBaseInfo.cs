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
	public ProPVPLobbyRoomBaseInfo(ProPVPLobbyRoomBaseInfo p1)
		: this()
	{
		InitInfo_ = ((p1.InitInfo_ != null) ? p1.InitInfo_.Clone() : null);
		PlayerInfos_ = p1.PlayerInfos_.Clone();
		RoomId_ = p1.RoomId_;
		RoomSession_ = p1.RoomSession_;
		GameSessionId_ = p1.GameSessionId_;
		RoomState_ = p1.RoomState_;
		CreateTime_ = p1.CreateTime_;
		HostUserId_ = p1.HostUserId_;
		PlayerState_ = p1.PlayerState_.Clone();
		DisconnectUserIds_ = p1.DisconnectUserIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPVPLobbyRoomBaseInfo Clone()
	{
		return new ProPVPLobbyRoomBaseInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProPVPLobbyRoomBaseInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPVPLobbyRoomBaseInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!object.Equals(InitInfo, p1.InitInfo))
		{
			return false;
		}
		if (!PlayerInfos.Equals(p1.PlayerInfos))
		{
			return false;
		}
		if (RoomId != p1.RoomId)
		{
			return false;
		}
		if (RoomSession != p1.RoomSession)
		{
			return false;
		}
		if (GameSessionId != p1.GameSessionId)
		{
			return false;
		}
		if (RoomState != p1.RoomState)
		{
			return false;
		}
		if (CreateTime != p1.CreateTime)
		{
			return false;
		}
		if (HostUserId != p1.HostUserId)
		{
			return false;
		}
		if (!PlayerState.Equals(p1.PlayerState))
		{
			return false;
		}
		if (!DisconnectUserIds_.Equals(p1.DisconnectUserIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (InitInfo_ != null)
		{
			p1.WriteRawTag(10);
			p1.WriteMessage(InitInfo);
		}
		PlayerInfos_.WriteTo(p1, _map_PlayerInfos_codec);
		if (RoomId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(RoomId);
		}
		if (RoomSession != 0L)
		{
			p1.WriteRawTag(32);
			p1.WriteUInt64(RoomSession);
		}
		if (GameSessionId != 0L)
		{
			p1.WriteRawTag(40);
			p1.WriteUInt64(GameSessionId);
		}
		if (RoomState != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(RoomState);
		}
		if (CreateTime != 0L)
		{
			p1.WriteRawTag(56);
			p1.WriteInt64(CreateTime);
		}
		if (HostUserId.Length != 0)
		{
			p1.WriteRawTag(66);
			p1.WriteString(HostUserId);
		}
		PlayerState_.WriteTo(p1, _map_PlayerState_codec);
		DisconnectUserIds_.WriteTo(p1, _repeated_DisconnectUserIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(ProPVPLobbyRoomBaseInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.InitInfo_ != null)
		{
			if (InitInfo_ == null)
			{
				InitInfo_ = new ProPVPLobbyRoomInitInfo();
			}
			InitInfo.MergeFrom(p1.InitInfo);
		}
		PlayerInfos_.Add(p1.PlayerInfos_);
		if (p1.RoomId != 0)
		{
			RoomId = p1.RoomId;
		}
		if (p1.RoomSession != 0L)
		{
			RoomSession = p1.RoomSession;
		}
		if (p1.GameSessionId != 0L)
		{
			GameSessionId = p1.GameSessionId;
		}
		if (p1.RoomState != 0)
		{
			RoomState = p1.RoomState;
		}
		if (p1.CreateTime != 0L)
		{
			CreateTime = p1.CreateTime;
		}
		if (p1.HostUserId.Length != 0)
		{
			HostUserId = p1.HostUserId;
		}
		PlayerState_.Add(p1.PlayerState_);
		DisconnectUserIds_.Add(p1.DisconnectUserIds_);
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				break;
			case 10u:
				if (InitInfo_ == null)
				{
					InitInfo_ = new ProPVPLobbyRoomInitInfo();
				}
				p1.ReadMessage(InitInfo_);
				break;
			case 18u:
				PlayerInfos_.AddEntriesFrom(p1, _map_PlayerInfos_codec);
				break;
			case 24u:
				RoomId = p1.ReadInt32();
				break;
			case 32u:
				RoomSession = p1.ReadUInt64();
				break;
			case 40u:
				GameSessionId = p1.ReadUInt64();
				break;
			case 48u:
				RoomState = p1.ReadInt32();
				break;
			case 56u:
				CreateTime = p1.ReadInt64();
				break;
			case 66u:
				HostUserId = p1.ReadString();
				break;
			case 74u:
				PlayerState_.AddEntriesFrom(p1, _map_PlayerState_codec);
				break;
			case 82u:
				DisconnectUserIds_.AddEntriesFrom(p1, _repeated_DisconnectUserIds_codec);
				break;
			}
		}
	}
}
