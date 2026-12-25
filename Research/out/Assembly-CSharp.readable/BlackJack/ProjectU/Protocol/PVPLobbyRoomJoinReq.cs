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
	public PVPLobbyRoomJoinReq(PVPLobbyRoomJoinReq p1)
		: this()
	{
		RoomId_ = p1.RoomId_;
		RoomPwd_ = p1.RoomPwd_;
		BattleMode_ = p1.BattleMode_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PVPLobbyRoomJoinReq Clone()
	{
		return new PVPLobbyRoomJoinReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as PVPLobbyRoomJoinReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(PVPLobbyRoomJoinReq p1)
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
		if (RoomPwd != p1.RoomPwd)
		{
			return false;
		}
		if (BattleMode != p1.BattleMode)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (RoomId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(RoomId);
		}
		if (RoomPwd.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(RoomPwd);
		}
		if (BattleMode != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(BattleMode);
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
	public void MergeFrom(PVPLobbyRoomJoinReq p1)
	{
		if (p1 != null)
		{
			if (p1.RoomId != 0)
			{
				RoomId = p1.RoomId;
			}
			if (p1.RoomPwd.Length != 0)
			{
				RoomPwd = p1.RoomPwd;
			}
			if (p1.BattleMode != 0)
			{
				BattleMode = p1.BattleMode;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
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
			case 32u:
				RoomId = p1.ReadInt32();
				break;
			case 42u:
				RoomPwd = p1.ReadString();
				break;
			case 48u:
				BattleMode = p1.ReadInt32();
				break;
			}
		}
	}
}
