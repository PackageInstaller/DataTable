using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class CS_QuerySettlementDetail : IMessage<CS_QuerySettlementDetail>, IMessage, IEquatable<CS_QuerySettlementDetail>, IDeepCloneable<CS_QuerySettlementDetail>
{
	private static readonly MessageParser<CS_QuerySettlementDetail> _parser = new MessageParser<CS_QuerySettlementDetail>(() => new CS_QuerySettlementDetail());

	private UnknownFieldSet _unknownFields;

	public const int UserIdFieldNumber = 1;

	private uint userId_;

	public const int SettlementGuidFieldNumber = 2;

	private ulong settlementGuid_;

	[DebuggerNonUserCode]
	public static MessageParser<CS_QuerySettlementDetail> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleReflection.Descriptor.MessageTypes.get_Item(39);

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
	public CS_QuerySettlementDetail()
	{
	}

	[DebuggerNonUserCode]
	public CS_QuerySettlementDetail(CS_QuerySettlementDetail other)
		: this()
	{
		userId_ = other.userId_;
		settlementGuid_ = other.settlementGuid_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_QuerySettlementDetail Clone()
	{
		return new CS_QuerySettlementDetail(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_QuerySettlementDetail);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_QuerySettlementDetail other)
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
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CS_QuerySettlementDetail other)
	{
		if (other != null)
		{
			if (other.UserId != 0)
			{
				UserId = other.UserId;
			}
			if (other.SettlementGuid != 0L)
			{
				SettlementGuid = other.SettlementGuid;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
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
			}
		}
	}
}
