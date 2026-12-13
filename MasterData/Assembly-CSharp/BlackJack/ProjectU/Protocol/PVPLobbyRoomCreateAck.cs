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
	public PVPLobbyRoomCreateAck(PVPLobbyRoomCreateAck _1)
		: this()
	{
		Result_ = _1.Result_;
		RoomInfo_ = ((_1.RoomInfo_ != null) ? _1.RoomInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PVPLobbyRoomCreateAck Clone()
	{
		return new PVPLobbyRoomCreateAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as PVPLobbyRoomCreateAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(PVPLobbyRoomCreateAck _1)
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
		if (!object.Equals(RoomInfo, _1.RoomInfo))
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (RoomInfo_ != null)
		{
			_1.WriteRawTag(34);
			_1.WriteMessage(RoomInfo);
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
	public void MergeFrom(PVPLobbyRoomCreateAck _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Result != 0)
		{
			Result = _1.Result;
		}
		if (_1.RoomInfo_ != null)
		{
			if (RoomInfo_ == null)
			{
				RoomInfo_ = new ProPVPLobbyRoomBaseInfo();
			}
			RoomInfo.MergeFrom(_1.RoomInfo);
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
			case 34u:
				if (RoomInfo_ == null)
				{
					RoomInfo_ = new ProPVPLobbyRoomBaseInfo();
				}
				_1.ReadMessage(RoomInfo_);
				break;
			}
		}
	}
}
