using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PVPLobbyRoomJoinAck : IMessage<PVPLobbyRoomJoinAck>, IMessage, IEquatable<PVPLobbyRoomJoinAck>, IDeepCloneable<PVPLobbyRoomJoinAck>
{
	private static readonly MessageParser<PVPLobbyRoomJoinAck> _parser = new MessageParser<PVPLobbyRoomJoinAck>(() => new PVPLobbyRoomJoinAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int RoomIdFieldNumber = 4;

	private int RoomId_;

	public const int RoomInfoFieldNumber = 5;

	private ProPVPLobbyRoomBaseInfo RoomInfo_;

	public const int BattleModeFieldNumber = 6;

	private int BattleMode_;

	[DebuggerNonUserCode]
	public static MessageParser<PVPLobbyRoomJoinAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PVPLobbyReflection.Descriptor.MessageTypes.get_Item(7);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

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
	public ProPVPLobbyRoomBaseInfo RoomInfo
	{
		get
		{
			return RoomInfo_;
		}
		set
		{
			RoomInfo_ = value;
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
	public PVPLobbyRoomJoinAck()
	{
	}

	[DebuggerNonUserCode]
	public PVPLobbyRoomJoinAck(PVPLobbyRoomJoinAck p1)
		: this()
	{
		Result_ = p1.Result_;
		RoomId_ = p1.RoomId_;
		RoomInfo_ = ((p1.RoomInfo_ != null) ? p1.RoomInfo_.Clone() : null);
		BattleMode_ = p1.BattleMode_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PVPLobbyRoomJoinAck Clone()
	{
		return new PVPLobbyRoomJoinAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as PVPLobbyRoomJoinAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(PVPLobbyRoomJoinAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (RoomId != p1.RoomId)
		{
			return false;
		}
		if (!object.Equals(RoomInfo, p1.RoomInfo))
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
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (RoomId != 0)
		{
			num ^= RoomId.GetHashCode();
		}
		if (RoomInfo_ != null)
		{
			num ^= RoomInfo.GetHashCode();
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
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (RoomId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(RoomId);
		}
		if (RoomInfo_ != null)
		{
			p1.WriteRawTag(42);
			p1.WriteMessage(RoomInfo);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (RoomId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoomId);
		}
		if (RoomInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(RoomInfo);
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
	public void MergeFrom(PVPLobbyRoomJoinAck p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Result != 0)
		{
			Result = p1.Result;
		}
		if (p1.RoomId != 0)
		{
			RoomId = p1.RoomId;
		}
		if (p1.RoomInfo_ != null)
		{
			if (RoomInfo_ == null)
			{
				RoomInfo_ = new ProPVPLobbyRoomBaseInfo();
			}
			RoomInfo.MergeFrom(p1.RoomInfo);
		}
		if (p1.BattleMode != 0)
		{
			BattleMode = p1.BattleMode;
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
				Result = p1.ReadInt32();
				break;
			case 32u:
				RoomId = p1.ReadInt32();
				break;
			case 42u:
				if (RoomInfo_ == null)
				{
					RoomInfo_ = new ProPVPLobbyRoomBaseInfo();
				}
				p1.ReadMessage(RoomInfo_);
				break;
			case 48u:
				BattleMode = p1.ReadInt32();
				break;
			}
		}
	}
}
