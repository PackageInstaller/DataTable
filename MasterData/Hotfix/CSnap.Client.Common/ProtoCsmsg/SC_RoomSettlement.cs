using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class SC_RoomSettlement : IMessage<SC_RoomSettlement>, IMessage, IEquatable<SC_RoomSettlement>, IDeepCloneable<SC_RoomSettlement>
{
	private static readonly MessageParser<SC_RoomSettlement> _parser = new MessageParser<SC_RoomSettlement>(() => new SC_RoomSettlement());

	private UnknownFieldSet _unknownFields;

	public const int SettlementGuidFieldNumber = 1;

	private ulong settlementGuid_;

	public const int RoomSettlementFieldNumber = 2;

	private RoomSettlement roomSettlement_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_RoomSettlement> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleReflection.Descriptor.MessageTypes.get_Item(29);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ulong SettlementGuid
	{
		get
		{
			return settlementGuid_;
		}
		set
		{
			settlementGuid_ = value;
		}
	}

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
	public SC_RoomSettlement()
	{
	}

	[DebuggerNonUserCode]
	public SC_RoomSettlement(SC_RoomSettlement other)
		: this()
	{
		settlementGuid_ = other.settlementGuid_;
		roomSettlement_ = ((other.roomSettlement_ != null) ? other.roomSettlement_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_RoomSettlement Clone()
	{
		return new SC_RoomSettlement(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_RoomSettlement);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_RoomSettlement other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (SettlementGuid != other.SettlementGuid)
		{
			return false;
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
		if (SettlementGuid != 0L)
		{
			num ^= SettlementGuid.GetHashCode();
		}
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
		if (SettlementGuid != 0L)
		{
			output.WriteRawTag(8);
			output.WriteUInt64(SettlementGuid);
		}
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
		if (SettlementGuid != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(SettlementGuid);
		}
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
	public void MergeFrom(SC_RoomSettlement other)
	{
		if (other == null)
		{
			return;
		}
		if (other.SettlementGuid != 0L)
		{
			SettlementGuid = other.SettlementGuid;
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
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
				break;
			case 8u:
				SettlementGuid = input.ReadUInt64();
				break;
			case 18u:
				if (roomSettlement_ == null)
				{
					RoomSettlement = new RoomSettlement();
				}
				input.ReadMessage(RoomSettlement);
				break;
			}
		}
	}
}
