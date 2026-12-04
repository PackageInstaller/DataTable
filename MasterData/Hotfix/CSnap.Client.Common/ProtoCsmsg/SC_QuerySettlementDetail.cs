using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class SC_QuerySettlementDetail : IMessage<SC_QuerySettlementDetail>, IMessage, IEquatable<SC_QuerySettlementDetail>, IDeepCloneable<SC_QuerySettlementDetail>
{
	private static readonly MessageParser<SC_QuerySettlementDetail> _parser = new MessageParser<SC_QuerySettlementDetail>(() => new SC_QuerySettlementDetail());

	private UnknownFieldSet _unknownFields;

	public const int UserIdFieldNumber = 1;

	private uint userId_;

	public const int SettlementGuidFieldNumber = 2;

	private ulong settlementGuid_;

	public const int RoomSettlementFieldNumber = 3;

	private RoomSettlement roomSettlement_;

	public const int ErrorCodeFieldNumber = 4;

	private int errorCode_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_QuerySettlementDetail> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleReflection.Descriptor.MessageTypes.get_Item(40);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public uint UserId
	{
		get
		{
			return userId_;
		}
		set
		{
			userId_ = value;
		}
	}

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
	public int ErrorCode
	{
		get
		{
			return errorCode_;
		}
		set
		{
			errorCode_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SC_QuerySettlementDetail()
	{
	}

	[DebuggerNonUserCode]
	public SC_QuerySettlementDetail(SC_QuerySettlementDetail other)
		: this()
	{
		userId_ = other.userId_;
		settlementGuid_ = other.settlementGuid_;
		roomSettlement_ = ((other.roomSettlement_ != null) ? other.roomSettlement_.Clone() : null);
		errorCode_ = other.errorCode_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_QuerySettlementDetail Clone()
	{
		return new SC_QuerySettlementDetail(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_QuerySettlementDetail);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_QuerySettlementDetail other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (UserId != other.UserId)
		{
			return false;
		}
		if (SettlementGuid != other.SettlementGuid)
		{
			return false;
		}
		if (!object.Equals(RoomSettlement, other.RoomSettlement))
		{
			return false;
		}
		if (ErrorCode != other.ErrorCode)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (UserId != 0)
		{
			num ^= UserId.GetHashCode();
		}
		if (SettlementGuid != 0L)
		{
			num ^= SettlementGuid.GetHashCode();
		}
		if (roomSettlement_ != null)
		{
			num ^= RoomSettlement.GetHashCode();
		}
		if (ErrorCode != 0)
		{
			num ^= ErrorCode.GetHashCode();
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
		if (UserId != 0)
		{
			output.WriteRawTag(8);
			output.WriteUInt32(UserId);
		}
		if (SettlementGuid != 0L)
		{
			output.WriteRawTag(16);
			output.WriteUInt64(SettlementGuid);
		}
		if (roomSettlement_ != null)
		{
			output.WriteRawTag(26);
			output.WriteMessage(RoomSettlement);
		}
		if (ErrorCode != 0)
		{
			output.WriteRawTag(32);
			output.WriteInt32(ErrorCode);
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
		if (UserId != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(UserId);
		}
		if (SettlementGuid != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(SettlementGuid);
		}
		if (roomSettlement_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(RoomSettlement);
		}
		if (ErrorCode != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ErrorCode);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_QuerySettlementDetail other)
	{
		if (other == null)
		{
			return;
		}
		if (other.UserId != 0)
		{
			UserId = other.UserId;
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
		if (other.ErrorCode != 0)
		{
			ErrorCode = other.ErrorCode;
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
				UserId = input.ReadUInt32();
				break;
			case 16u:
				SettlementGuid = input.ReadUInt64();
				break;
			case 26u:
				if (roomSettlement_ == null)
				{
					RoomSettlement = new RoomSettlement();
				}
				input.ReadMessage(RoomSettlement);
				break;
			case 32u:
				ErrorCode = input.ReadInt32();
				break;
			}
		}
	}
}
