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
	public PVPLobbyRoomJoinAck(PVPLobbyRoomJoinAck _1)
		: this()
	{
		Result_ = _1.Result_;
		RoomId_ = _1.RoomId_;
		RoomInfo_ = ((_1.RoomInfo_ != null) ? _1.RoomInfo_.Clone() : null);
		BattleMode_ = _1.BattleMode_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PVPLobbyRoomJoinAck Clone()
	{
		return new PVPLobbyRoomJoinAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as PVPLobbyRoomJoinAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(PVPLobbyRoomJoinAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
		}
		if (RoomId != _1.RoomId)
		{
			return false;
		}
		if (!object.Equals(RoomInfo, _1.RoomInfo))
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (RoomId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(RoomId);
		}
		if (RoomInfo_ != null)
		{
			_1.WriteRawTag(42);
			_1.WriteMessage(RoomInfo);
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
	public void MergeFrom(PVPLobbyRoomJoinAck _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Result != 0)
		{
			Result = _1.Result;
		}
		if (_1.RoomId != 0)
		{
			RoomId = _1.RoomId;
		}
		if (_1.RoomInfo_ != null)
		{
			if (RoomInfo_ == null)
			{
				RoomInfo_ = new ProPVPLobbyRoomBaseInfo();
			}
			RoomInfo.MergeFrom(_1.RoomInfo);
		}
		if (_1.BattleMode != 0)
		{
			BattleMode = _1.BattleMode;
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
				Result = _1.ReadInt32();
				break;
			case 32u:
				RoomId = _1.ReadInt32();
				break;
			case 42u:
				if (RoomInfo_ == null)
				{
					RoomInfo_ = new ProPVPLobbyRoomBaseInfo();
				}
				_1.ReadMessage(RoomInfo_);
				break;
			case 48u:
				BattleMode = _1.ReadInt32();
				break;
			}
		}
	}
}
