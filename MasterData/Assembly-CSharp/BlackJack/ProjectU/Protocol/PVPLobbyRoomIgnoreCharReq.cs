using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PVPLobbyRoomIgnoreCharReq : IMessage<PVPLobbyRoomIgnoreCharReq>, IMessage, IEquatable<PVPLobbyRoomIgnoreCharReq>, IDeepCloneable<PVPLobbyRoomIgnoreCharReq>
{
	private static readonly MessageParser<PVPLobbyRoomIgnoreCharReq> _parser = new MessageParser<PVPLobbyRoomIgnoreCharReq>(() => new PVPLobbyRoomIgnoreCharReq());

	private UnknownFieldSet _unknownFields;

	public const int RoomIdFieldNumber = 4;

	private int RoomId_;

	public const int CharIdsFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_CharIds_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> CharIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<PVPLobbyRoomIgnoreCharReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PVPLobbyReflection.Descriptor.MessageTypes.get_Item(4);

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
	public RepeatedField<int> CharIds => CharIds_;

	[DebuggerNonUserCode]
	public PVPLobbyRoomIgnoreCharReq()
	{
	}

	[DebuggerNonUserCode]
	public PVPLobbyRoomIgnoreCharReq(PVPLobbyRoomIgnoreCharReq _1)
		: this()
	{
		RoomId_ = _1.RoomId_;
		CharIds_ = _1.CharIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PVPLobbyRoomIgnoreCharReq Clone()
	{
		return new PVPLobbyRoomIgnoreCharReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as PVPLobbyRoomIgnoreCharReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(PVPLobbyRoomIgnoreCharReq _1)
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
		if (!CharIds_.Equals(_1.CharIds_))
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
		num ^= CharIds_.GetHashCode();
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
		CharIds_.WriteTo(_1, _repeated_CharIds_codec);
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
		num += CharIds_.CalculateSize(_repeated_CharIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PVPLobbyRoomIgnoreCharReq _1)
	{
		if (_1 != null)
		{
			if (_1.RoomId != 0)
			{
				RoomId = _1.RoomId;
			}
			CharIds_.Add(_1.CharIds_);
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
			case 40u:
			case 42u:
				CharIds_.AddEntriesFrom(_1, _repeated_CharIds_codec);
				break;
			}
		}
	}
}
