using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class SC_SpectatorsRoomSettlement : IMessage<SC_SpectatorsRoomSettlement>, IMessage, IEquatable<SC_SpectatorsRoomSettlement>, IDeepCloneable<SC_SpectatorsRoomSettlement>
{
	private static readonly MessageParser<SC_SpectatorsRoomSettlement> _parser = new MessageParser<SC_SpectatorsRoomSettlement>(() => new SC_SpectatorsRoomSettlement());

	private UnknownFieldSet _unknownFields;

	public const int RoomSettlementFieldNumber = 2;

	private RoomSettlement roomSettlement_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_SpectatorsRoomSettlement> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleReflection.Descriptor.MessageTypes.get_Item(46);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RoomSettlement RoomSettlement
	{
		get
		{
			return roomSettlement_;
		}
		set
		{
			roomSettlement_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SC_SpectatorsRoomSettlement()
	{
	}

	[DebuggerNonUserCode]
	public SC_SpectatorsRoomSettlement(SC_SpectatorsRoomSettlement other)
		: this()
	{
		roomSettlement_ = ((other.roomSettlement_ != null) ? other.roomSettlement_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_SpectatorsRoomSettlement Clone()
	{
		return new SC_SpectatorsRoomSettlement(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_SpectatorsRoomSettlement);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_SpectatorsRoomSettlement other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(RoomSettlement, other.RoomSettlement))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (roomSettlement_ != null)
		{
			num ^= RoomSettlement.GetHashCode();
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
	public void WriteTo(CodedOutputStream output)
	{
		if (roomSettlement_ != null)
		{
			output.WriteRawTag(18);
			output.WriteMessage(RoomSettlement);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (roomSettlement_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(RoomSettlement);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_SpectatorsRoomSettlement other)
	{
		if (other == null)
		{
			return;
		}
		if (other.roomSettlement_ != null)
		{
			if (roomSettlement_ == null)
			{
				RoomSettlement = new RoomSettlement();
			}
			RoomSettlement.MergeFrom(other.RoomSettlement);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			if (num != 18)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
				continue;
			}
			if (roomSettlement_ == null)
			{
				RoomSettlement = new RoomSettlement();
			}
			input.ReadMessage(RoomSettlement);
		}
	}
}
