using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PVPLobbyRoomModifyReq : IMessage<PVPLobbyRoomModifyReq>, IMessage, IEquatable<PVPLobbyRoomModifyReq>, IDeepCloneable<PVPLobbyRoomModifyReq>
{
	private static readonly MessageParser<PVPLobbyRoomModifyReq> _parser = new MessageParser<PVPLobbyRoomModifyReq>(() => new PVPLobbyRoomModifyReq());

	private UnknownFieldSet _unknownFields;

	public const int RoomIdFieldNumber = 4;

	private int RoomId_;

	public const int InitInfoFieldNumber = 5;

	private ProPVPLobbyRoomInitInfo InitInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<PVPLobbyRoomModifyReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PVPLobbyReflection.Descriptor.MessageTypes.get_Item(2);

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
	public PVPLobbyRoomModifyReq()
	{
	}

	[DebuggerNonUserCode]
	public PVPLobbyRoomModifyReq(PVPLobbyRoomModifyReq _1)
		: this()
	{
		RoomId_ = _1.RoomId_;
		InitInfo_ = ((_1.InitInfo_ != null) ? _1.InitInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PVPLobbyRoomModifyReq Clone()
	{
		return new PVPLobbyRoomModifyReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as PVPLobbyRoomModifyReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(PVPLobbyRoomModifyReq _1)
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
		if (!object.Equals(InitInfo, _1.InitInfo))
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
		if (InitInfo_ != null)
		{
			num ^= InitInfo.GetHashCode();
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
		if (InitInfo_ != null)
		{
			_1.WriteRawTag(42);
			_1.WriteMessage(InitInfo);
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
		if (InitInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(InitInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PVPLobbyRoomModifyReq _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.RoomId != 0)
		{
			RoomId = _1.RoomId;
		}
		if (_1.InitInfo_ != null)
		{
			if (InitInfo_ == null)
			{
				InitInfo_ = new ProPVPLobbyRoomInitInfo();
			}
			InitInfo.MergeFrom(_1.InitInfo);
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
			case 32u:
				RoomId = _1.ReadInt32();
				break;
			case 42u:
				if (InitInfo_ == null)
				{
					InitInfo_ = new ProPVPLobbyRoomInitInfo();
				}
				_1.ReadMessage(InitInfo_);
				break;
			}
		}
	}
}
