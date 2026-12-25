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
	public ProPVPLobbyRoomUpdateState(ProPVPLobbyRoomUpdateState p1)
		: this()
	{
		RoomId_ = p1.RoomId_;
		RoomSession_ = p1.RoomSession_;
		RoomState_ = p1.RoomState_;
		HostUserId_ = p1.HostUserId_;
		RoomClosed_ = p1.RoomClosed_;
		PlayerState_ = p1.PlayerState_.Clone();
		InitInfo_ = ((p1.InitInfo_ != null) ? p1.InitInfo_.Clone() : null);
		RemoveUserId_ = p1.RemoveUserId_;
		AddUserInfo_ = ((p1.AddUserInfo_ != null) ? p1.AddUserInfo_.Clone() : null);
		DisconnectUserIds_ = p1.DisconnectUserIds_.Clone();
		GameSessionId_ = p1.GameSessionId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPVPLobbyRoomUpdateState Clone()
	{
		return new ProPVPLobbyRoomUpdateState(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProPVPLobbyRoomUpdateState);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPVPLobbyRoomUpdateState p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (RoomId != p1.RoomId)
		{
			return false;
		}
		if (RoomSession != p1.RoomSession)
		{
			return false;
		}
		if (RoomState != p1.RoomState)
		{
			return false;
		}
		if (HostUserId != p1.HostUserId)
		{
			return false;
		}
		if (RoomClosed != p1.RoomClosed)
		{
			return false;
		}
		if (!PlayerState.Equals(p1.PlayerState))
		{
			return false;
		}
		if (!object.Equals(InitInfo, p1.InitInfo))
		{
			return false;
		}
		if (RemoveUserId != p1.RemoveUserId)
		{
			return false;
		}
		if (!object.Equals(AddUserInfo, p1.AddUserInfo))
		{
			return false;
		}
		if (!DisconnectUserIds_.Equals(p1.DisconnectUserIds_))
		{
			return false;
		}
		if (GameSessionId != p1.GameSessionId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (RoomId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(RoomId);
		}
		if (RoomSession != 0L)
		{
			p1.WriteRawTag(16);
			p1.WriteUInt64(RoomSession);
		}
		if (RoomState != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(RoomState);
		}
		if (HostUserId.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(HostUserId);
		}
		if (RoomClosed)
		{
			p1.WriteRawTag(40);
			p1.WriteBool(RoomClosed);
		}
		PlayerState_.WriteTo(p1, _map_PlayerState_codec);
		if (InitInfo_ != null)
		{
			p1.WriteRawTag(58);
			p1.WriteMessage(InitInfo);
		}
		if (RemoveUserId.Length != 0)
		{
			p1.WriteRawTag(66);
			p1.WriteString(RemoveUserId);
		}
		if (AddUserInfo_ != null)
		{
			p1.WriteRawTag(74);
			p1.WriteMessage(AddUserInfo);
		}
		DisconnectUserIds_.WriteTo(p1, _repeated_DisconnectUserIds_codec);
		if (GameSessionId != 0L)
		{
			p1.WriteRawTag(88);
			p1.WriteUInt64(GameSessionId);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(ProPVPLobbyRoomUpdateState p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.RoomId != 0)
		{
			RoomId = p1.RoomId;
		}
		if (p1.RoomSession != 0L)
		{
			RoomSession = p1.RoomSession;
		}
		if (p1.RoomState != 0)
		{
			RoomState = p1.RoomState;
		}
		if (p1.HostUserId.Length != 0)
		{
			HostUserId = p1.HostUserId;
		}
		if (p1.RoomClosed)
		{
			RoomClosed = p1.RoomClosed;
		}
		PlayerState_.Add(p1.PlayerState_);
		if (p1.InitInfo_ != null)
		{
			if (InitInfo_ == null)
			{
				InitInfo_ = new ProPVPLobbyRoomInitInfo();
			}
			InitInfo.MergeFrom(p1.InitInfo);
		}
		if (p1.RemoveUserId.Length != 0)
		{
			RemoveUserId = p1.RemoveUserId;
		}
		if (p1.AddUserInfo_ != null)
		{
			if (AddUserInfo_ == null)
			{
				AddUserInfo_ = new ProPVPLobbyRoomPlayerBaseInfo();
			}
			AddUserInfo.MergeFrom(p1.AddUserInfo);
		}
		DisconnectUserIds_.Add(p1.DisconnectUserIds_);
		if (p1.GameSessionId != 0L)
		{
			GameSessionId = p1.GameSessionId;
		}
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
			case 8u:
				RoomId = p1.ReadInt32();
				break;
			case 16u:
				RoomSession = p1.ReadUInt64();
				break;
			case 24u:
				RoomState = p1.ReadInt32();
				break;
			case 34u:
				HostUserId = p1.ReadString();
				break;
			case 40u:
				RoomClosed = p1.ReadBool();
				break;
			case 50u:
				PlayerState_.AddEntriesFrom(p1, _map_PlayerState_codec);
				break;
			case 58u:
				if (InitInfo_ == null)
				{
					InitInfo_ = new ProPVPLobbyRoomInitInfo();
				}
				p1.ReadMessage(InitInfo_);
				break;
			case 66u:
				RemoveUserId = p1.ReadString();
				break;
			case 74u:
				if (AddUserInfo_ == null)
				{
					AddUserInfo_ = new ProPVPLobbyRoomPlayerBaseInfo();
				}
				p1.ReadMessage(AddUserInfo_);
				break;
			case 82u:
				DisconnectUserIds_.AddEntriesFrom(p1, _repeated_DisconnectUserIds_codec);
				break;
			case 88u:
				GameSessionId = p1.ReadUInt64();
				break;
			}
		}
	}
}
