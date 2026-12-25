using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PVPLobbyRoomReadyReq : IMessage<PVPLobbyRoomReadyReq>, IMessage, IEquatable<PVPLobbyRoomReadyReq>, IDeepCloneable<PVPLobbyRoomReadyReq>
{
	private static readonly MessageParser<PVPLobbyRoomReadyReq> _parser = new MessageParser<PVPLobbyRoomReadyReq>(() => new PVPLobbyRoomReadyReq());

	private UnknownFieldSet _unknownFields;

	public const int RoomIdFieldNumber = 4;

	private int RoomId_;

	public const int IsReadyFieldNumber = 5;

	private bool IsReady_;

	[DebuggerNonUserCode]
	public static MessageParser<PVPLobbyRoomReadyReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PVPLobbyReflection.Descriptor.MessageTypes.get_Item(12);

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
	public bool IsReady
	{
		get
		{
			return IsReady_;
		}
		set
		{
			IsReady_ = value;
		}
	}

	[DebuggerNonUserCode]
	public PVPLobbyRoomReadyReq()
	{
	}

	[DebuggerNonUserCode]
	public PVPLobbyRoomReadyReq(PVPLobbyRoomReadyReq p1)
		: this()
	{
		RoomId_ = p1.RoomId_;
		IsReady_ = p1.IsReady_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PVPLobbyRoomReadyReq Clone()
	{
		return new PVPLobbyRoomReadyReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as PVPLobbyRoomReadyReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(PVPLobbyRoomReadyReq p1)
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
		if (IsReady != p1.IsReady)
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
		if (IsReady)
		{
			num ^= IsReady.GetHashCode();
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
		if (IsReady)
		{
			p1.WriteRawTag(40);
			p1.WriteBool(IsReady);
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
		if (IsReady)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PVPLobbyRoomReadyReq p1)
	{
		if (p1 != null)
		{
			if (p1.RoomId != 0)
			{
				RoomId = p1.RoomId;
			}
			if (p1.IsReady)
			{
				IsReady = p1.IsReady;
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
			case 40u:
				IsReady = p1.ReadBool();
				break;
			}
		}
	}
}
