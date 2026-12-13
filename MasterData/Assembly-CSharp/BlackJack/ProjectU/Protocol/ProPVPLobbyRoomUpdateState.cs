using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProPVPLobbyRoomUpdateState : IMessage<ProPVPLobbyRoomUpdateState>, IMessage, IEquatable<ProPVPLobbyRoomUpdateState>, IDeepCloneable<ProPVPLobbyRoomUpdateState>
{
	private static readonly MessageParser<ProPVPLobbyRoomUpdateState> _parser = new MessageParser<ProPVPLobbyRoomUpdateState>(() => new ProPVPLobbyRoomUpdateState());

	private UnknownFieldSet _unknownFields;

	public const int RoomIdFieldNumber = 1;

	private int RoomId_;

	public const int RoomSessionFieldNumber = 2;

	private ulong RoomSession_;

	public const int RoomStateFieldNumber = 3;

	private int RoomState_;

	public const int HostUserIdFieldNumber = 4;

	private string HostUserId_ = "";

	public const int RoomClosedFieldNumber = 5;

	private bool RoomClosed_;

	public const int PlayerStateFieldNumber = 6;

	private static readonly MapField<string, bool>.Codec _map_PlayerState_codec = new MapField<string, bool>.Codec(FieldCodec.ForString(10u), FieldCodec.ForBool(16u), 50u);

	private readonly MapField<string, bool> PlayerState_ = new MapField<string, bool>();

	public const int InitInfoFieldNumber = 7;

	private ProPVPLobbyRoomInitInfo InitInfo_;

	public const int RemoveUserIdFieldNumber = 8;

	private string RemoveUserId_ = "";

	public const int AddUserInfoFieldNumber = 9;

	private ProPVPLobbyRoomPlayerBaseInfo AddUserInfo_;

	public const int DisconnectUserIdsFieldNumber = 10;

	private static readonly FieldCodec<string> _repeated_DisconnectUserIds_codec = FieldCodec.ForString(82u);

	private readonly RepeatedField<string> DisconnectUserIds_ = new RepeatedField<string>();

	public const int GameSessionIdFieldNumber = 11;

	private ulong GameSessionId_;

	[DebuggerNonUserCode]
	public static MessageParser<ProPVPLobbyRoomUpdateState> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PVPLobbyReflection.Descriptor.MessageTypes.get_Item(30);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public bool RoomClosed
	{
		get
		{
			return RoomClosed_;
		}
		set
		{
			RoomClosed_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<string, bool> PlayerState => PlayerState_;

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
	public string RemoveUserId
	{
		get
		{
			return RemoveUserId_;
		}
		set
		{
			RemoveUserId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ProPVPLobbyRoomPlayerBaseInfo AddUserInfo
	{
		get
		{
			return AddUserInfo_;
		}
		set
		{
			AddUserInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<string> DisconnectUserIds => DisconnectUserIds_;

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
	public ProPVPLobbyRoomUpdateState()
	{
	}

	[DebuggerNonUserCode]
	public ProPVPLobbyRoomUpdateState(ProPVPLobbyRoomUpdateState _1)
		: this()
	{
		RoomId_ = _1.RoomId_;
		RoomSession_ = _1.RoomSession_;
		RoomState_ = _1.RoomState_;
		HostUserId_ = _1.HostUserId_;
		RoomClosed_ = _1.RoomClosed_;
		PlayerState_ = _1.PlayerState_.Clone();
		InitInfo_ = ((_1.InitInfo_ != null) ? _1.InitInfo_.Clone() : null);
		RemoveUserId_ = _1.RemoveUserId_;
		AddUserInfo_ = ((_1.AddUserInfo_ != null) ? _1.AddUserInfo_.Clone() : null);
		DisconnectUserIds_ = _1.DisconnectUserIds_.Clone();
		GameSessionId_ = _1.GameSessionId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPVPLobbyRoomUpdateState Clone()
	{
		return new ProPVPLobbyRoomUpdateState(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProPVPLobbyRoomUpdateState);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPVPLobbyRoomUpdateState _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (RoomId != _1.RoomId)
		{
			return false;
		}
		if (RoomSession != _1.RoomSession)
		{
			return false;
		}
		if (RoomState != _1.RoomState)
		{
			return false;
		}
		if (HostUserId != _1.HostUserId)
		{
			return false;
		}
		if (RoomClosed != _1.RoomClosed)
		{
			return false;
		}
		if (!PlayerState.Equals(_1.PlayerState))
		{
			return false;
		}
		if (!object.Equals(InitInfo, _1.InitInfo))
		{
			return false;
		}
		if (RemoveUserId != _1.RemoveUserId)
		{
			return false;
		}
		if (!object.Equals(AddUserInfo, _1.AddUserInfo))
		{
			return false;
		}
		if (!DisconnectUserIds_.Equals(_1.DisconnectUserIds_))
		{
			return false;
		}
		if (GameSessionId != _1.GameSessionId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (RoomId != 0)
		{
			num ^= RoomId.GetHashCode();
		}
		if (RoomSession != 0L)
		{
			num ^= RoomSession.GetHashCode();
		}
		if (RoomState != 0)
		{
			num ^= RoomState.GetHashCode();
		}
		if (HostUserId.Length != 0)
		{
			num ^= HostUserId.GetHashCode();
		}
		if (RoomClosed)
		{
			num ^= RoomClosed.GetHashCode();
		}
		num ^= PlayerState.GetHashCode();
		if (InitInfo_ != null)
		{
			num ^= InitInfo.GetHashCode();
		}
		if (RemoveUserId.Length != 0)
		{
			num ^= RemoveUserId.GetHashCode();
		}
		if (AddUserInfo_ != null)
		{
			num ^= AddUserInfo.GetHashCode();
		}
		num ^= DisconnectUserIds_.GetHashCode();
		if (GameSessionId != 0L)
		{
			num ^= GameSessionId.GetHashCode();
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (RoomId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(RoomId);
		}
		if (RoomSession != 0L)
		{
			_1.WriteRawTag(16);
			_1.WriteUInt64(RoomSession);
		}
		if (RoomState != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(RoomState);
		}
		if (HostUserId.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(HostUserId);
		}
		if (RoomClosed)
		{
			_1.WriteRawTag(40);
			_1.WriteBool(RoomClosed);
		}
		PlayerState_.WriteTo(_1, _map_PlayerState_codec);
		if (InitInfo_ != null)
		{
			_1.WriteRawTag(58);
			_1.WriteMessage(InitInfo);
		}
		if (RemoveUserId.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(RemoveUserId);
		}
		if (AddUserInfo_ != null)
		{
			_1.WriteRawTag(74);
			_1.WriteMessage(AddUserInfo);
		}
		DisconnectUserIds_.WriteTo(_1, _repeated_DisconnectUserIds_codec);
		if (GameSessionId != 0L)
		{
			_1.WriteRawTag(88);
			_1.WriteUInt64(GameSessionId);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (RoomId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoomId);
		}
		if (RoomSession != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(RoomSession);
		}
		if (RoomState != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoomState);
		}
		if (HostUserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HostUserId);
		}
		if (RoomClosed)
		{
			num += 2;
		}
		num += PlayerState_.CalculateSize(_map_PlayerState_codec);
		if (InitInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(InitInfo);
		}
		if (RemoveUserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(RemoveUserId);
		}
		if (AddUserInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(AddUserInfo);
		}
		num += DisconnectUserIds_.CalculateSize(_repeated_DisconnectUserIds_codec);
		if (GameSessionId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(GameSessionId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProPVPLobbyRoomUpdateState _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.RoomId != 0)
		{
			RoomId = _1.RoomId;
		}
		if (_1.RoomSession != 0L)
		{
			RoomSession = _1.RoomSession;
		}
		if (_1.RoomState != 0)
		{
			RoomState = _1.RoomState;
		}
		if (_1.HostUserId.Length != 0)
		{
			HostUserId = _1.HostUserId;
		}
		if (_1.RoomClosed)
		{
			RoomClosed = _1.RoomClosed;
		}
		PlayerState_.Add(_1.PlayerState_);
		if (_1.InitInfo_ != null)
		{
			if (InitInfo_ == null)
			{
				InitInfo_ = new ProPVPLobbyRoomInitInfo();
			}
			InitInfo.MergeFrom(_1.InitInfo);
		}
		if (_1.RemoveUserId.Length != 0)
		{
			RemoveUserId = _1.RemoveUserId;
		}
		if (_1.AddUserInfo_ != null)
		{
			if (AddUserInfo_ == null)
			{
				AddUserInfo_ = new ProPVPLobbyRoomPlayerBaseInfo();
			}
			AddUserInfo.MergeFrom(_1.AddUserInfo);
		}
		DisconnectUserIds_.Add(_1.DisconnectUserIds_);
		if (_1.GameSessionId != 0L)
		{
			GameSessionId = _1.GameSessionId;
		}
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
			case 8u:
				RoomId = _1.ReadInt32();
				break;
			case 16u:
				RoomSession = _1.ReadUInt64();
				break;
			case 24u:
				RoomState = _1.ReadInt32();
				break;
			case 34u:
				HostUserId = _1.ReadString();
				break;
			case 40u:
				RoomClosed = _1.ReadBool();
				break;
			case 50u:
				PlayerState_.AddEntriesFrom(_1, _map_PlayerState_codec);
				break;
			case 58u:
				if (InitInfo_ == null)
				{
					InitInfo_ = new ProPVPLobbyRoomInitInfo();
				}
				_1.ReadMessage(InitInfo_);
				break;
			case 66u:
				RemoveUserId = _1.ReadString();
				break;
			case 74u:
				if (AddUserInfo_ == null)
				{
					AddUserInfo_ = new ProPVPLobbyRoomPlayerBaseInfo();
				}
				_1.ReadMessage(AddUserInfo_);
				break;
			case 82u:
				DisconnectUserIds_.AddEntriesFrom(_1, _repeated_DisconnectUserIds_codec);
				break;
			case 88u:
				GameSessionId = _1.ReadUInt64();
				break;
			}
		}
	}
}
