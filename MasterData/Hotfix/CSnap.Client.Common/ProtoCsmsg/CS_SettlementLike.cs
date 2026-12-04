using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class CS_SettlementLike : IMessage<CS_SettlementLike>, IMessage, IEquatable<CS_SettlementLike>, IDeepCloneable<CS_SettlementLike>
{
	private static readonly MessageParser<CS_SettlementLike> _parser = new MessageParser<CS_SettlementLike>(() => new CS_SettlementLike());

	private UnknownFieldSet _unknownFields;

	public const int TargetUserIdFieldNumber = 1;

	private ulong targetUserId_;

	public const int SettlementGuidFieldNumber = 2;

	private ulong settlementGuid_;

	[DebuggerNonUserCode]
	public static MessageParser<CS_SettlementLike> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleReflection.Descriptor.MessageTypes.get_Item(30);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ulong TargetUserId
	{
		get
		{
			return targetUserId_;
		}
		set
		{
			targetUserId_ = value;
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
	public CS_SettlementLike()
	{
	}

	[DebuggerNonUserCode]
	public CS_SettlementLike(CS_SettlementLike other)
		: this()
	{
		targetUserId_ = other.targetUserId_;
		settlementGuid_ = other.settlementGuid_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_SettlementLike Clone()
	{
		return new CS_SettlementLike(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_SettlementLike);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_SettlementLike other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TargetUserId != other.TargetUserId)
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
		if (TargetUserId != 0L)
		{
			num ^= TargetUserId.GetHashCode();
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
		if (TargetUserId != 0L)
		{
			output.WriteRawTag(8);
			output.WriteUInt64(TargetUserId);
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
		if (TargetUserId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(TargetUserId);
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
	public void MergeFrom(CS_SettlementLike other)
	{
		if (other != null)
		{
			if (other.TargetUserId != 0L)
			{
				TargetUserId = other.TargetUserId;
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
				TargetUserId = input.ReadUInt64();
				break;
			case 16u:
				SettlementGuid = input.ReadUInt64();
				break;
			}
		}
	}
}
