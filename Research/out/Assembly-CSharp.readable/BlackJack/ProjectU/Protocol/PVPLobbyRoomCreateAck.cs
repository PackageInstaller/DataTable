using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PVPLobbyRoomCreateAck : IMessage<PVPLobbyRoomCreateAck>, IMessage, IEquatable<PVPLobbyRoomCreateAck>, IDeepCloneable<PVPLobbyRoomCreateAck>
{
	private static readonly MessageParser<PVPLobbyRoomCreateAck> _parser = new MessageParser<PVPLobbyRoomCreateAck>(() => new PVPLobbyRoomCreateAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int RoomInfoFieldNumber = 4;

	private ProPVPLobbyRoomBaseInfo RoomInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<PVPLobbyRoomCreateAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PVPLobbyReflection.Descriptor.MessageTypes.get_Item(1);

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
	public PVPLobbyRoomCreateAck()
	{
	}

	[DebuggerNonUserCode]
	public PVPLobbyRoomCreateAck(PVPLobbyRoomCreateAck p1)
		: this()
	{
		Result_ = p1.Result_;
		RoomInfo_ = ((p1.RoomInfo_ != null) ? p1.RoomInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PVPLobbyRoomCreateAck Clone()
	{
		return new PVPLobbyRoomCreateAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as PVPLobbyRoomCreateAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(PVPLobbyRoomCreateAck p1)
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
		if (!object.Equals(RoomInfo, p1.RoomInfo))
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
		if (RoomInfo_ != null)
		{
			num ^= RoomInfo.GetHashCode();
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
		if (RoomInfo_ != null)
		{
			p1.WriteRawTag(34);
			p1.WriteMessage(RoomInfo);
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
		if (RoomInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(RoomInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PVPLobbyRoomCreateAck p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Result != 0)
		{
			Result = p1.Result;
		}
		if (p1.RoomInfo_ != null)
		{
			if (RoomInfo_ == null)
			{
				RoomInfo_ = new ProPVPLobbyRoomBaseInfo();
			}
			RoomInfo.MergeFrom(p1.RoomInfo);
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
			case 34u:
				if (RoomInfo_ == null)
				{
					RoomInfo_ = new ProPVPLobbyRoomBaseInfo();
				}
				p1.ReadMessage(RoomInfo_);
				break;
			}
		}
	}
}
