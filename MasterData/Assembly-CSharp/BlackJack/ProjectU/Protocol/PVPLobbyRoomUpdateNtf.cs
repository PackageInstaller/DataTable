using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PVPLobbyRoomUpdateNtf : IMessage<PVPLobbyRoomUpdateNtf>, IMessage, IEquatable<PVPLobbyRoomUpdateNtf>, IDeepCloneable<PVPLobbyRoomUpdateNtf>
{
	private static readonly MessageParser<PVPLobbyRoomUpdateNtf> _parser = new MessageParser<PVPLobbyRoomUpdateNtf>(() => new PVPLobbyRoomUpdateNtf());

	private UnknownFieldSet _unknownFields;

	public const int RoomUpdateFieldNumber = 1;

	private ProPVPLobbyRoomUpdateState RoomUpdate_;

	[DebuggerNonUserCode]
	public static MessageParser<PVPLobbyRoomUpdateNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PVPLobbyReflection.Descriptor.MessageTypes.get_Item(18);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProPVPLobbyRoomUpdateState RoomUpdate
	{
		get
		{
			return RoomUpdate_;
		}
		set
		{
			RoomUpdate_ = value;
		}
	}

	[DebuggerNonUserCode]
	public PVPLobbyRoomUpdateNtf()
	{
	}

	[DebuggerNonUserCode]
	public PVPLobbyRoomUpdateNtf(PVPLobbyRoomUpdateNtf _1)
		: this()
	{
		RoomUpdate_ = ((_1.RoomUpdate_ != null) ? _1.RoomUpdate_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PVPLobbyRoomUpdateNtf Clone()
	{
		return new PVPLobbyRoomUpdateNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as PVPLobbyRoomUpdateNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(PVPLobbyRoomUpdateNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!object.Equals(RoomUpdate, _1.RoomUpdate))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (RoomUpdate_ != null)
		{
			num ^= RoomUpdate.GetHashCode();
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
		if (RoomUpdate_ != null)
		{
			_1.WriteRawTag(10);
			_1.WriteMessage(RoomUpdate);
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
		if (RoomUpdate_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(RoomUpdate);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PVPLobbyRoomUpdateNtf _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.RoomUpdate_ != null)
		{
			if (RoomUpdate_ == null)
			{
				RoomUpdate_ = new ProPVPLobbyRoomUpdateState();
			}
			RoomUpdate.MergeFrom(_1.RoomUpdate);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				continue;
			}
			if (RoomUpdate_ == null)
			{
				RoomUpdate_ = new ProPVPLobbyRoomUpdateState();
			}
			_1.ReadMessage(RoomUpdate_);
		}
	}
}
