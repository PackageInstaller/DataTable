using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PVPLobbyRoomJoinReq : IMessage<PVPLobbyRoomJoinReq>, IMessage, IEquatable<PVPLobbyRoomJoinReq>, IDeepCloneable<PVPLobbyRoomJoinReq>
{
	private static readonly MessageParser<PVPLobbyRoomJoinReq> _parser = new MessageParser<PVPLobbyRoomJoinReq>(() => new PVPLobbyRoomJoinReq());

	private UnknownFieldSet _unknownFields;

	public const int RoomIdFieldNumber = 4;

	private int RoomId_;

	public const int RoomPwdFieldNumber = 5;

	private string RoomPwd_ = "";

	public const int BattleModeFieldNumber = 6;

	private int BattleMode_;

	[DebuggerNonUserCode]
	public static MessageParser<PVPLobbyRoomJoinReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PVPLobbyReflection.Descriptor.MessageTypes.get_Item(6);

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
	public string RoomPwd
	{
		get
		{
			return RoomPwd_;
		}
		set
		{
			RoomPwd_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int BattleMode
	{
		get
		{
			return BattleMode_;
		}
		set
		{
			BattleMode_ = value;
		}
	}

	[DebuggerNonUserCode]
	public PVPLobbyRoomJoinReq()
	{
	}

	[DebuggerNonUserCode]
	public PVPLobbyRoomJoinReq(PVPLobbyRoomJoinReq _1)
		: this()
	{
		RoomId_ = _1.RoomId_;
		RoomPwd_ = _1.RoomPwd_;
		BattleMode_ = _1.BattleMode_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PVPLobbyRoomJoinReq Clone()
	{
		return new PVPLobbyRoomJoinReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as PVPLobbyRoomJoinReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(PVPLobbyRoomJoinReq _1)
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
		if (RoomPwd != _1.RoomPwd)
		{
			return false;
		}
		if (BattleMode != _1.BattleMode)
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
		if (RoomPwd.Length != 0)
		{
			num ^= RoomPwd.GetHashCode();
		}
		if (BattleMode != 0)
		{
			num ^= BattleMode.GetHashCode();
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
			_1.WriteRawTag(32);
			_1.WriteInt32(RoomId);
		}
		if (RoomPwd.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(RoomPwd);
		}
		if (BattleMode != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(BattleMode);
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
		if (RoomPwd.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(RoomPwd);
		}
		if (BattleMode != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleMode);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PVPLobbyRoomJoinReq _1)
	{
		if (_1 != null)
		{
			if (_1.RoomId != 0)
			{
				RoomId = _1.RoomId;
			}
			if (_1.RoomPwd.Length != 0)
			{
				RoomPwd = _1.RoomPwd;
			}
			if (_1.BattleMode != 0)
			{
				BattleMode = _1.BattleMode;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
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
			case 32u:
				RoomId = _1.ReadInt32();
				break;
			case 42u:
				RoomPwd = _1.ReadString();
				break;
			case 48u:
				BattleMode = _1.ReadInt32();
				break;
			}
		}
	}
}
