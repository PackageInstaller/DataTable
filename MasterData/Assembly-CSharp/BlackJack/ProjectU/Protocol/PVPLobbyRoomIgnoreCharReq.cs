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
	public PVPLobbyRoomIgnoreCharReq(PVPLobbyRoomIgnoreCharReq p1)
		: this()
	{
		RoomId_ = p1.RoomId_;
		CharIds_ = p1.CharIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PVPLobbyRoomIgnoreCharReq Clone()
	{
		return new PVPLobbyRoomIgnoreCharReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as PVPLobbyRoomIgnoreCharReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(PVPLobbyRoomIgnoreCharReq p1)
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
		if (!CharIds_.Equals(p1.CharIds_))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (RoomId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(RoomId);
		}
		CharIds_.WriteTo(p1, _repeated_CharIds_codec);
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
		num += CharIds_.CalculateSize(_repeated_CharIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PVPLobbyRoomIgnoreCharReq p1)
	{
		if (p1 != null)
		{
			if (p1.RoomId != 0)
			{
				RoomId = p1.RoomId;
			}
			CharIds_.Add(p1.CharIds_);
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
			case 42u:
				CharIds_.AddEntriesFrom(p1, _repeated_CharIds_codec);
				break;
			}
		}
	}
}
